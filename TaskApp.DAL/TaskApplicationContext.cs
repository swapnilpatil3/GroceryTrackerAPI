using Microsoft.EntityFrameworkCore;
using TaskApp.Model;

namespace TaskApp.DAL
{
    public class TaskApplicationContext : DbContext
    {
        public TaskApplicationContext(DbContextOptions<TaskApplicationContext> options)
            : base(options)
        {
        }

        // ✅ Tables
        public DbSet<GroceryPlanModel> GroceryPlans { get; set; }
        public DbSet<GroceryItemModel> GroceryItems { get; set; }
        public DbSet<User> Users { get; set; }   // ✅ THIS FIXES YOUR ERROR

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Relationship: One Plan → Many Items
            modelBuilder.Entity<GroceryItemModel>()
                .HasOne<GroceryPlanModel>()
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}