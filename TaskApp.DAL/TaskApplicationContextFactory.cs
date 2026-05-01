using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskApp.DAL
{
    public class TaskApplicationContextFactory : IDesignTimeDbContextFactory<TaskApplicationContext>
    {
        public TaskApplicationContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TaskApplicationContext>();

            optionsBuilder.UseSqlServer("Server=SWAPNILPATIL\\SQLEXPRESS;Database=GroceryDB;Trusted_Connection=True;TrustServerCertificate=True");

            return new TaskApplicationContext(optionsBuilder.Options);
        }
    }
}