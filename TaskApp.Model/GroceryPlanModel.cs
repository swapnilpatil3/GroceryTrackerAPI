using System.ComponentModel.DataAnnotations;

namespace TaskApp.Model
{
    public class GroceryPlanModel
    {
        [Key]
        public int Id { get; set; }

        public string PlanName { get; set; }

        public List<GroceryItemModel> Items { get; set; }
    }
}