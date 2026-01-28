using System;
using Npgsql;

class DatabaseChecker
{
    static void Main(string[] args)
    {
        string connectionString = "Host=172.16.1.96;Port=5432;Database=Bima;Username=postgres;Password=index.123";
        
        Console.WriteLine("========================================");
        Console.WriteLine("Checking Database: Bima");
        Console.WriteLine("========================================");
        Console.WriteLine();
        
        try
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            
            Console.WriteLine("? Connected to database successfully!");
            Console.WriteLine();
            
            // Check SIMPER Workflows
            Console.WriteLine("1. SIMPER Workflows:");
            Console.WriteLine("----------------------------------------");
            using (var cmd = new NpgsqlCommand("SELECT id, workflow_name, role_id, step_level, module_id, company_id FROM public.workflow WHERE module_id = 'SP' ORDER BY step_level", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["id"]}, Name: {reader["workflow_name"]}, Role: {reader["role_id"]}, Level: {reader["step_level"]}, Company: {reader["company_id"]}");
                }
            }
            Console.WriteLine();
            
            // Check if ADMIN TRAINING role exists
            Console.WriteLine("2. ADMIN TRAINING Role:");
            Console.WriteLine("----------------------------------------");
            using (var cmd = new NpgsqlCommand("SELECT id, role_name FROM public.roles WHERE role_name ILIKE '%training%'", conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["id"]}, Name: {reader["role_name"]}");
                    }
                }
                else
                {
                    Console.WriteLine("No ADMIN TRAINING role found - will be created by fix script");
                }
            }
            Console.WriteLine();
            
            // Check SIMPER submissions
            Console.WriteLine("3. SIMPER Submissions:");
            Console.WriteLine("----------------------------------------");
            using (var cmd = new NpgsqlCommand("SELECT COUNT(*) as total, COUNT(CASE WHEN status='DRAFT' THEN 1 END) as draft, COUNT(CASE WHEN status='WAITING' THEN 1 END) as waiting FROM public.tb_simper", conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Total: {reader["total"]}, Draft: {reader["draft"]}, Waiting: {reader["waiting"]}");
                }
            }
            Console.WriteLine();
            
            Console.WriteLine("========================================");
            Console.WriteLine("Check Complete!");
            Console.WriteLine("========================================");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: {ex.Message}");
        }
    }
}
