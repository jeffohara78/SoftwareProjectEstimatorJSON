/* Jeff O'Hara
 * 6/1/2026
 * 
 * The Software Project Estimator helps a technology consulting, software development, or cybersecurity services 
 * company manage clients and create detailed project cost estimates based on estimated labor hours and hourly rates. 
 * It tracks estimate status throughout the project lifecycle (Draft, Sent, Approved, Rejected, or Completed), 
 * provides business revenue forecasting, and uses JSON persistence to save and reload clients and project estimates across multiple program sessions.
 */


using System;

namespace SoftwareProjectEstimator
{
    class Program
    {
        static void Main(string[] args)
        {
            EstimateManager manager = new EstimateManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("      SOFTWARE PROJECT ESTIMATOR");
                Console.WriteLine("==========================================");
                Console.WriteLine("Create client estimates for software, web,");
                Console.WriteLine("cybersecurity, database, and IT projects.");
                Console.WriteLine();
                Console.WriteLine("1. Add client");
                Console.WriteLine("2. View clients");
                Console.WriteLine("3. Create project estimate");
                Console.WriteLine("4. View all estimates");
                Console.WriteLine("5. Update estimate status");
                Console.WriteLine("6. View business summary");
                Console.WriteLine("7. Exit");
                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddClient();
                }
                else if (choice == "2")
                {
                    manager.ViewClients();
                }
                else if (choice == "3")
                {
                    manager.CreateEstimate();
                }
                else if (choice == "4")
                {
                    manager.ViewAllEstimates();
                }
                else if (choice == "5")
                {
                    manager.UpdateEstimateStatus();
                }
                else if (choice == "6")
                {
                    manager.ViewBusinessSummary();
                }
                else if (choice == "7")
                {
                    running = false;
                    Console.WriteLine("Exiting Software Project Estimator.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 7.");
                }
            }
        }
    }
}