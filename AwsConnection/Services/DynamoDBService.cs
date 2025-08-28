using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AwsConnection.Services
{
    public class Product
    {
        [DynamoDBHashKey]
        public string? Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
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
            Product product = await _context.LoadAsync<Product>(productId);
            var val = new Random().Next(0, 100);
            if (product == null)
            {
                product = new Product { Id = productId, Name = "New Product", Price = val };
            }

            product.Description = description;

            await _context.SaveAsync(product);


        }

        public async Task<List<Document>> GetDataFilterAsync(int filter, string awsAccessKeyId, string awsSecretAccessKey, string region)
        {

            var client = new AmazonDynamoDBClient(awsAccessKeyId, awsSecretAccessKey, region);
            var table = new TableBuilder(client, "Product");


            await AddOrUpdateProductAttribute(Guid.NewGuid().ToString(), "TEST");

            var tableBuilder = new TableBuilder(client, "Product");
            tableBuilder.AddHashKey("Id", DynamoDBEntryType.String);
            var _table = tableBuilder.Build();

            var scanFilter = new ScanFilter();
            scanFilter.AddCondition("Price", ScanOperator.LessThan, filter);
            var search = _table.Scan(scanFilter);

            var results = new List<Document>();
            do
            {
                var items = await search.GetNextSetAsync();
                results.AddRange(items);
            } while (!search.IsDone);

            return results;
        }
    }
}
