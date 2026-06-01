using System;
using System.Collections.Generic;


namespace SoftwareProjectEstimator
{
    public class ProjectEstimate
    { 
        public int EstimateId { get; set; }

        public int ClientId { get; set; }

        public string ProjectName { get; set; }

        public string ProjectType { get; set; }

        public string Status { get; set; }

        public DateTime DateCreated { get; set; }

        public List<EstimateItem> Items { get; set; }

        // Constructor
        public ProjectEstimate(int estimateId, int clientId, string projectName, string projectType)
        { 
            EstimateId = estimateId;
            ClientId = clientId;
            ProjectName = projectName;
            ProjectType = projectType;
            Status = "Draft";
            DateCreated = DateTime.Now;
            Items = new List<EstimateItem>();
        }

        public void AddItem(EstimateItem item)
        {
            Items.Add(item);
        }

        public decimal GetEstimateTotal()
        { 
            decimal total = 0;

            foreach (EstimateItem item in Items)
            {
                total += item.GetLineTotal();
            }

            return total;
        }

        // NEW 06/01/2026:
        // Needed so JSON can rebuild ProjectEstimate objects when loading from file.
        public ProjectEstimate()
        {
            Items = new List<EstimateItem>();
        }
    }
}