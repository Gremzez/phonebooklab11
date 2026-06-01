using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            _name = name;
            _phone = phone;
            Validate();
        }

        public string Name
        {
            get => _name;
            set
            {
                if (Set(ref _name, value))
                    Validate();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (Set(ref _phone, value))
                    Validate();
            }
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_name))
                throw new ArgumentException("Имя контакта не может быть пустым.");

            if (!IsValidPhone(_phone))
                throw new ArgumentException("Номер телефона должен быть в формате +7XXXXXXXXXX или 10 цифр.");
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Удаляем все пробелы, дефисы, скобки
            string cleaned = Regex.Replace(phone, @"[\s\-\(\)]", "");

            // Вариант 1: +7XXXXXXXXXX (11 цифр после +7)
            if (Regex.IsMatch(cleaned, @"^\+7\d{10}$"))
                return true;

            // Вариант 2: 8XXXXXXXXXX (11 цифр, начинается с 8)
            if (Regex.IsMatch(cleaned, @"^8\d{10}$"))
                return true;

            // Вариант 3: XXXXXXXXXX (10 цифр)
            if (Regex.IsMatch(cleaned, @"^\d{10}$"))
                return true;

            // Вариант 4: 7XXXXXXXXXX (11 цифр, начинается с 7)
            if (Regex.IsMatch(cleaned, @"^7\d{10}$"))
                return true;

            return false;
        }
    }
}