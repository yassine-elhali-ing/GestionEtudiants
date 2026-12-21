
using System.ComponentModel.DataAnnotations;

namespace GestionEtudiants.Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        public string Prenom { get; set; } = string.Empty;

        [Range(15, 100, ErrorMessage = "L’âge doit être entre 15 et 100 ans.")]
        public int Age { get; set; }

        [EmailAddress(ErrorMessage = "Adresse email invalide.")]
        public string? Email { get; set; }
    }
}
