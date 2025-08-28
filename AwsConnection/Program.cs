using Amazon;
using Amazon.Runtime;
using AwsConnection.Services;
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





