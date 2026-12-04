using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MedicationSupplies.Models
{

    public class DeployedItem : IValidatableObject
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int OriginalSupplyId { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? ItemName { get; set; }

        [Required(ErrorMessage = "SYSTEM HALT: Body location is required.")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string BodyLocation { get; set; }

        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? LotNumber { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? SerialNumber { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? PairingNumber { get; set; }

        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? CgmAccuracyNotes { get; set; }
        public double? TotalInsulinUsed { get; set; }

        public DateTime? ExpirationDate { get; set; }
        public DateTime? DateInserted { get; set; }
        public bool IsActive { get; set; } = true;
        public bool? LastedFullLife { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "SECURITY HALT: HTML tags (< >) are prohibited.")]
        public string? ErrorMessage { get; set; }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var deviceName = ItemName?.ToLower() ?? "";

            if (deviceName.Contains("dexcom") || deviceName.Contains("sensor") || deviceName.Contains("libre"))
            {
                if (string.IsNullOrWhiteSpace(SerialNumber))
                {
                    yield return new ValidationResult("SYSTEM HALT: Sensors require a Serial/Transmitter Number.", new[] { nameof(SerialNumber) });
                }

                if (deviceName.Contains("dexcom") && (string.IsNullOrWhiteSpace(PairingNumber) || !Regex.IsMatch(PairingNumber, @"^\d{4}$")))
                {
                    yield return new ValidationResult("INVALID FORMAT: Dexcom requires a 4-digit Pairing Code.", new[] { nameof(PairingNumber) });
                }
            }

            else if (deviceName.Contains("mobi") || deviceName.Contains("pump") || deviceName.Contains("t:slim"))
            {
                if (string.IsNullOrWhiteSpace(SerialNumber))
                {
                    yield return new ValidationResult("SYSTEM HALT: Pumps require a Serial Number for warranty and support tracking.", new[] { nameof(SerialNumber) });
                }
                if (deviceName.Contains("mobi") && string.IsNullOrWhiteSpace(PairingNumber))
                {
                    yield return new ValidationResult("SYSTEM HALT: Mobi requires a mobile Pairing Code.", new[] { nameof(PairingNumber) });
                }
            }

            else if (deviceName.Contains("infusion") || deviceName.Contains("tubing") || deviceName.Contains("cartridge") || deviceName.Contains("set"))
            {
                if (string.IsNullOrWhiteSpace(LotNumber))
                {
                    yield return new ValidationResult("SYSTEM HALT: Disposable supplies require a Lot Number in case of manufacturer recalls.", new[] { nameof(LotNumber) });
                }
            }
        }
    }
    }