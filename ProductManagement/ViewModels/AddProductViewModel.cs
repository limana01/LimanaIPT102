using ProductManagement.Commands;
using Domain.Models;
using Framework.Services;

namespace ProductManagement.ViewModels
{
    public class AddProductViewModel : BaseViewModel
    {
        private readonly IProductService _service;
        private readonly MainViewModel _main;

        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddProductViewModel(IProductService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var product = new Product
            {
                Name        = Name,
                Category    = Category,
                Description = Description,
                Price       = Price
            };

            _service.Create(product);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}
