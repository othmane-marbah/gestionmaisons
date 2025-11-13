using System;
using System.ComponentModel.DataAnnotations;

namespace GESTION-MAISON.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire.")]
        public DateTime DateFin { get; set; }

        public int MaisonId { get; set; } // Foreign key for the Maison entity
        public Maison Maison { get; set; } // Navigation property
    }
}