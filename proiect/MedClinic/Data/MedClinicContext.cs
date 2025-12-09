using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MedClinic.Models;

namespace MedClinic.Data
{
    public class MedClinicContext : DbContext
    {
        public MedClinicContext (DbContextOptions<MedClinicContext> options)
            : base(options)
        {
        }

        public DbSet<MedClinic.Models.Specialization> Specialization { get; set; } = default!;
        public DbSet<MedClinic.Models.Doctor> Doctor { get; set; } = default!;
        public DbSet<MedClinic.Models.Appointment> Appointment { get; set; } = default!;
        public DbSet<MedClinic.Models.InsurancePrediction> InsurancePrediction { get; set; } = default!;
        public DbSet<MedClinic.Models.Patient> Patient { get; set; } = default!;
    }
}
