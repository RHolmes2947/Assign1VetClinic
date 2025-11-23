using Microsoft.EntityFrameworkCore;
using Assign1VetClinic.Models;

namespace Assign1VetClinic.Data
{
    public class VetClinicContext : DbContext
    {
        public VetClinicContext(DbContextOptions<VetClinicContext> options)
            : base(options)
        {
        }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1-to-1 relationship: Pet has exactly 1 PetProfile
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.PetProfile)
                .WithOne(pp => pp.Pet)
                .HasForeignKey<PetProfile>(pp => pp.PetId);

            modelBuilder.Entity<VetDoctor>().HasData(
    new VetDoctor { Id = 1, Name = "Dr. Smith", Specialty = "General" },
    new VetDoctor { Id = 2, Name = "Dr. Lee", Specialty = "Surgery" },
    new VetDoctor { Id = 3, Name = "Dr. Patel", Specialty = "Dermatology" }
);

            // Seed Pets (4 pets)
            modelBuilder.Entity<Pet>().HasData(
                new Pet { Id = 1, MicrochipId = "MC1001", Name = "Buddy", Species = "Dog", VetDoctorId = 1 },
                new Pet { Id = 2, MicrochipId = "MC1002", Name = "Mittens", Species = "Cat", VetDoctorId = 2 },
                new Pet { Id = 3, MicrochipId = "MC1003", Name = "Charlie", Species = "Dog", VetDoctorId = 2 },
                new Pet { Id = 4, MicrochipId = "MC1004", Name = "Luna", Species = "Rabbit", VetDoctorId = 3 }
            );

            // Seed PetProfiles (one for each pet)
            modelBuilder.Entity<PetProfile>().HasData(
                new PetProfile { Id = 1, PetId = 1, VetNotes = "Healthy. Annual checkup completed." },
                new PetProfile { Id = 2, PetId = 2, VetNotes = "Mild allergy. Prescribed hypoallergenic diet." },
                new PetProfile { Id = 3, PetId = 3, VetNotes = "Post-surgery follow-up. Healing well." },
                new PetProfile { Id = 4, PetId = 4, VetNotes = "Routine vaccination done." }
            );
        }
    }
}
