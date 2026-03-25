using ConsultingCRM.DataAccess.Repositories;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace ConsultingCRM.Infrastructure.BackgroundServices
{
    public class TaskOverdueService : ITaskOverdueService
    {
        private readonly ITasksRepository _tasksRepository;
        private readonly ILogger<TaskOverdueService> _logger;

        public TaskOverdueService(ITasksRepository tasksRepository, ILogger<TaskOverdueService> logger)
        {
            _tasksRepository = tasksRepository;
            _logger = logger;
        }

        [Queue("overdue-check")]
        public async Task FindAndFixUncheckedOverdueTasks()
        {
            var findedTasks = await _tasksRepository.FindAndFixUncheckedOverdueTasks();

            if (findedTasks.Result!.Count != 0)
            {
                _logger.LogInformation("Tasks were overdue: \n{tasks}", string.Join("\n", findedTasks.Result));
            }
        }
    }
}
