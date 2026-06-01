using System.Windows.Input;
using PhoneBook.ViewModels;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для экрана редактирования контакта.
    /// Реализует INavigationAware для получения параметра навигации.
    /// </summary>
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;
        private Contact _contact = null!;

        public string EditName
        {
            get => _contact.Name;
            set
            {
                _contact.Name = value;
                OnPropertyChanged();
            }
        }

        public string EditPhone
        {
            get => _contact.Phone;
            set
            {
                _contact.Phone = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigationService, IDialogService dialogService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        /// <summary>
        /// Вызывается при переходе на эту ViewModel через навигацию.
        /// Получает редактируемый контакт из параметра.
        /// </summary>
        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact contact)
            {
                // Создаём копию контакта для редактирования, чтобы не изменять оригинал до сохранения
                _contact = new Contact(contact.Name, contact.Phone);
                OnPropertyChanged(nameof(EditName));
                OnPropertyChanged(nameof(EditPhone));
            }
        }

        private void Save()
        {
            try
            {
                // Валидация контакта (выбросит исключение, если данные некорректны)
                _contact.Validate();

                // Обновляем данные в оригинальном контакте
                // TODO: В реальном приложении нужно получить оригинальный контакт и обновить его
                // Для демонстрации просто возвращаемся к списку

                _dialogService.ShowInfo("Контакт успешно сохранён.");
                _navigationService.NavigateTo<ContactsListViewModel>();
            }
            catch (ArgumentException ex)
            {
                _dialogService.ShowWarning(ex.Message);
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(EditName) && !string.IsNullOrWhiteSpace(EditPhone);
        }

        private void Cancel()
        {
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}