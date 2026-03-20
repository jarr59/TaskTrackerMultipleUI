using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Data
{
    internal class TaskTrackerDbContext : DbContext
    {
        public TaskTrackerDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<TaskEntity> TaskEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
