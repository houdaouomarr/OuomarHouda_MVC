using Microsoft.EntityFrameworkCore;
using OuomarHouda_MVC.Models;

namespace OuomarHouda_MVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserViewModel> Users { get; set; }
        public DbSet<JournalEntryViewModel> JournalEntries { get; set; }
    }
}