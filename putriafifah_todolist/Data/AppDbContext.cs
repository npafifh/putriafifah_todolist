using Microsoft.EntityFrameworkCore;
using putriafifah_todolist.Models;

namespace putriafifah_todolist.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }
    }
}
