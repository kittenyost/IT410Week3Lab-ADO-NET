using System;

namespace IT410Week2Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString =
                "Server=LAPTOP-KATHY;Database=IT410Week2Demo;Trusted_Connection=True;TrustServerCertificate=True;";

            var repo = new OrderRepository(connectionString);

            Console.WriteLine("=== UPDATE Order Status ===");
            bool updateOk = repo.UpdateOrderStatus(3, "Completed");
            Console.WriteLine($"Update success: {updateOk}");

            Console.WriteLine();
            Console.WriteLine("=== DELETE OrderItem ===");
            bool deleteOk = repo.DeleteOrderItem(2);
            Console.WriteLine($"Delete success: {deleteOk}");

            Console.WriteLine();
            Console.WriteLine("=== TRANSACTION: Update Order + Add Item ===");
            bool txOk = repo.UpdateOrderAndAddItem(
                orderId: 1,
                newStatus: "Processing",
                productId: 2,
                quantity: 1,
                unitPrice: 3.49m
            );
            Console.WriteLine($"Transaction success: {txOk}");

            Console.WriteLine();
            Console.WriteLine("=== Week 4 Catalog Performance Test ===");

            var catalogRepo = new CatalogRepository(connectionString);

            catalogRepo.LoadCatalog_VersionA();
            catalogRepo.LoadCatalog_VersionB();

            Console.WriteLine();
            Console.WriteLine("Done. Press any key to exit...");
            Console.ReadKey();
        }
    }
}