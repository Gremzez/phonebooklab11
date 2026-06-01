using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;
using PhoneBook.Services;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // ================================================================
            // Регистрация сервисов с указанием времени жизни (Lifetime)
            // ================================================================

            // DialogService - Singleton (один экземпляр на всё приложение)
            // Причина: сервис не хранит состояние, потокобезопасен
            services.AddSingleton<IDialogService, DialogService>();

            // NavigationService - Singleton (один экземпляр на всё приложение)
            // Причина: сервис хранит CurrentViewModel и управляет навигацией глобально
            services.AddSingleton<INavigationService, NavigationService>();

            // ViewModels экранов - Transient (новый экземпляр при каждой навигации)
            // Причина: каждый раз при переходе на экран создаётся свежая ViewModel,
            // что гарантирует актуальность данных и изоляцию состояния.
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<AboutViewModel>();
            services.AddTransient<ContactEditViewModel>();

            // MainWindowViewModel - Singleton (один экземпляр на всё приложение)
            // Причина: ViewModel оболочки существует всё время работы приложения
            services.AddSingleton<MainWindowViewModel>();

            // Главное окно (Shell) - Singleton с фабрикой
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainWindowViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}