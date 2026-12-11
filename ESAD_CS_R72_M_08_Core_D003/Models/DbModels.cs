using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESAD_CS_R72_M_08_Core_D003.Models
{
    public class Batch
    {
        public int BatchId { get; set; }
        [Required, StringLength(50), Display(Name = "Batch Code")]
        public string BatchCode { get; set; } = string.Empty;
        public virtual ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
    }

    public class Trainee
    {
        public int TraineeId { get; set; }
        [Required, StringLength(50), Display(Name = "Trainee Name")]
        public string TraineeName { get; set; } = default!;
        [Required, StringLength(50), Display(Name = "Trainee Contact")]
        public string TraineeContact { get; set; } = default!;
        [Required, StringLength(50), Display(Name = "Email")]
        public string TraineeEmail { get; set; } = default!;
        [ForeignKey("Batch")]
        public int BatchId { get; set; }
        public virtual Batch? Batch { get; set; }

    }
    public class TraineeDbContext : DbContext
    {
        public TraineeDbContext(DbContextOptions<TraineeDbContext> options):base(options)
        {
            
        }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Trainee> Trainees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Batch>().HasData(new List<Batch>()
            {
                new Batch(){BatchId=1,BatchCode="ESAD-CS/PNTL-M/R72/01"},
                new Batch(){BatchId=2,BatchCode="NT/PNTL-M/R72/01"},
            });
        }
    }

}
