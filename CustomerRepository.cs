using System.Collections.Generic;
using System.Data.SqlClient;

namespace IT410Week2Lab
{
    public class CustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ---------- Get ALL Customers ----------
        public List<Customer> GetAll()
        {
            var customers = new List<Customer>();

            const string sql = @"
SELECT CustomerId, FirstName, LastName, Email, IsActive
FROM dbo.Customers
ORDER BY CustomerId;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var customer = new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Email = reader.GetString(3),
                    IsActive = reader.GetBoolean(4)
                };

                customers.Add(customer);
            }

            return customers;
        }

        // ---------- Get Customer By ID ----------
        public Customer? GetById(int id)
        {
            const string sql = @"
SELECT CustomerId, FirstName, LastName, Email, IsActive
FROM dbo.Customers
WHERE CustomerId = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            // Parameterized query (required)
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new Customer
            {
                CustomerId = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                IsActive = reader.GetBoolean(4)
            };
        }
    }
}