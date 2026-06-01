namespace SoftwareProjectEstimator
{ 
    public class Client
    {
        public int ClientId { get; set; }

        public string ClientName { get; set; }

        public string ContactEmail { get; set; }

        public string BusinessType { get; set; }

        // Constructor
        public Client(int clientId, string clientName, string contactEmail, string businessType)
        { 
            ClientId = clientId;
            ClientName = clientName;
            ContactEmail = contactEmail;
            BusinessType = businessType;
        }

        // NEW 06/01/2026:
        // Needed so JSON can rebuild Client objects when loading from file.
        public Client()
        {
        }
    }
}