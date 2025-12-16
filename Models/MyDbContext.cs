using Microsoft.EntityFrameworkCore;

namespace SSAB_LIA_API.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<WarehouseSlot> WarehouseSlots { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<EventHistory> EventHistorys { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<WarehouseSlot>()
                .HasOne(ws => ws.Warehouse)
                .WithMany(w => w.WarehouseSlots)
                .HasForeignKey(ws => ws.WarehouseId);

            
        }
    }
}
