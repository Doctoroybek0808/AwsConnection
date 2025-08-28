using Amazon.S3;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class1
    {
        public async Task ListAllFilesAsync(string bucketName)
        {
            var s3Client = new AmazonS3Client();
            var request = new ListObjectsV2Request
            {
                BucketName = bucketName
            };

            ListObjectsV2Response response;
            do
            {
                response = await s3Client.ListObjectsV2Async(request);
                foreach (var obj in response.S3Objects)
                {
                    Console.WriteLine(obj.Key);
                }
                request.ContinuationToken = response.NextContinuationToken;
            } while ((bool)response.IsTruncated);
        }
    }
}
