using Npgsql;
using System.Data;

public class OrderService : IOrderService
{
    private readonly string connectionString;

    public OrderService(string connString)
    {
        connectionString = connString;
    }

    public void AddOrder(Orders order)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"insert into orders
        (customer_id,product_id,order_date,quantity,total_price,status)
        values
        (@customer,@product,@date,@quantity,@total,@status,)";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("customer", order.Customerid);
        cmd.Parameters.AddWithValue("product", order.Productid);
        cmd.Parameters.AddWithValue("date", order.Orderdate);
        cmd.Parameters.AddWithValue("quantity", order.Quantity);
        cmd.Parameters.AddWithValue("total", order.Totalprice);
        cmd.Parameters.AddWithValue("status", order.Status);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Orders> GetAllOrders()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from orders";
        var cmd = new NpgsqlCommand(query, conn);
        conn.Open();
        var reader = cmd.ExecuteReader();
        List<Orders> orders = new();
        while(reader.Read())
        {
            Orders order = new()
            {
                Id = Convert.ToInt32(reader["id"]),
                Customerid = Convert.ToInt32(reader["customer_id"]),
                Productid = Convert.ToInt32(reader["product_id"]),
                Orderdate = Convert.ToDateTime(reader["order_date"]),
                Quantity = Convert.ToInt32(reader["quantity"]),
                Totalprice = Convert.ToDecimal(reader["total_price"]),
                Status = Convert.ToString(reader["status"]),
            };
            orders.Add(order);
        }
        return orders;
    }

    public Orders GetOrderById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from orders where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataRow row = ds.Tables[0].Rows[0];
        Orders order = new()
        {
            Id = Convert.ToInt32(row["id"]),
            Customerid = Convert.ToInt32(row["customer_id"]),
            Productid = Convert.ToInt32(row["product_id"]),
            Orderdate = Convert.ToDateTime(row["order_date"]),
            Quantity = Convert.ToInt32(row["quantity"]),
            Totalprice = Convert.ToDecimal(row["total_price"]),
            Status = Convert.ToString(row["status"]),
        };
        return order;
    }

    public void UpdateOrder(Orders order)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"update orders
        set customer_id=@customer,
        product_id=@product,
        order_date=@date,
        quantity=@quantity,
        total_price=@total,
        status=@status,
        payment_method=@payment
        where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", order.Id);
        cmd.Parameters.AddWithValue("customer", order.Customerid);
        cmd.Parameters.AddWithValue("product", order.Productid);
        cmd.Parameters.AddWithValue("date", order.Orderdate);
        cmd.Parameters.AddWithValue("quantity", order.Quantity);
        cmd.Parameters.AddWithValue("total", order.Totalprice);
        cmd.Parameters.AddWithValue("status", order.Status);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void DeleteOrder(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "delete from orders where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    public DataSet GetOrderCountByCustomer()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"
        select c.firstname,
        c.lastname,
        count(o.id) as total_orders
        from customers c
        join orders o on c.id=o.customerid
        group by c.id";
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

    public DataSet GetCustomerWithMaxOrders()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"
        select c.firstname,
        c.lastname,
        count(o.id) as total_orders
        from customers c
        join orders o on c.id=o.customerid
        group by c.id
        order by totalorders desc
        limit 1";
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

    public DataSet GetOrdersAboveAverageTotalPrice()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"
        select * from orders
        where totalprice >
        (select avg(totalprice) from orders)";
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

    public DataSet GetOrdersByCustomer(int customerId)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"
        select o.id,
        c.firstname,
        p.name,
        o.quantity,
        o.totalprice,
        o.status
        from orders o
        join customers c on c.id=o.customerid
        join products p on p.id=o.productid
        where c.id=@customerid";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@customerId", customerId);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

    public DataSet GetNewOrdersSortedByDate()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"
        select * from orders
        where status='new'
        order by orderdate";
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}