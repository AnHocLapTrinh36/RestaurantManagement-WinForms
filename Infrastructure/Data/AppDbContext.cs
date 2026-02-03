using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Data
{
    //AppDbContext là “cầu nối” giữa code C# và Database.
    //:DbContext Đây là DbContext của Entity Framework Core.
    public class AppDbContext : DbContext
    {
        // Nhận cấu hình từ DI:
        //Connection string
        //Provider(SQL Server, MySQL, …)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // DbSet<T> đại diện cho:
        //1 bảng trong Database
        //1 tập entity trong code
        //=>ánh xạ entity và table 
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<DiningTable> DiningTables { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Food> Foods { get; set; } = null!;
        public DbSet<FoodIngredient> FoodIngredients { get; set; } = null!;
        public DbSet<Ingredient> Ingredients { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<InvoiceDetail> InvoicesDetails { get; set; }=null!;
        //  Đây là nơi:
        //Cấu hình Entity ↔ Database
        //Không dùng Data Annotation ( tra chat de rõ , tương tự spring boot đã làm )
        //Áp dụng Fluent API
        //Mọi cấu hình ở đây sẽ:
        //Ảnh hưởng đến Migration
        //Quyết định cấu trúc bảng DB
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Gọi cấu hình mặc định của EF Core
            base.OnModelCreating(modelBuilder);
            
            //Cấu hình bảng tương ứng với entity 
            //Mọi cấu hình trong { }
            //áp dụng chỉ cho bảng đó
            modelBuilder.Entity<Employee>(entity =>
            {

                entity.ToTable("Employees");//ToTable ten bang 
                entity.HasKey(e=> e.Id);//Primary Key
            
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
                //hasColumnType chi dinh kieu du lieu chinh xac trong db
                entity.Property(e =>e.Phone).HasMaxLength(15);
                // required-Bắt buộc phải có giá trị(không được để trống).

                entity.Property(e=>e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.HourlyRate).HasColumnType("decimal(18,2)");
                entity.Property(e=>e.Password).IsRequired().HasMaxLength(100);
            });
         
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.ToTable("Attendances");
                entity.HasKey(a => a.Id);
                //workData (kieu data trong sql Server)
                entity.Property(a => a.WorkDate).IsRequired();
                entity.Property(a => a.HoursWorked).HasColumnType("float");
                entity.HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmployeeId);
                
            });
            modelBuilder.Entity<DiningTable>(entity =>
            {
                entity.ToTable("DiningTables");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.TableName).IsRequired().HasMaxLength(100);
                entity.Property(t => t.IsActive).HasDefaultValue(true);
            });
            modelBuilder.Entity<Food>(entity =>
            {
                entity.ToTable("Foods");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.FoodName).IsRequired().HasMaxLength(200);
                entity.Property(f => f.Price).HasColumnType("decimal(18,2)");
                entity.Property(f => f.IsAvailable).HasDefaultValue(true);
                entity.Property(f => f.ImagePath).HasMaxLength(500);
            });
            modelBuilder.Entity<Ingredient>(entity =>
            {
                entity.ToTable("Ingredients");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.IngredientName).IsRequired().HasMaxLength(200);
                entity.Property(i => i.Quantity).HasColumnType("decimal(18,2)");
                entity.Property(i => i.Unit).IsRequired().HasMaxLength(50);
                entity.Property(i => i.MinQuantity).HasColumnType("decimal(18,2)");
            });
            modelBuilder.Entity<FoodIngredient>(entity =>
            {
                entity.ToTable("FoodIngredients");
                entity.HasKey(fi => new { fi.FoodId, fi.IngredientId });
                entity.Property(fi => fi.QuantityUsed).HasColumnType("decimal(18,2)");
                entity.HasOne(fi => fi.Food)
                      .WithMany(f => f.FoodIngredients)
                      .HasForeignKey(fi => fi.FoodId);
                entity.HasOne(fi => fi.Ingredient)
                      .WithMany(i => i.FoodIngredients)
                      .HasForeignKey(fi => fi.IngredientId);
            });
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(i => i.Status).IsRequired();
                //-Ở đây, "GETDATE()" là hàm của SQL Server, trả về ngày giờ hiện tại của hệ thống database.
                entity.Property(i => i.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.HasOne(i => i.Table)
                      .WithMany(t => t.Invoices)
                      .HasForeignKey(i => i.TableId);
                entity.HasOne(i => i.Employee)
                      .WithMany(e => e.Invoices)
                      .HasForeignKey(i => i.EmployeeId);
            });
            modelBuilder.Entity<InvoiceDetail>(entity =>
            {
                entity.ToTable("InvoiceDetails");
                entity.HasKey(id => id.Id);
                entity.Property(id => id.Quantity).IsRequired();
                entity.Property(id => id.Price).HasColumnType("decimal(18,2)");
                entity.Property(id => id.Status).IsRequired();
                entity.HasOne(id => id.Invoice)
                .WithMany(i => i.InvoiceDetails)
                .HasForeignKey(id => id.InvoiceId);
                entity.HasOne(id => id.Food)
                      .WithMany(f => f.InvoiceDetails)
                      .HasForeignKey(id => id.FoodId);
            });
        }
    }
}
