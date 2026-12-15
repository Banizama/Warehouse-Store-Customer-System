//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramEntities.Users;

namespace WarehouseProgram
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Item> Items { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Item>(entity =>
            {
                entity.UseTptMappingStrategy();

                entity.ToTable("Items", schema: "AllItems");

                entity.Property(e => e.ItemId).HasColumnName("item_id");
                entity.HasKey(e => e.ItemId).HasName("item_id");

                entity.Property(e => e.ItemTitle).IsRequired().HasColumnName("item_title");
                entity.Property(e => e.ItemDescription).IsRequired().HasColumnName("item_description");
                entity.Property(e => e.ItemPrice).IsRequired().HasColumnName("item_price");
                entity.Property(e => e.ItemType).IsRequired().HasColumnName("item_type");
                entity.Property(e => e.WarehouseId).IsRequired().HasColumnName("warehouse_id");
                entity.Property(e => e.StoreId).HasColumnName("store_id");

                entity
                    .HasOne<Store>(i => i.Store)
                    .WithMany(s => s.storedItems)
                    .HasForeignKey(i => i.StoreId);
                
                entity
                    .HasOne<Warehouse>(i => i.Warehouse)
                    .WithMany()
                    .HasForeignKey(i => i.WarehouseId);

            });

            modelBuilder.Entity<ElectronicItem>(entity =>
            {
                entity.ToTable("ElectronicItems", schema: "AllItems");
                entity.Property(e => e.ItemWarranty).HasColumnName("item_waranty");
                
            });

            modelBuilder.Entity<FoodProductItem>(entity =>
            {
                entity.ToTable("DairyProducts", schema: "AllItems");
                entity.Property(e => e.ExpirationDate).HasColumnName("expiration_date");
                entity.Property(e => e.Ingredients).HasColumnName("ingredients");
                
            });

            modelBuilder.Entity<FurnitureItem>(entity =>
            {
                entity.ToTable("FurnitureItems", schema: "AllItems");
                entity.Property(e => e.FurnitureWidth).HasColumnName("item_width");
                entity.Property(e => e.FurnitureHeight).HasColumnName("item_height");
                entity.Property(e => e.FurnitureDepth).HasColumnName("item_depth");
            });

            modelBuilder.Entity<Store>(entity =>
            {
                entity.ToTable("Stores");

                entity.Property(e => e.StoreID).HasColumnName("store_id");
                entity.HasKey(e => e.StoreID);

                entity.Property(e => e.StoreName).HasColumnName("store_name");
            });

            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.ToTable("Warehouses");

                entity.Property(e => e.WarehouseId).HasColumnName("warehouse_id");
                entity.HasKey(e => e.WarehouseId);

                entity.Property(e => e.WarehouseName).HasColumnName("warehouse_name");
            });
        }

    }
}
