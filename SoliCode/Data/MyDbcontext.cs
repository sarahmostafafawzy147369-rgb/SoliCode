using Microsoft.EntityFrameworkCore;
using SoliCode.Models;

namespace SoliCode.Data
{
    public class MyDbcontext:DbContext
    {
        public MyDbcontext(DbContextOptions options) : base(options) { }
        public DbSet <User> users { get; set; }
        public DbSet <Myuser> musers { get; set; }
        
    }
}
