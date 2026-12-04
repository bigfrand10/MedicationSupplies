using System.ComponentModel.DataAnnotations;

namespace MedicationSupplies.Models
{
    public class ErrorViewModel
    {
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
