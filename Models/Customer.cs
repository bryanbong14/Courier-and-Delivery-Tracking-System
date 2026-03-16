using System;
using System.ComponentModel.DataAnnotations;

namespace CourierTrackingSystem.Models
{
    public partial class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name must be less than 100 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string PasswordHash { get; set; } = null!;

        [Phone(ErrorMessage = "Invalid Phone number")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
