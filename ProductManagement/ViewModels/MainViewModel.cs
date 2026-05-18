using ProductManagement.ViewModels;
using ProductManagement.Commands;
using Framework.Services;

namespace ProductManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        private readonly IProductService _service;

        public MainViewModel(IProductService service)
        {
            _service = service;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddCommand = new RelayCommand(_ => OpenAdd());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new HomeViewModel(_service, this);
        }

        private void OpenAdd()
        {
            CurrentView = new AddProductViewModel(_service, this);
        }
    }
}
