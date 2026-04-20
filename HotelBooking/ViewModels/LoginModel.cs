using System.ComponentModel.DataAnnotations;

namespace HotelBooking.ViewModels
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Необхідно вказати логін (Email)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Необхідно вказати пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; } = "/";
    }
}