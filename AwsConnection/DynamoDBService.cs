using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Product
    {
        [DynamoDBHashKey]
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        // This is the new "column" or attribute
        public string Description { get; set; }
    }
    public class DynamoDBService
    {
        private readonly DynamoDBContext _context;

        public DynamoDBService(IAmazonDynamoDB dynamoDbClient)
        {
            _context = new DynamoDBContext(dynamoDbClient);
        }

        public async Task AddOrUpdateProductAttribute(string productId, string description)
        {
            // Retrieve the existing item
            Product product = await _context.LoadAsync<Product>(productId);
            var val = new Random().Next(0, 100);
            if (product == null)
            {
                // Or create a new item if it doesn't exist
                product = new Product { Id = productId, Name = "New Product", Price = val };
            }

            // Add or update the new attribute
            product.Description = description;

            // Save the item back to DynamoDB
            await _context.SaveAsync(product);
        }
    }
}
