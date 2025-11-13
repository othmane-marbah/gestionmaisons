using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GESTION-MAISON.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La maison est obligatoire.")]
        public int MaisonId { get; set; }

        [Required(ErrorMessage = "Le locataire est obligatoire.")]
        public int LocataireId { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        [DataType(DataType.DateTime)]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire.")]
        [DataType(DataType.DateTime)]
        public DateTime DateFin { get; set; }

        [Required(ErrorMessage = "Le statut est obligatoire.")]
        [StringLength(20, ErrorMessage = "Le statut ne peut pas dépasser 20 caractères.")]
        public string Statut { get; set; }

        [Required(ErrorMessage = "Le montant est obligatoire.")]
        [Range(0, double.MaxValue, ErrorMessage = "Le montant doit être un nombre positif.")]
        public decimal Montant { get; set; }

        [JsonIgnore] // Ignore cette propriété lors de la sérialisation JSON
        public Maison? Maison { get; set; }

        [JsonIgnore] // Ignore cette propriété lors de la sérialisation JSON
        public Locataire? Locataire { get; set; }

        public Reservation()
        {
            MaisonId = 0;
            LocataireId = 0;
            DateDebut = DateTime.MinValue;
            DateFin = DateTime.MinValue;
            Statut = string.Empty;
            Montant = 0;
        }
    }
}