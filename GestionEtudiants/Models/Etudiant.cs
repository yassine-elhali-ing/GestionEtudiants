
using System.ComponentModel.DataAnnotations;

namespace GestionEtudiants.Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        public int Age { get; set; }

        public string? Email { get; set; }
    }
}
