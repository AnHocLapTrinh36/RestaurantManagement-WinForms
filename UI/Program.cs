using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;
using ui3;
using ui3.AdminForm;

namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            //doc cau hinh tu appsettings.json

            var configuration = new ConfigurationBuilder()
                 .SetBasePath(System.Windows.Forms.Application.StartupPath)
                 .AddJsonFile("appsettings.json", optional: false)
                 .Build();
            //Tao DI container
            var services = new ServiceCollection();
            //dang ky DbContext
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            //dang ky Repository
            services.AddScoped<IAttendanceRepository,AttendanceRepository>();
            services.AddScoped<IAuthRepository,AuthRepository>();
            services.AddScoped<IDashboardRepository,DashboardRepository>();
            services.AddScoped<IDiningTableRepository, DiningTableRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IFoodIngredientRepository,FoodIngredientRepository>();
            services.AddScoped<IFoodRepository, FoodRepository>();
            services.AddScoped<IIngredientRepository, IngredientRepository>();
            services.AddScoped<IInvoiceRepository,InvoiceRepository>();
            services.AddScoped<IInvoiceDetailRepository, InvoiceDetailRepository>();
      
            //dang ky Service
            // scoped  tạo một đối tượng dùng chung trong suốt phạm vi 
            services.AddScoped<AttendanceService>();
            services.AddScoped<AuthService>();
            services.AddScoped<DashboardService>();
            services.AddScoped<DiningTableService>();
            services.AddScoped<EmployeeService>();
            services.AddScoped<FoodIngredientService>();
            services.AddScoped<FoodService>();
            services.AddScoped<IngredientExportService>();
            services.AddScoped<IngredientService>();
            services.AddScoped<InvoiceDetailService>();
            services.AddScoped<InvoiceService>();
            services.AddScoped<InvoiceExportService>();
            ////dang ky Form
           //transient  mỗi lần hỏi là tạo hoàn toàn đối tươngj mới
            services.AddTransient<AddTable>();
            services.AddTransient<AdminChangePass>();
            services.AddTransient<AdminCustomerForm>();
            services.AddTransient<AdminDashboard>();
            services.AddTransient<AdminHistoryTableForm>();
            services.AddTransient<AdminKitchenForm>();
            services.AddTransient<AdminMainFom>();
            services.AddTransient<AdminMenuForm>();
            services.AddTransient<Form1>();
            services.AddTransient<AdminStorageForm>();
            services.AddTransient<AdminTableForm>();
            services.AddTransient<FormAddRecipeIngredient>();
            services.AddTransient<TimeKeepingForm>();
            services.AddTransient<KitchenForm>();
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<MenuForm>();
            services.AddTransient<TableForm>();
            //Build ServiceProvider
            var serviceProvider = services.BuildServiceProvider();

            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(serviceProvider.GetRequiredService<LoginForm>());
        }
    }
}