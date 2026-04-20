using System.ComponentModel.DataAnnotations;

namespace HotelBooking.ViewModels
{
    public class ProfileModel
    {
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть поточний пароль")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть новий пароль")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Підтвердіть новий пароль")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Нові паролі не співпадають")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}