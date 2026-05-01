using TaskApp.DAL;
using TaskApp.Model;

namespace TaskApp.Service
{
    public class GroceryService : IGroceryService
    {
        private readonly TaskApplicationContext _context;

        public GroceryService(TaskApplicationContext context)
        {
            _context = context;
        }

        public async Task<GroceryPlanModel> CreatePlan(GroceryPlanModel model)
        {
            var newPlan = new GroceryPlanModel
            {
                PlanName = model.PlanName
            };

            _context.GroceryPlans.Add(newPlan);
            await _context.SaveChangesAsync();

            if (model.Items != null && model.Items.Any())
            {
                foreach (var item in model.Items)
                {
                    var newItem = new GroceryItemModel
                    {
                        PlanId = newPlan.Id,
                        ItemName = item.ItemName,
                        Quantity = item.Quantity,
                        Unit = item.Unit
                    };

                    _context.GroceryItems.Add(newItem);
                }

                await _context.SaveChangesAsync();
            }

            return newPlan;
        }
    }
}