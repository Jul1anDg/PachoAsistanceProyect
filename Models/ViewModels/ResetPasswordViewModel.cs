using System.ComponentModel.DataAnnotations;

namespace Pacho.Models.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string Token { get; set; } = "";

        [Required, DataType(DataType.Password), MinLength(8)]
        [Display(Name = "Nueva contraseña")]
        public string NewPassword { get; set; } = "";

        [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmPassword { get; set; } = "";
    }
}
