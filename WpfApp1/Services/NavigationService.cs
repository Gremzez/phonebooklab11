using Microsoft.Extensions.DependencyInjection;

namespace PhoneBook.Services
{
    /// <summary>
    /// Реализация сервиса навигации.
    /// </summary>
    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private object? _currentViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object? CurrentViewModel
        {
            get => _currentViewModel;
            private set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Переход к указанной ViewModel.
        /// </summary>
        public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
        {
            // 1. Получаем ViewModel из DI-контейнера
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

            // 2. Если ViewModel поддерживает интерфейс INavigationAware, передаём параметр
            if (viewModel is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo(parameter);
            }

            // 3. Обновляем CurrentViewModel. ContentControl автоматически подхватит изменение
            CurrentViewModel = viewModel;
        }
    }
}