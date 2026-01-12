using ContactManagement.Model;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.Configs
{
    public class ConnectionContext : DbContext
    {
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql(
                "Server=dpg-d5grv4t6ubrc73fi90qg-a.ohio-postgres.render.com;" +
                "Port=5432;Database=contact_management_20zh;" +
                "User Id=contact_management_20zh_user;" +
                "Password=tpYVx3dGAcdCRhyo0siGhwIDmValVjxR;"
            );
    }
}
