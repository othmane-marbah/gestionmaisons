using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GESTION-MAISON.Models
{
    public class Maison
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        [StringLength(100, ErrorMessage = "L'adresse ne peut pas dépasser 100 caractères.")]
        public string Adresse { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire.")]
        [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être un nombre positif.")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "Le type est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le type ne peut pas dépasser 50 caractères.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Le nombre de chambres est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "Le nombre de chambres doit être au moins 1.")]
        public int NbrChambres { get; set; }

        [Required(ErrorMessage = "La disponibilité est obligatoire.")]
        public bool Disponibilité { get; set; }

        [JsonIgnore] // Ignore cette propriété lors de la sérialisation JSON
        public ICollection<Reservation> Reservations { get; set; }

        public Maison()
        {
            Adresse = string.Empty;
            Type = string.Empty;
            Reservations = new List<Reservation>();
        }
    }
}