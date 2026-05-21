using System.ComponentModel.DataAnnotations;

namespace BidOneAssessment.Models
{
    public class Person
    {
        [Required]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "First name can only contain letters")]
        public string? FirstName { get; set;  }

        [Required]
        [RegularExpression(@"^[a-zA-Z\s\-']+$", ErrorMessage = "Last name can only contain letters")]
        public string? LastName { get; set; }
    }
}
