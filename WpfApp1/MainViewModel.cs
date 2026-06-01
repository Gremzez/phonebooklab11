using System.Windows.Input;
using PhoneBook.ViewModels;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна-оболочки (Shell).
    /// Содержит команды навигации и ссылку на сервис навигации.
    /// </summary>
    public class MainWindowViewModel
    {
        private readonly INavigationService _navigationService;

        public INavigationService NavigationService => _navigationService;

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

            ShowContactsCommand = new RelayCommand(() => _navigationService.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(() => _navigationService.NavigateTo<AboutViewModel>());

            // При запуске показываем список контактов
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}