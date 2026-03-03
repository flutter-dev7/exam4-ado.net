using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class StatisticService : IStatisticService
{
    private readonly DataContext context = new();

    public async Task<List<GetOrdersDTO>> GetOrdersAsync()
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT o.Id As OrderId, c.FullName As CustomerName,
                o.Amount, o.CreatedAt
                FROM Orders AS o
                JOIN Customers AS c ON o.CustomerId = c.Id";

                var orders = await connection.QueryAsync<GetOrdersDTO>(sql);

                return orders.ToList();
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public async Task<decimal> SumAllOrdersAsync()
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT SUM(Amount) FROM Orders";

                var res = await connection.ExecuteScalarAsync<decimal>(sql);

                return res;
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public async Task<List<CustomerWithOrdersCountDTO>> GetCustomerWithOrdersCountAsync()
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT c.FullName AS CustomerName, COUNT(o.CustomerId) AS OrdersCount
                FROM Orders AS o
                JOIN Customers AS c ON o.CustomerId = c.Id
                GROUP BY c.FullName";

                var customers = await connection.QueryAsync<CustomerWithOrdersCountDTO>(sql);

                return customers.ToList();
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public async Task<List<CustomerWithOrdersSumDTO>> GetCustomerWithOrdersSumAsync()
    {
        try
        {
            using (NpgsqlConnection connection = context.GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT c.FullName AS CustomerName, SUM(o.Amount) AS OrdersSum
                FROM Orders AS o
                JOIN Customers AS c ON o.CustomerId = c.Id
                GROUP BY c.FullName
                ORDER BY OrdersSum DESC
                LIMIT 3";

                var customers = await connection.QueryAsync<CustomerWithOrdersSumDTO>(sql);

                return customers.ToList();
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }
}
