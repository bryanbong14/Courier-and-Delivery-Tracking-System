using System.ComponentModel.DataAnnotations;

namespace CourierTrackingSystem.ViewModels
{
    public class SendParcelViewModel
    {
        // Sender Information
        [Required(ErrorMessage = "Sender Name is required")]
        public string SenderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sender Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string SenderEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sender Address is required")]
        public string SenderAddress { get; set; } = string.Empty;

        // Receiver Information
        [Required(ErrorMessage = "Receiver Name is required")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Receiver Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string ReceiverEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Receiver Address is required")]
        public string ReceiverAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Receiver City is required")]
        public string ReceiverCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Receiver Phone is required")]
        public string ReceiverPhone { get; set; } = string.Empty;

        // Parcel Details
        [Required(ErrorMessage = "Parcel weight is required")]
        [Range(0.1, double.MaxValue, ErrorMessage = "Weight must be positive")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;
    }
}
