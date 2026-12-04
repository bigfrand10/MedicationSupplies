using MedicationSupplies.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Add this
using Microsoft.EntityFrameworkCore;

namespace MedicationSupplies.Data
{

    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<MedicalSupply> MedicalSupplies { get; set; }
        public DbSet<DeployedItem> DeployedItems { get; set; }
    }
}