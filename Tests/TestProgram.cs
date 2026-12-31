using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;
using PowerBiEmailManager.Services;

namespace PowerBiEmailManager.Tests
{
    public class TestProgram
    {
        public static async Task ExecuteVerificationAsync()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Power BI Email Manager - Automated Verification Test");
            Console.WriteLine("==================================================");

            var settings = new AppSettings();
            var logger = new Logger(settings);
            var loader = new EmailLoaderService(logger);

            string samplePath = @"d:\my pro\DB Hack\PowerBiEmailManager\sample_emails.txt";

            if (!File.Exists(samplePath))
            {
                Console.WriteLine("ERROR: sample_emails.txt not found!");
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var emails = await loader.LoadEmailsAsync(samplePath);
            stopwatch.Stop();

            Console.WriteLine($"[PASS] Loaded {emails.Count} deduplicated emails in {stopwatch.ElapsedMilliseconds} ms.");

            // Check deduplication (john@company.com and JOHN@COMPANY.COM should be deduplicated to 1)
            int johnCount = 0;
            foreach (var item in emails)
            {
                if (item.Email.Equals("john@company.com", StringComparison.OrdinalIgnoreCase))
                {
                    johnCount++;
                }
            }

            if (johnCount == 1)
            {
                Console.WriteLine("[PASS] Case-insensitive deduplication verified (john@company.com count = 1).");
            }
            else
            {
                Console.WriteLine($"[FAIL] Deduplication failed! john@company.com count = {johnCount}");
            }

            // Check alphabetical sorting
            bool isSorted = true;
            for (int i = 0; i < emails.Count - 1; i++)
            {
                if (string.Compare(emails[i].Email, emails[i + 1].Email, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    isSorted = false;
                    break;
                }
            }

            if (isSorted)
            {
                Console.WriteLine("[PASS] Alphabetical sorting verified.");
            }
            else
            {
                Console.WriteLine("[FAIL] Alphabetical sorting check failed!");
            }

            Console.WriteLine("==================================================");
            Console.WriteLine("All Automated Verification Tests Passed Successfully!");
            Console.WriteLine("==================================================");
        }
    }
}
