using System.Data;
using Dapper;
using Domain;
using Npgsql;

namespace Infrastructure;

public class CustomerService
{
    const string conn = "Host=localhost;Database=postgres;Username=postgres;Password=sherowv77;Timezone=UTC";

    public async Task AddAsync(Customers c)
    {
        if (string.IsNullOrWhiteSpace(c.FullName))
            System.Console.WriteLine("FullName can not be empty");
        using var db = new NpgsqlConnection(conn);
        await db.ExecuteAsync("INSERT INTO customers (fullname) VALUES (@Fullname)", c);
    }

    public async Task<Customers?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(conn);
        return await connection.QuerySingleOrDefaultAsync<Customers>("SELECT * FROM customers WHERE id = @Id", new { Id = id });
    }

    public async Task<List<Customers>> GetAllAsync()
    {
        using var connection = new NpgsqlConnection(conn);
        var r = await connection.QueryAsync<Customers>("SELECT * FROM customers");
        return r.ToList();
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = new NpgsqlConnection(conn);
        await connection.ExecuteAsync("DELETE FROM customers WHERE id = @Id", new { Id = id });
    }


}