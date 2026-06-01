namespace PhoneBook.ViewModels
{
    // Содержит статическую информацию о приложении.
    public class AboutViewModel
    {
        // Название приложения.
        public string AppName => "Телефонная книга MVVM";

        // Версия приложения.
        public string Version => "Версия 2.0 (ViewModel-First Navigation)";

        // Описание приложения.
        public string Description => "Приложение для управления контактами с использованием паттернов MVVM, Dependency Injection и ViewModel-First навигации.";

    }
}