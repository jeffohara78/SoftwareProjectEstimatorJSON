namespace SoftwareProjectEstimator
{
    public class EstimateItem
    { 
        public string WorkDescription { get; set; }

        public decimal EstimatedHours { get; set; }

        public decimal HourlyRate { get; set; }


        // Constructor
        public EstimateItem(string workDescrtion, decimal estimatedHours, decimal hourlyRate)
        { 
            WorkDescription = workDescrtion;
            EstimatedHours = estimatedHours;
            HourlyRate = hourlyRate;
        }

        // Calculates the cost for this one estimate item
        public decimal GetLineTotal()
        {
            return EstimatedHours * HourlyRate;
        }

        // NEW 06/01/2026:
        // Needed so JSON can rebuild EstimateItem objects when loading from file.
        public EstimateItem()
        {
        }
    }
}