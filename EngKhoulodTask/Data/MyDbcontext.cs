using EngKhoulodTask.Models;
using Microsoft.EntityFrameworkCore;

namespace EngKhoulodTask.Data
{
    public class MyDbcontext:DbContext
    {
        public MyDbcontext(DbContextOptions<MyDbcontext> options) : base(options) { }
        public DbSet<Members> Members { get; set; }
        public DbSet<Projectt> Projectss { get; set; }
        public DbSet<MyTask> Tasks { get; set; }  
    }

}
