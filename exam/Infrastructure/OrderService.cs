using Dapper;
using Domain;
using Npgsql;

namespace Infrastructure;

public class OrderService
{
    const string connectionString = "host = localhost; Database = postgres; Username = postgres; Password = sherowv77";

    public async Task<List<Orders>> GetAllOrdersAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        var result = await connection.QueryAsync<Orders>("Select * from orders");
        return result.ToList();
    }

   public async Task AddAsync(Orders o)
    {
        if (o.CustomerId <= 0)
           System.Console.WriteLine("CustomerId must be more than 0!");
        if (o.Amount <= 0)
        System.Console.WriteLine("Amount must be more than 0!");
        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteAsync("INSERT INTO orders (customer_id, amount) VALUES (@CustomerId, @Amount)", o);
    }

   
    public async Task<Orders?> GetByIdAsync(int id)
    {
        using var db = new NpgsqlConnection(connectionString);
        return await db.QuerySingleOrDefaultAsync<Orders>("SELECT * FROM orders WHERE id = @Id", new { Id = id });
    }

     public async Task<List<Orders>> GetByCustomerIdAsync(int customerId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var r = await connection.QueryAsync<Orders>("SELECT * FROM orders WHERE customer_id = @CustomerId", new { CustomerId = customerId });
        return r.ToList();
    }

      public async Task DeleteAsync(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.ExecuteAsync("DELETE FROM orders WHERE id = @Id", new { Id = id });
    }

       public async Task<decimal> GetTotalAmountAsync()
    {
        using var db = new NpgsqlConnection(connectionString);
        return await db.QuerySingleOrDefaultAsync<decimal>("SELECT COALESCE(SUM(amount), 0) FROM orders");
    }

    
    public async Task<List<Customers>> GetCustomerOrderCountsAsync()
    {
        using var db = new NpgsqlConnection(connectionString);
        var r = await db.QueryAsync<Customers>(@"
            SELECT c.id AS CustomerId, c.fullname, COUNT(o.id) AS OrderCount
            FROM customers c
            LEFT JOIN orders o ON c.id = o.customer_id
            GROUP BY c.id, c.fullname
            ORDER BY OrderCount DESC");
        return r.ToList();
    }

}
