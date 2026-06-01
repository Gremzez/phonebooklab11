using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.ViewModels;   // ← ДОБАВЛЕНО! Для доступа к ContactEditViewModel

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand OpenAboutCommand { get; }

        public ContactsListViewModel(IDialogService dialogService, INavigationService navigationService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact?>(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand<Contact?>(EditContact, CanDeleteContact);
            OpenAboutCommand = new RelayCommand(OpenAbout);
        }

        private void AddContact()
        {
            // Временная отладка - посмотрим, что приходит
            System.Diagnostics.Debug.WriteLine($"Попытка добавить: Имя={Name}, Телефон={Phone}");

            if (Contacts.Any(c => c.Phone == _phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером телефона уже существует!");
                return;
            }

            try
            {
                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);

                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo("Контакт успешно добавлен в телефонную книгу.");
            }
            catch (ArgumentException ex)
            {
                // Показываем точную ошибку валидации
                _dialogService.ShowWarning(ex.Message);
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private void DeleteContact(Contact? contact)
        {
            if (contact == null || !Contacts.Contains(contact))
                return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Вы действительно хотите удалить контакт \"{contact.Name}\"?",
                "Удаление контакта");

            if (!confirmed)
                return;

            Contacts.Remove(contact);
        }

        private bool CanDeleteContact(Contact? contact)
        {
            return contact != null;
        }

        private void EditContact(Contact? contact)
        {
            if (contact == null)
                return;

            _navigationService.NavigateTo<ContactEditViewModel>(contact);
        }

        private void OpenAbout()
        {
            _navigationService.NavigateTo<AboutViewModel>();
        }
    }
}