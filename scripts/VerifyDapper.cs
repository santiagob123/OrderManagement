using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Dapper;
using System.Linq;

namespace OrderManagement.Scripts;

public class Diagnostics
{
    public static async System.Threading.Tasks.Task Run()
    {
        string connectionString = "Data Source=C:\\Users\\sbernal\\OrderManagement\\OrderManagement.API\\orders.db";
        Console.WriteLine($"Conectando a {connectionString}");
        try 
        {
            using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();
            Console.WriteLine("Conexión abierta correctamente.");

            var sql = @"
                SELECT 
                    o.Id, 
                    o.CustomerId, 
                    c.FirstName || ' ' || c.LastName as CustomerName,
                    SUM(COALESCE(oi.Quantity * oi.UnitPrice, 0)) as TotalAmount,
                    o.CreatedAt,
                    o.Status
                FROM Orders o
                JOIN Customers c ON o.CustomerId = c.Id
                LEFT JOIN OrderItems oi ON o.Id = oi.OrderId
                GROUP BY o.Id";

            var results = (await connection.QueryAsync<dynamic>(sql)).ToList();
            Console.WriteLine($"Consulta exitosa. Filas: {results.Count}");
            if (results.Any())
            {
                var row = results.First();
                Console.WriteLine($"Fila 1: ID={row.Id}, Name={row.CustomerName}, Total={row.TotalAmount}");
                Console.WriteLine($"Tipos: Id={row.Id.GetType()}, Name={row.CustomerName.GetType()}, Total={row.TotalAmount.GetType()}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex.ToString());
        }
    }
}
