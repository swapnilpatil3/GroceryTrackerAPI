using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskApp.Model
{
    public class GroceryItemModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ItemId { get; set; }

        public int PlanId { get; set; }   // FK

        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }

        // ❌ NO navigation property here
        // REMOVE THIS IF EXISTS:
        // public GroceryPlanModel GroceryPlan { get; set; }
    }
}