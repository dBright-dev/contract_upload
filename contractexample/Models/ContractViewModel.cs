using System.ComponentModel.DataAnnotations;

namespace contractexample.Models
{
    public class ContractViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Client ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Client ID must be a positive number")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        public string ServiceLevel { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Contract value must be positive")]
        public decimal? ContractValue { get; set; }

        public IFormFile? PdfFile { get; set; }
    }
}
