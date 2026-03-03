using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly DataContext context = new();
    public async Task<List<Order>> GetAllOrdersAsync()
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = "SELECT * FROM Orders";

                var orders = await connection.QueryAsync<Order>(sql);

                return orders.ToList();
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT * FROM Orders
                WHERE Id = @id";

                var order = await connection.QuerySingleOrDefaultAsync<Order>(sql, new { id });

                return order;
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public async Task AddOrderAsync(Order order)
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                INSERT INTO Orders (CustomerId, Amount)
                VALUES (@customerid, @amount)";

                await connection.ExecuteAsync(sql, order);
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return;
        }
    }

    public async Task UpdateOrderAsync(Order order)
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
            UPDATE Orders SET
            CustomerId = @customerid,
            Amount = @amount
            WHERE Id = @id";

                await connection.ExecuteAsync(sql, order);
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return;
        }

    }

    public async Task DeleteOrderAsync(int id)
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                DELETE FROM Orders
                WHERE Id = @id";

                await connection.ExecuteAsync(sql, new { id });
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return;
        }
    }
}
