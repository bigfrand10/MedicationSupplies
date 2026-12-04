using System.ComponentModel.DataAnnotations;

namespace MedicationSupplies.Models
{
    public class MedicalSupply
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SYSTEM HALT: You must provide a Name for this supply.")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags and script characters (< >) are strictly prohibited.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "SYSTEM HALT: You must select a Category (e.g., Pump, Sensor).")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags and script characters (< >) are strictly prohibited.")]
        public string Category { get; set; } // e.g., Insulin, CGM, Pump Cartridge

        public int Quantity { get; set; }

        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags and script characters (< >) are strictly prohibited.")]
        public string Unit { get; set; } // e.g., Vials, Boxes, Sensors
    }
}