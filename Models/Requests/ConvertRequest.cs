using System.ComponentModel.DataAnnotations;

namespace UnitConverter.Models.Requests
{
    public class ConvertRequest
    {
        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string FromUnit { get; set; } = string.Empty;

        [Required]
        public string ToUnit { get; set; } = string.Empty;

        [Required]
        public double Value { get; set; }
    }
}