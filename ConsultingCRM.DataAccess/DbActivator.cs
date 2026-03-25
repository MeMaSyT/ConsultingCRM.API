using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultingCRM.DataAccess
{
    public static class DbActivator
    {
        public static async Task Activate(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ConsultingCrmDbContext>();

            await context.Database.MigrateAsync();

            //Seed data
            if (!context.Users.Any())
            {
                var users = new List<UserEntity>
                { 
                    new(){
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FullName = "Admin",
                    Email = "admin@test.ru",
                    Password = "123456",
                    Role = RoleEnum.Admin,
                    CreatedAt = DateTime.UtcNow,
                    },
                    new(){
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FullName = "Manager",
                    Email = "manager@test.ru",
                    Password = "123456",
                    Role = RoleEnum.Manager,
                    CreatedAt = DateTime.UtcNow,
                    },
                    new(){
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    FullName = "Executor",
                    Email = "executor@test.ru",
                    Password = "123456",
                    Role = RoleEnum.Executor,
                    CreatedAt = DateTime.UtcNow,
                    }
                };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }

            if (!context.Projects.Any())
            {
                var projects = new List<ProjectEntity>
                {
                    new(){
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Name = "Тестовый проект 1",
                    Description = "Описание 123",
                    ClientName = "Важный клиент",
                    CreatedAt = DateTime.UtcNow,
                    Deadline = DateTime.UtcNow + TimeSpan.FromDays(10),
                    Status = ProjectStatusEnum.Draft,
                    CreatedBy = Guid.Parse("11111111-1111-1111-1111-111111111111") //Admin
                    },
                    new(){
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Name = "Проект N",
                    Description = "Описание 111",
                    ClientName = "Клиен N",
                    CreatedAt = DateTime.UtcNow,
                    Deadline = DateTime.UtcNow + TimeSpan.FromDays(365),
                    Status = ProjectStatusEnum.Active,
                    CreatedBy = Guid.Parse("22222222-2222-2222-2222-222222222222") //Manager
                    }
                };

                await context.Projects.AddRangeAsync(projects);
                await context.SaveChangesAsync();
            }

            if (!context.Tasks.Any())
            {
                var tasks = new List<TaskEntity>
                {
                    new(){
                    Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    Title = "Сделать ...",
                    Description = "Описание 444",
                    Priority = TaskPriorityEnum.Medium,
                    Status = TaskStatusEnum.InProgress,
                    CreatedAt = DateTime.UtcNow,
                    Deadline = DateTime.UtcNow + TimeSpan.FromDays(1),
                    BlockReason = "",
                    AssigneeId = Guid.Parse("33333333-3333-3333-3333-333333333333"), //Executor
                    CreatorId = Guid.Parse("11111111-1111-1111-1111-111111111111"), //Admin
                    ProjectId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") //Тестовый проект 1
                    },
                    new(){
                    Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                    Title = "Исправить ...",
                    Description = "111 Описание 111",
                    Priority = TaskPriorityEnum.Critical,
                    Status = TaskStatusEnum.InProgress,
                    CreatedAt = DateTime.UtcNow,
                    Deadline = DateTime.UtcNow + TimeSpan.FromMinutes(1), //Через минуту просрочится
                    BlockReason = "",
                    AssigneeId = Guid.Parse("33333333-3333-3333-3333-333333333333"), //Executor
                    CreatorId = Guid.Parse("22222222-2222-2222-2222-222222222222"), //Manager
                    ProjectId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") //Тестовый проект 1
                    },
                    new(){
                    Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                    Title = "Составить ...",
                    Description = "123 ____ 321",
                    Priority = TaskPriorityEnum.Low,
                    Status = TaskStatusEnum.New,
                    CreatedAt = DateTime.UtcNow,
                    Deadline = DateTime.UtcNow + TimeSpan.FromDays(10),
                    BlockReason = "",
                    AssigneeId = Guid.Parse("33333333-3333-3333-3333-333333333333"), //Executor
                    CreatorId = Guid.Parse("22222222-2222-2222-2222-222222222222"), //Manager
                    ProjectId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") //Проект N
                    },
                };

                await context.Tasks.AddRangeAsync(tasks);
                await context.SaveChangesAsync();
            }
        }
    }
}
