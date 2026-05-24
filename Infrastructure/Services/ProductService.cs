using Npgsql;
using System.Data;

public class ProductService : IProductService
{
    private readonly string connectionString;

    public ProductService(string connString)
    {
        connectionString = connString;
    }

    public void AddProduct(Product product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"insert into products
        (name,description,price,category,stockquantity,manufacturer)
        values
        (@name,@description,@price,@category,@stockquantity,@manufacturer)";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("description", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("category", product.Category);
        cmd.Parameters.AddWithValue("stock", product.Stockquantity);
        cmd.Parameters.AddWithValue("manufacturer", product.Manufacturer);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Product> GetAllProducts()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from products";
        var cmd = new NpgsqlCommand(query, conn);
        conn.Open();
        var reader = cmd.ExecuteReader();
        List<Product> products = new();
        while(reader.Read())
        {
            Product product = new()
            {
                Id = Convert.ToInt32(reader["id"]),
                Name = Convert.ToString(reader["name"]),
                Description = Convert.ToString(reader["description"]),
                Price = Convert.ToDecimal(reader["price"]),
                Category = Convert.ToString(reader["category"]),
                Stockquantity = Convert.ToInt32(reader["stock_quantity"]),
                Manufacturer = Convert.ToString(reader["manufacturer"]),
            };
            products.Add(product);
        }
        return products;
    }

    public Product GetProductById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from products where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        DataRow row = ds.Tables[0].Rows[0];
        Product product = new()
        {
            Id = Convert.ToInt32(row["id"]),
            Name = Convert.ToString(row["name"]),
            Description = Convert.ToString(row["description"]),
            Price = Convert.ToDecimal(row["price"]),
            Category = Convert.ToString(row["category"]),
            Stockquantity = Convert.ToInt32(row["stock_quantity"]),
            Manufacturer = Convert.ToString(row["manufacturer"]),
        };
        return product;
    }

    public void UpdateProduct(Product product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = @"update products
        set name=@name,
        description=@description,
        price=@price,
        category=@category,
        stock_quantity=@stockquantity,
        manufacturer=@manufacturer
        where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", product.Id);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("description", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("category", product.Category);
        cmd.Parameters.AddWithValue("stock", product.Stockquantity);
        cmd.Parameters.AddWithValue("manufacturer", product.Manufacturer);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void DeleteProduct(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "delete from products where id=@id";
        var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public DataSet GetProductsByCategory(string category)
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select * from products where category=@category";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@category", category);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

    public DataSet GetUniqueManufacturers()
    {
        using var conn = new NpgsqlConnection(connectionString);
        var query = "select distinct manufacturer from products";
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}
