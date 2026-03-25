using ConsultingCRM.Core.Entities;
using ConsultingCRM.Core.Enums;
using ConsultingCRM.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace ConsultingCRM.API.Controllers
{
    [ApiController]
    [Route("/dev/")]
    public class DebugController : Controller
    {
        private readonly ConsultingCrmDbContext _context;

        public DebugController(ConsultingCrmDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Добавить задачу с дедлайном через 20 секунд
        /// </summary>
        [HttpPost("add-overdue")]
        public async Task<ActionResult> AddTaskWithEdgeDeadline()
        {
            var task = new TaskEntity()
            {
                Id = Guid.NewGuid(),
                Title = "Просроченная задача",
                Description = "Эта задача отметится как просроченная через 20 секунд",
                Priority = TaskPriorityEnum.Medium,
                Status = TaskStatusEnum.InProgress,
                CreatedAt = DateTime.UtcNow,
                Deadline = DateTime.UtcNow + TimeSpan.FromSeconds(20),
                BlockReason = "",
                AssigneeId = Guid.Parse("33333333-3333-3333-3333-333333333333"), //Executor
                CreatorId = Guid.Parse("11111111-1111-1111-1111-111111111111"), //Admin
                ProjectId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") //Тестовый проект 1
            };
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
