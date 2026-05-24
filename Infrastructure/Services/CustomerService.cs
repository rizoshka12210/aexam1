using Npgsql;
using System.Data;

public class CustomerService : ICustomerService
{
    private readonly string connectionString;

    public CustomerService(string connString)
    {
        connectionString = connString;
    }

    public void AddCustomer(Customers customer)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"insert into customers
        (firstname,lastname,email,phone,address,registrationdate)
        values
        (@firstname,@lastname,@email,@phone,@address,@registrationdate)";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("first", customer.Firstname);
        cmd.Parameters.AddWithValue("last", customer.Lastname);
        cmd.Parameters.AddWithValue("email", customer.Email);
        cmd.Parameters.AddWithValue("phone", customer.Phone);
        cmd.Parameters.AddWithValue("address", customer.Address);
        cmd.Parameters.AddWithValue("date", customer.Registrationdate);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Customers> GetAllCustomers()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from customers";
        var cmd = new NpgsqlCommand(query, conn);
        conn.Open();
        var reader = cmd.ExecuteReader();
        List<Customers> customers = new();
        while(reader.Read())
        {
            Customers customer = new()
            {
                Id = Convert.ToInt32(reader["id"]),
                Firstname = Convert.ToString(reader["firstname"]),
                Lastname = Convert.ToString(reader["lastname"]),
                Email = Convert.ToString(reader["email"]),
                Phone = Convert.ToString(reader["phone"]),
                Address = Convert.ToString(reader["address"]),
                Registrationdate = Convert.ToDateTime(reader["registrationdate"]),
            };
            customers.Add(customer);
        }
        return customers;
    }

    public Customers GetCustomerById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from customers where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataRow row = ds.Tables[0].Rows[0];
        Customers customer = new()
        {
            Id = Convert.ToInt32(row["id"]),
            Firstname = Convert.ToString(row["firstname"]),
            Lastname = Convert.ToString(row["lastname"]),
            Email = Convert.ToString(row["email"]),
            Phone = Convert.ToString(row["phone"]),
            Address = Convert.ToString(row["address"]),
            Registrationdate = Convert.ToDateTime(row["registrationdate"]),
        };
        return customer;
    }

    public void UpdateCustomer(Customers customer)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"update customers
        set first_name=@firstname,
        last_name=@lastname,
        email=@email,
        phone=@phone,
        address=@address,
        registrationdate=@registrationdate,
        where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", customer.Id);
        cmd.Parameters.AddWithValue("first", customer.Firstname);
        cmd.Parameters.AddWithValue("last", customer.Lastname);
        cmd.Parameters.AddWithValue("email", customer.Email);
        cmd.Parameters.AddWithValue("phone", customer.Phone);
        cmd.Parameters.AddWithValue("address", customer.Address);
        cmd.Parameters.AddWithValue("registrationdate", customer.Registrationdate);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void DeleteCustomer(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "delete from customers where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    public DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"select * from customers
        where registrationdate between @start and @end
        order by registrationdate";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@start", startDate);
        cmd.Parameters.AddWithValue("@end", endDate);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}