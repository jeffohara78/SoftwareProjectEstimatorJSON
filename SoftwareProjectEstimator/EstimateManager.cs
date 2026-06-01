using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SoftwareProjectEstimator
{
    // Controls clients, project estimates, and reporting.
    public class EstimateManager
    {
        private List<Client> clients = new List<Client>();

        private List<ProjectEstimate> estimates = new List<ProjectEstimate>();

        private int nextClientId = 1001;

        private int nextEstimateId = 5001;

        // NEW 06/01/2026:
        // JSON file used to save and load client records.
        private string clientFilePath = "clients.json";

        // NEW 06/01/2026:
        // JSON file used to save and load project estimate records.
        private string estimateFilePath = "estimates.json";

        // NEW 06/01/2026:
        // Constructor runs automatically when EstimateManager is created.
        // This loads previous records before the menu is used.
        public EstimateManager()
        {
            LoadDataFromFiles();
        }



        public void AddClient()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("          ADD CLIENT");
            Console.WriteLine("================================");
            Console.WriteLine("Add a client who may request software, cybersecurity,");
            Console.WriteLine("or technology consulting services.");
            Console.WriteLine();
            Console.WriteLine("Example client: Desert Valley Dental");
            Console.WriteLine("Example email: admin@desertvalleydental.com");
            Console.WriteLine("Example business type: Healthcare, Retail, Legal, Small Business\n");

            Console.Write("Client name: ");
            string clientName = Console.ReadLine();

            Console.Write("Contact email: ");
            string contactEmail = Console.ReadLine();

            Console.Write("Business type: ");
            string businessType = Console.ReadLine();

            Client client = new Client(nextClientId, clientName, contactEmail, businessType);

            clients.Add(client);

            // NEW 06/01/2026:
            // Saves client records after a new client is added.
            SaveDataToFiles();

            Console.WriteLine($"\nClient added successfully. Client ID: {nextClientId}");

            nextClientId++;
        }

        public void ViewClients()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("          CLIENT LIST");
            Console.WriteLine("================================");

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients have been added yet.");
                return;
            }

            foreach (Client client in clients)
            {
                Console.WriteLine($"\nClient ID: {client.ClientId}");
                Console.WriteLine($"Name: {client.ClientName}");
                Console.WriteLine($"Email: {client.ContactEmail}");
                Console.WriteLine($"Business Type: {client.BusinessType}");
            }
        }

        public void CreateEstimate()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("      CREATE PROJECT ESTIMATE");
            Console.WriteLine("================================");

            if (clients.Count == 0)
            {
                Console.WriteLine("You must add a client before creating an estimate.");
                return;
            }

            DisplayClientSummary();

            Console.Write("\nEnter the Client ID for this estimate: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int clientId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Client ID.");
                return;
            }

            Client selectedClient = clients.Find(client => client.ClientId == clientId);

            if (selectedClient == null)
            {
                Console.WriteLine("No client with that ID was found.");
                return;
            }

            Console.WriteLine("\nProject examples:");
            Console.WriteLine("- Small business website");
            Console.WriteLine("- Internal inventory application");
            Console.WriteLine("- Cybersecurity assessment");
            Console.WriteLine("- Customer portal");
            Console.WriteLine("- Database cleanup and reporting tool\n");

            Console.Write("Project name: ");
            string projectName = Console.ReadLine();

            string projectType = GetProjectTypeFromUser();

            ProjectEstimate estimate = new ProjectEstimate(
                nextEstimateId,
                clientId,
                projectName,
                projectType
            );

            bool addingItems = true;

            while (addingItems)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("        ADD ESTIMATE ITEM");
                Console.WriteLine("================================");
                Console.WriteLine("Each estimate item is one piece of work for the project.");
                Console.WriteLine();
                Console.WriteLine("Examples:");
                Console.WriteLine("- Requirements gathering");
                Console.WriteLine("- User interface design");
                Console.WriteLine("- Database setup");
                Console.WriteLine("- Authentication system");
                Console.WriteLine("- Security review");
                Console.WriteLine("- Testing and bug fixes");
                Console.WriteLine();
                Console.WriteLine("The program calculates each item as:");
                Console.WriteLine("Estimated Hours x Hourly Rate = Line Total\n");

                Console.Write("Work description: ");
                string workDescription = Console.ReadLine();

                decimal estimatedHours = GetDecimalFromUser("Estimated hours, such as 2, 5, or 12.5: ");

                decimal hourlyRate = GetDecimalFromUser("Hourly rate, such as 75, 100, or 125.00: ");

                EstimateItem item = new EstimateItem(workDescription, estimatedHours, hourlyRate);

                estimate.AddItem(item);

                Console.Write("\nAdd another estimate item? Enter y or n: ");
                string choice = Console.ReadLine().ToLower();

                if (choice != "y")
                {
                    addingItems = false;
                }
            }

            estimates.Add(estimate);

            // NEW 06/01/2026:
            // Saves estimate records after a new estimate is created.
            SaveDataToFiles();

            Console.WriteLine("\nEstimate created successfully.");
            Console.WriteLine($"Estimate ID: {nextEstimateId}");
            Console.WriteLine($"Client: {selectedClient.ClientName}");
            Console.WriteLine($"Project: {estimate.ProjectName}");
            Console.WriteLine($"Estimated Total: {estimate.GetEstimateTotal():C}");

            nextEstimateId++;
        }

        public void ViewAllEstimates()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("        PROJECT ESTIMATES");
            Console.WriteLine("================================");

            if (estimates.Count == 0)
            {
                Console.WriteLine("No estimates have been created yet.");
                return;
            }

            foreach (ProjectEstimate estimate in estimates)
            {
                DisplayEstimate(estimate);
            }
        }

        public void UpdateEstimateStatus()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("      UPDATE ESTIMATE STATUS");
            Console.WriteLine("================================");

            if (estimates.Count == 0)
            {
                Console.WriteLine("No estimates are available.");
                return;
            }

            DisplayEstimateSummary();

            Console.Write("\nEnter the Estimate ID to update: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int estimateId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Estimate ID.");
                return;
            }

            ProjectEstimate estimate = estimates.Find(item => item.EstimateId == estimateId);

            if (estimate == null)
            {
                Console.WriteLine("No estimate with that ID was found.");
                return;
            }

            Console.WriteLine("\nChoose new status:");
            Console.WriteLine("1. Draft");
            Console.WriteLine("2. Sent to Client");
            Console.WriteLine("3. Approved");
            Console.WriteLine("4. Rejected");
            Console.WriteLine("5. Completed");
            Console.Write("Choose option 1 through 5: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                estimate.Status = "Draft";
            }
            else if (choice == "2")
            {
                estimate.Status = "Sent to Client";
            }
            else if (choice == "3")
            {
                estimate.Status = "Approved";
            }
            else if (choice == "4")
            {
                estimate.Status = "Rejected";
            }
            else if (choice == "5")
            {
                estimate.Status = "Completed";
            }
            else
            {
                Console.WriteLine("Invalid status option. No changes were made.");
                return;
            }

            // NEW 06/01/2026:
            // Saves the updated estimate status.
            SaveDataToFiles();

            Console.WriteLine($"Estimate {estimate.EstimateId} status updated to {estimate.Status}.");
        }

        public void ViewBusinessSummary()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("        BUSINESS SUMMARY");
            Console.WriteLine("================================");

            if (estimates.Count == 0)
            {
                Console.WriteLine("No estimates available yet.");
                return;
            }

            decimal totalEstimatedRevenue = 0;
            decimal approvedRevenue = 0;
            decimal pendingRevenue = 0;

            int draftCount = 0;
            int sentCount = 0;
            int approvedCount = 0;
            int rejectedCount = 0;
            int completedCount = 0;

            foreach (ProjectEstimate estimate in estimates)
            {
                decimal estimateTotal = estimate.GetEstimateTotal();

                totalEstimatedRevenue += estimateTotal;

                if (estimate.Status == "Draft")
                {
                    draftCount++;
                    pendingRevenue += estimateTotal;
                }
                else if (estimate.Status == "Sent to Client")
                {
                    sentCount++;
                    pendingRevenue += estimateTotal;
                }
                else if (estimate.Status == "Approved")
                {
                    approvedCount++;
                    approvedRevenue += estimateTotal;
                }
                else if (estimate.Status == "Rejected")
                {
                    rejectedCount++;
                }
                else if (estimate.Status == "Completed")
                {
                    completedCount++;
                    approvedRevenue += estimateTotal;
                }
            }

            Console.WriteLine($"Clients in System: {clients.Count}");
            Console.WriteLine($"Total Estimates: {estimates.Count}");
            Console.WriteLine();

            Console.WriteLine("--- Estimate Status Counts ---");
            Console.WriteLine($"Draft: {draftCount}");
            Console.WriteLine($"Sent to Client: {sentCount}");
            Console.WriteLine($"Approved: {approvedCount}");
            Console.WriteLine($"Rejected: {rejectedCount}");
            Console.WriteLine($"Completed: {completedCount}");
            Console.WriteLine();

            Console.WriteLine("--- Financial Summary ---");
            Console.WriteLine($"Total Estimated Revenue: {totalEstimatedRevenue:C}");
            Console.WriteLine($"Approved / Completed Revenue: {approvedRevenue:C}");
            Console.WriteLine($"Pending Potential Revenue: {pendingRevenue:C}");
        }

        private string GetProjectTypeFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose project type:");
                Console.WriteLine("1. Software Development");
                Console.WriteLine("2. Website / Web App");
                Console.WriteLine("3. Cybersecurity Assessment");
                Console.WriteLine("4. Database / Reporting");
                Console.WriteLine("5. IT Consulting");
                Console.Write("Choose option 1 through 5: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    return "Software Development";
                }
                else if (choice == "2")
                {
                    return "Website / Web App";
                }
                else if (choice == "3")
                {
                    return "Cybersecurity Assessment";
                }
                else if (choice == "4")
                {
                    return "Database / Reporting";
                }
                else if (choice == "5")
                {
                    return "IT Consulting";
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 5.");
                }
            }
        }

        private decimal GetDecimalFromUser(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                bool isValidDecimal = decimal.TryParse(input, out decimal value);

                if (isValidDecimal && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Please enter a positive number.");
            }
        }

        private void DisplayClientSummary()
        {
            Console.WriteLine("\n--- Current Clients ---");

            foreach (Client client in clients)
            {
                Console.WriteLine($"ID: {client.ClientId} | {client.ClientName} | {client.BusinessType}");
            }
        }

        private void DisplayEstimateSummary()
        {
            Console.WriteLine("\n--- Current Estimates ---");

            foreach (ProjectEstimate estimate in estimates)
            {
                Console.WriteLine($"Estimate ID: {estimate.EstimateId} | Project: {estimate.ProjectName} | Status: {estimate.Status} | Total: {estimate.GetEstimateTotal():C}");
            }
        }

        private void DisplayEstimate(ProjectEstimate estimate)
        {
            Client client = clients.Find(c => c.ClientId == estimate.ClientId);

            string clientName = client == null ? "Unknown Client" : client.ClientName;

            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"Estimate ID: {estimate.EstimateId}");
            Console.WriteLine($"Client: {clientName}");
            Console.WriteLine($"Project: {estimate.ProjectName}");
            Console.WriteLine($"Project Type: {estimate.ProjectType}");
            Console.WriteLine($"Status: {estimate.Status}");
            Console.WriteLine($"Date Created: {estimate.DateCreated}");

            Console.WriteLine("\nEstimate Items:");
            Console.WriteLine("Each item is calculated as: Estimated Hours x Hourly Rate = Line Total");
            Console.WriteLine();

            foreach (EstimateItem item in estimate.Items)
            {
                Console.WriteLine($"Work: {item.WorkDescription}");
                Console.WriteLine($"Estimated Hours: {item.EstimatedHours}");
                Console.WriteLine($"Hourly Rate: {item.HourlyRate:C}");
                Console.WriteLine($"Line Total: {item.GetLineTotal():C}");
                Console.WriteLine();
            }

            Console.WriteLine("Estimate Total:");
            Console.WriteLine("This is the combined total of all estimate item line totals.");
            Console.WriteLine($"Total Estimated Project Cost: {estimate.GetEstimateTotal():C}");
        }

        // NEW 06/01/2026:
        // Saves clients and estimates to JSON files.
        private void SaveDataToFiles()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string clientJson = JsonSerializer.Serialize(clients, options);

            string estimateJson = JsonSerializer.Serialize(estimates, options);

            File.WriteAllText(clientFilePath, clientJson);

            File.WriteAllText(estimateFilePath, estimateJson);
        }

        // NEW 06/01/2026:
        // Loads clients and estimates from JSON files when the program starts.
        private void LoadDataFromFiles()
        {
            if (File.Exists(clientFilePath))
            {
                string clientJson = File.ReadAllText(clientFilePath);

                if (!string.IsNullOrWhiteSpace(clientJson))
                {
                    clients = JsonSerializer.Deserialize<List<Client>>(clientJson);

                    if (clients == null)
                    {
                        clients = new List<Client>();
                    }
                }
            }

            if (File.Exists(estimateFilePath))
            {
                string estimateJson = File.ReadAllText(estimateFilePath);

                if (!string.IsNullOrWhiteSpace(estimateJson))
                {
                    estimates = JsonSerializer.Deserialize<List<ProjectEstimate>>(estimateJson);

                    if (estimates == null)
                    {
                        estimates = new List<ProjectEstimate>();
                    }
                }
            }

            // NEW 06/01/2026:
            // Prevents duplicate client IDs after loading old records.
            foreach (Client client in clients)
            {
                if (client.ClientId >= nextClientId)
                {
                    nextClientId = client.ClientId + 1;
                }
            }

            // NEW 06/01/2026:
            // Prevents duplicate estimate IDs after loading old records.
            foreach (ProjectEstimate estimate in estimates)
            {
                if (estimate.EstimateId >= nextEstimateId)
                {
                    nextEstimateId = estimate.EstimateId + 1;
                }

                // NEW 06/01/2026:
                // Safety check in case an older estimate loads without an item list.
                if (estimate.Items == null)
                {
                    estimate.Items = new List<EstimateItem>();
                }
            }
        }
    }
}