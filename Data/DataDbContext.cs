using MesureDisciplinaire.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MesureDisciplinaire.Data
{
    public class DataDbContext : DbContext
    {    
        public DataDbContext( DbContextOptions<DataDbContext> options) : base( options ) { 
            
        }

        // Fluent API : configure the relationship between entities
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            
            modelBuilder.Entity<User>()
            .HasOne(u => u.Supervisor)
            .WithMany()
            .HasForeignKey(u => u.SupervisorId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .Property(u => u.SupervisorId)
                .IsRequired(false);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
               .HasIndex(u => u.CIN)
               .IsUnique();

            modelBuilder.Entity<Notification>()
               .HasOne(n => n.User)
               .WithMany(u => u.Notifications)
               .HasForeignKey(n => n.UserId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<UserAr>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.user)
                      .WithOne(u => u.userAr)
                      .HasForeignKey<UserAr>(e => e.Id);
            });

            modelBuilder.Entity<SanctionRequest>()
                .HasKey(s => s.Id );

            modelBuilder.Entity<Fault>()
               .HasKey(s => s.Id);

            modelBuilder.Entity<SanctionRequest>()
            .HasOne(s => s.Employee)
            .WithMany()
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanctionRequest>()
            .HasOne(s => s.LastValidator)
            .WithMany()
            .HasForeignKey(s => s.LastValidatorId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanctionRequest>()
            .HasOne(s => s.Requester)
            .WithMany()
            .HasForeignKey(s => s.RequesterId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanctionRequest>()
            .HasOne(s => s.Fault)
            .WithMany()
            .HasForeignKey(s => s.FaultId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RequestStatuses>()
            .HasKey(rs => new { rs.SanctionId, rs.ValidatorId });

            modelBuilder.Entity<SanctionRequest>()
            .HasOne(s => s.Decision)
            .WithOne(d => d.Sanction)
            .HasForeignKey<Decision>(d => d.SanctionId);

            modelBuilder.Entity<Decision>()
               .HasIndex(d => d.SanctionId)
               .IsUnique();

            modelBuilder.Entity<SanctionRequest>()
                .HasOne(sr => sr.Meeting)
                .WithOne(m => m.Sanction)
                .HasForeignKey<Meeting>(m => m.SanctionId);

            modelBuilder.Entity<Decision>()
               .HasOne(d => d.Meeting)
               .WithOne(m => m.Decision)
               .HasForeignKey<Meeting>(m => m.DecisionId);


            
            modelBuilder.Entity<Employee>()
                .Property(e => e.Birth_Date)
                .HasColumnType("date");

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserAr> UserArs { get; set; }
        public DbSet<SanctionRequest> SanctionRequests { get; set; }
        public DbSet<Fault> Faults { get; set; }
        public DbSet<RequestStatuses> RequestStatuses { get; set; }
        public DbSet<Decision> Decisions {  get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<Employee> Employees {  get; set; }
    }
}
