using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Assign1VetClinic.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required]
        public string MicrochipId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Species { get; set; }

        // FK to Doctor
        [Required]
        public int VetDoctorId { get; set; }

        // DO NOT validate navigation props
        [ValidateNever]
        public VetDoctor VetDoctor { get; set; }

        // 1:1 mapping
        [ValidateNever]
        public PetProfile PetProfile { get; set; }
    }
}
