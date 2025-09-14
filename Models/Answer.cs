using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Pacho.Models
{
    public class Answer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Texto de la respuesta")]
        public string AnswerText { get; set; }

        [Display(Name = "¿Es una respuesta correcta?")]
        public bool IsCorrect { get; set; }  // permite respuestas múltiples correctas

        [ForeignKey("Question")]
        public int QuestionId { get; set; }
        public bool IsActive { get; set; } = true;

        public Question Question { get; set; }
        public ICollection<ExpertAnswer> ExpertAnswers { get; set; } = new List<ExpertAnswer>();

    }

}
