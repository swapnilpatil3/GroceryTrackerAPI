using TaskApp.Model;

namespace TaskApp.Service
{
    public interface IGroceryService
    {
        Task<GroceryPlanModel> CreatePlan(GroceryPlanModel model);
    }
}