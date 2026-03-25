using ConsultingCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultingCRM.DataAccess.Configurations
{
    public class TasksConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            builder.HasKey(u => u.Id);

            //Properties
            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(t => t.Description)
                .HasMaxLength(5000);

            builder.Property(t => t.Priority)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.Deadline)
                .IsRequired();

            //Links


            //Indexes
            builder.HasIndex(p => p.Title);

            builder.HasIndex(p => p.CreatorId);

            builder.HasIndex(p => p.ProjectId);
        }
    }
}
