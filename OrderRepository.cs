using System;
using System.Data.SqlClient;

namespace IT410Week2Lab
{
    public class OrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE dbo.Orders
                      SET OrderStatus = @Status
                      WHERE OrderId = @OrderId;", conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected == 1;
                }
            }
        } // ✅ UpdateOrderStatus ends here

        public bool DeleteOrderItem(int orderItemId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"DELETE FROM dbo.OrderItems
                      WHERE OrderItemId = @OrderItemId;", conn))
                {
                    cmd.Parameters.AddWithValue("@OrderItemId", orderItemId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected == 1;
                }
            }
        }
        public bool UpdateOrderAndAddItem(int orderId, string newStatus, int productId, int quantity, decimal unitPrice)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    // 1) Update the order status
                    using (SqlCommand updateCmd = new SqlCommand(
                        @"UPDATE dbo.Orders
                  SET OrderStatus = @Status
                  WHERE OrderId = @OrderId;", conn, tx))
                    {
                        updateCmd.Parameters.AddWithValue("@Status", newStatus);
                        updateCmd.Parameters.AddWithValue("@OrderId", orderId);

                        int updated = updateCmd.ExecuteNonQuery();
                        if (updated != 1)
                        {
                            // OrderId didn't exist (or nothing updated) -> rollback
                            tx.Rollback();
                            return false;
                        }
                    }

                    // 2) Insert a new order item
                    using (SqlCommand insertCmd = new SqlCommand(
                        @"INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
                  VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice);", conn, tx))
                    {
                        insertCmd.Parameters.AddWithValue("@OrderId", orderId);
                        insertCmd.Parameters.AddWithValue("@ProductId", productId);
                        insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                        insertCmd.Parameters.AddWithValue("@UnitPrice", unitPrice);

                        int inserted = insertCmd.ExecuteNonQuery();
                        if (inserted != 1)
                        {
                            tx.Rollback();
                            return false;
                        }
                    }

                    // If we got here, both commands worked
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}