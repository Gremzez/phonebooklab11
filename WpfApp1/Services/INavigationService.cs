using System.ComponentModel;

namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс сервиса навигации.
    /// Отвечает за переключение между экранами (ViewModels) в главном окне.
    /// Реализует ViewModel-First подход: навигация осуществляется по типу ViewModel.
    /// </summary>
    public interface INavigationService : INotifyPropertyChanged
    {
        /// <summary>
        /// Текущая ViewModel, которая отображается в ContentControl.
        /// </summary>
        object? CurrentViewModel { get; }

        /// <summary>
        /// Переход к указанной ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel для отображения</typeparam>
        /// <param name="parameter">Параметр, передаваемый в ViewModel (если поддерживает INavigationAware)</param>
        void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class;
    }

    /// <summary>
    /// Интерфейс для ViewModel, которые хотят получать уведомления о навигации.
    /// Позволяет передавать параметры при переходе на экран.
    /// </summary>
    public interface INavigationAware
    {
        /// <summary>
        /// Вызывается при переходе на данную ViewModel.
        /// </summary>
        /// <param name="parameter">Параметр, переданный в NavigateTo</param>
        void OnNavigatedTo(object? parameter);
    }
}