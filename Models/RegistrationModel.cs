using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    public int Id { get; set; }
    public int EventId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [RegularExpression(@"^\+?[\d\s\-\(\)]{7,20}$", ErrorMessage = "Phone number format is invalid.")]
    public string Phone { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select an event.")]
    public int SelectedEventId { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public bool IsConfirmed { get; set; } = true;
    public string ConfirmationCode { get; set; } = string.Empty;
}
