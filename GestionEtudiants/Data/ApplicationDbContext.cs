
using GestionEtudiants.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEtudiants.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; } = null!;
    }
}
