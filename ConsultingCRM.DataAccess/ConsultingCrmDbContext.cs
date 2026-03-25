using ConsultingCRM.Core.Entities;
using ConsultingCRM.DataAccess.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ConsultingCRM.DataAccess
{
    public class ConsultingCrmDbContext(DbContextOptions<ConsultingCrmDbContext> options)
        : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsersConfiguration());
            modelBuilder.ApplyConfiguration(new ProjectsConfiguration());
            modelBuilder.ApplyConfiguration(new TasksConfiguration());

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<ProjectEntity> Projects { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
    }
}
