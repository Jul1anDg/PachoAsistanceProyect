using System.ComponentModel.DataAnnotations;

namespace Pacho.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required, EmailAddress, Display(Name = "Correo")]
        public string Email { get; set; } = "";
    }
}
