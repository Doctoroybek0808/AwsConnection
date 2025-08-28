using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AwsConnection.Services
{
    public class S3Service
    {
        public S3Service()
        {

        }
        public async Task S3ConnectionAsync(string credentials, string region)
        {
            using (var s3Client = new AmazonS3Client(credentials, region))
            {
                // You can now use s3Client to interact with AWS S3
                var buckets = s3Client.ListBucketsAsync().Result;
                foreach (var bucket in buckets.Buckets)
                {
                    Console.WriteLine(bucket.BucketName);
                }


                var request = new ListObjectsV2Request
                {
                    BucketName = "mydocbuckettest"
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

        public async Task UploadFileAsync(string credentials, string region)
        {
            using (var s3Client = new AmazonS3Client(credentials, region))
            {
                var transferUtility = new TransferUtility(s3Client);

                await transferUtility.UploadAsync(Environment.CurrentDirectory + "//Files//base64 - Copy.json", "mydocbuckettest", "base64 - Copy.json");
            }
        }
        public async Task DownloadFileAsync(string credentials, string region)
        {
            using (var s3Client = new AmazonS3Client(credentials, region))
            {
                var request1 = new GetObjectRequest
                {
                    BucketName = "mydocbuckettest",
                    Key = "base64.json"
                };

                using (GetObjectResponse response2 = await s3Client.GetObjectAsync(request1))
                using (Stream responseStream = response2.ResponseStream)
                using (FileStream fileStream = new FileStream(Environment.CurrentDirectory + "//Files//base64.json", FileMode.Create, FileAccess.Write))
                {
                    await responseStream.CopyToAsync(fileStream);
                }
            }
        }
    }
}
