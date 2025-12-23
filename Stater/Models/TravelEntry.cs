using System.ComponentModel.DataAnnotations;

namespace USATravelTracker.Models
{
    public class TravelEntry
    {
        [Key]
        public int Id { get; set; }

        public int? No { get; set; }

        [Required]
        [Display(Name = "Visa Type")]
        public string VisaType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Entry Date")]
        [DataType(DataType.Date)]
        public DateTime EntryDate { get; set; }

        [Required]
        [Display(Name = "Exit Date")]
        [DataType(DataType.Date)]
        public DateTime ExitDate { get; set; }

        [Display(Name = "Passport Number")]
        public string? PassportNumber { get; set; }

        [Display(Name = "I-797 Number")]
        public string? I797Number { get; set; }

        [Display(Name = "I-94 Number")]
        public string? I94Number { get; set; }

        [Display(Name = "Days Inside USA")]
        public int DaysInsideUSA { get; set; }

        public int? Year { get; set; }

        [Display(Name = "Mode of Travel")]
        public string? Mode { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedDate { get; set; }
    }
}
