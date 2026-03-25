
namespace ConsultingCRM.Infrastructure.BackgroundServices
{
    public interface ITaskOverdueService
    {
        Task FindAndFixUncheckedOverdueTasks();
    }
}