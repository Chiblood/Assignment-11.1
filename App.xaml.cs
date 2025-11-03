/* Assignment 11.1
 * Create a books inventory with all necessary fields like ISBN, Name ,author name, description of book. ISBN can be primary key.
 * Use code first approach.
 */
using System;
using System.Configuration;
using System.Data;
using System.Windows;
using Assignment_11._1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;
        public App()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<BookDbContext>(options =>
            {
                options.UseSqlite("Data Source=books.db");
            }
            );

            services.AddSingleton<MainWindow>();
            services.AddSingleton<Services.ICRUD, Services.CRUD>();
            _serviceProvider = services.BuildServiceProvider();
        }
        private void OnStartup(object sender, StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
            //base.OnStartup(e);
        }
    }

}
