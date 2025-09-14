using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pacho.Models
{
    public class Disease
    {
        [Key] public int IdDisease { get; set; }

        [Required, Display(Name = "Nombre científico")]
        public string ScientificName { get; set; }

        [Required, Display(Name = "Nombre común")]
        public string CommonName { get; set; }

        public string Description { get; set; }
        public string Symptoms { get; set; }
        public string Conditions { get; set; }

        // Ya NO usaremos una ruta. Puedes mantenerla si ya existe, pero no la uses.
        public string? ReferenceImage { get; set; } // opcional

        // 🔐 Aquí va la imagen CIFRADA (no base64, no texto)
        [Column(TypeName = "varbinary(max)")]
        public byte[]? ReferenceImageEncrypted { get; set; }

        // Para responder con el tipo correcto al navegador
        public string? ReferenceImageContentType { get; set; }

        public bool Asset { get; set; } = true;
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public int TreatmentsTotal { get; set; } = 0;
    }
}