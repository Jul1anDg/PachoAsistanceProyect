using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Pacho.Models.ViewModels
{
    public class ExpertRegistrationViewModel
    {
        // Datos de usuario
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string LastName { get; set; }

        // Datos de experto
        [Required]
        public string ExperienceType { get; set; }

        [Required]
        [Range(0, 100)]
        public decimal ExperienceYears { get; set; }
    }
}
