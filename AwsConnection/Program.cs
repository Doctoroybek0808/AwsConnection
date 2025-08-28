//// Example: Connect to Amazon S3
//using (var s3Client = new AmazonS3Client(credentials, region))
//{
//    // You can now use s3Client to interact with AWS S3
//    var buckets = s3Client.ListBucketsAsync().Result;
//    foreach (var bucket in buckets.Buckets)
//    {
//        Console.WriteLine(bucket.BucketName);
//    }


//    var request = new ListObjectsV2Request
//    {
//        BucketName = "mydocbuckettest"
//    };

//    ListObjectsV2Response response;
//    do
//    {
//        response = await s3Client.ListObjectsV2Async(request);
//        foreach (var obj in response.S3Objects)
//        {
//            Console.WriteLine(obj.Key);

//        }
//        request.ContinuationToken = response.NextContinuationToken;
//    } while ((bool)response.IsTruncated);

//    var request1 = new GetObjectRequest
//    {
//        BucketName = "mydocbuckettest",
//        Key = "base64.json"
//    };

//    using (GetObjectResponse response2 = await s3Client.GetObjectAsync(request1))
//    using (Stream responseStream = response2.ResponseStream)
//    using (FileStream fileStream = new FileStream(Environment.CurrentDirectory +  "//Files//base64.json" , FileMode.Create, FileAccess.Write))
//    {
//        await responseStream.CopyToAsync(fileStream);
//    }

//    var transferUtility = new TransferUtility(s3Client);

//    await transferUtility.UploadAsync(Environment.CurrentDirectory + "//Files//base64 - Copy.json", "mydocbuckettest", "base64 - Copy.json");
//}


// Uses default AWS credentials and region (can be customized)
//using Amazon;
//using Amazon.Runtime;

//var client = new AmazonDynamoDBClient(awsAccessKeyId, awsSecretAccessKey, region);
//var table = new TableBuilder(client, "Product");

//DynamoDBService dynamoDBService = new DynamoDBService(client);
//await dynamoDBService.AddOrUpdateProductAttribute(Guid.NewGuid().ToString(), "TEST");
//Console.WriteLine(table);


//var tableBuilder = new TableBuilder(client, "Product");
//tableBuilder.AddHashKey("Id", DynamoDBEntryType.String);
//var _table = tableBuilder.Build();

//var scanFilter = new ScanFilter(); // No conditions = all items
//scanFilter.AddCondition("Price", ScanOperator.LessThan, 50);
//var search = _table.Scan(scanFilter);

//var results = new List<Document>();
//do
//{
//    var items = await search.GetNextSetAsync();
//    results.AddRange(items);
//} while (!search.IsDone);

//Console.WriteLine(results);

using Amazon;
using Amazon.Runtime;
using AwsConnection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

var region = RegionEndpoint.EUNorth1; // Change to your region

var credentials = new BasicAWSCredentials("", "");



    var builder = Host.CreateDefaultBuilder(args)
        .ConfigureServices((hostContext, services) =>
        {
            var connection = Environment.GetEnvironmentVariable("MyCustomString");
            services.AddDbContext<MyDbContext>(options =>
                options.UseNpgsql(connection));
        })
        .Build();

// You can now resolve AppDbContext from the service provider
using (var scope = builder.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    // Perform database operations here

    var products = dbContext.Users.ToList();
    foreach (var product in products)
    {
        Console.WriteLine($"Product: {product.Id}, Price: {product.Name}");
    }
}

builder.Run();





