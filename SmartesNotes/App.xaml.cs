using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.DependencyInjection;
using Infrastructures.DataAccess;
using Infrastructures.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartesNotes.ViewModels;

namespace SmartesNotes
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            // 🔹 Charger appsettings.json
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string connectionString = config.GetConnectionString("SmartNotesDb"); // <-- ici

            // 🔹 Configurer les services et DbContext
            var services = new ServiceCollection();
            services.AddDbContext<SmartNotesDBContext>(options =>
                options.UseSqlServer(connectionString));  // <-- on passe la chaîne ici

            services.AddTransient<IService, Service>();
            //services.AddTransient<AnneeScolaireManageViewModel>(); // ton VM
            // ⚡ Configure Ioc.Default pour MVVM Toolkit
            //Ioc.Default.ConfigureServices(services.BuildServiceProvider());
            ServiceProvider = services.BuildServiceProvider();
            base.OnStartup(e);
        }
    }

}
