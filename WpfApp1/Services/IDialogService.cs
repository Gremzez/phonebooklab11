namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс сервиса диалоговых окон.
    /// Абстрагирует ViewModel от конкретной реализации UI (WPF MessageBox).
    /// Позволяет легко тестировать ViewModel с помощью мок-объектов.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Показать информационное сообщение.
        /// </summary>
        void ShowInfo(string message, string title = "Информация");

        /// <summary>
        /// Показать предупреждение.
        /// </summary>
        void ShowWarning(string message, string title = "Предупреждение");

        /// <summary>
        /// Показать сообщение об ошибке.
        /// </summary>
        void ShowError(string message, string title = "Ошибка");

        /// <summary>
        /// Показать диалог подтверждения (Да/Нет).
        /// </summary>
        /// <returns>True - если пользователь нажал "Да", False - если "Нет"</returns>
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}