using System.ComponentModel.DataAnnotations;

namespace ITELECTPROJECT202.Models
{
    public class FeedbackFormModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Concern is required.")]
        public string Concern { get; set; } = string.Empty;
    }
}
