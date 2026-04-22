namespace contractexample.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public int ClientId { get; set; }   // Just an integer for now
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }  // Draft / Active / Expired / On Hold
        public string ServiceLevel { get; set; }
        public string? FilePath { get; set; } // Path to uploaded PDF
        public decimal? ContractValue { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastModified { get; set; } = DateTime.Now;
    }
}
