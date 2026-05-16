using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using lab1.Data;
using lab1.Models;
using Microsoft.EntityFrameworkCore;

namespace lab1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        private readonly AppDbContext _db = new();

        private ObservableCollection<Category> _categories = new();
        private ObservableCollection<Product> _products = new();
        private ObservableCollection<StockMovement> _movements = new();

        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set { _categories = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        public ObservableCollection<StockMovement> Movements
        {
            get => _movements;
            set { _movements = value; OnPropertyChanged(); }
        }

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                LoadProducts();
            }
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                LoadMovements();
            }
        }

        public string NewCategoryName { get; set; } = "";
        public string NewProductName { get; set; } = "";
        public string NewProductSKU { get; set; } = "";
        public Category? SelectedCategoryForProduct { get; set; }
        public string MoveQty { get; set; } = "1";
        public string MoveComment { get; set; } = "";

        public ICommand AddCategoryCmd { get; }
        public ICommand DeleteCategoryCmd { get; }
        public ICommand AddProductCmd { get; }
        public ICommand DeleteProductCmd { get; }
        public ICommand AddIncomeCmd { get; }
        public ICommand AddExpenseCmd { get; }

        public MainViewModel()
        {
            _db.Database.EnsureCreated();

            AddCategoryCmd = new RelayCommand(() => AddCategory());
            DeleteCategoryCmd = new RelayCommand(() => DeleteCategory(), () => SelectedCategory != null);
            AddProductCmd = new RelayCommand(() => AddProduct());
            DeleteProductCmd = new RelayCommand(() => DeleteProduct(), () => SelectedProduct != null);
            AddIncomeCmd = new RelayCommand(() => AddMovement("Приход"), () => SelectedProduct != null && int.TryParse(MoveQty, out int q) && q > 0);
            AddExpenseCmd = new RelayCommand(() => AddMovement("Расход"), () => SelectedProduct != null && int.TryParse(MoveQty, out int q) && q > 0);

            LoadData();
        }

        private void LoadData()
        {
            Categories = new ObservableCollection<Category>(_db.Categories.ToList());
            LoadProducts();
            if (Categories.Any() && SelectedCategoryForProduct == null)
                SelectedCategoryForProduct = Categories.First();
        }

        private void LoadProducts()
        {
            var query = _db.Products.Include(p => p.Category).AsQueryable();
            if (SelectedCategory != null)
                query = query.Where(p => p.CategoryId == SelectedCategory.Id);
            Products = new ObservableCollection<Product>(query.ToList());
        }

        private void LoadMovements()
        {
            if (SelectedProduct == null)
                Movements.Clear();
            else
                Movements = new ObservableCollection<StockMovement>(
                    _db.StockMovements.Where(m => m.ProductId == SelectedProduct.Id)
                        .OrderByDescending(m => m.Date)
                        .ToList());
        }

        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName)) return;
            var cat = new Category { Name = NewCategoryName };
            _db.Categories.Add(cat);
            _db.SaveChanges();
            Categories.Add(cat);
            NewCategoryName = "";
            if (SelectedCategoryForProduct == null) SelectedCategoryForProduct = cat;
        }

        private void DeleteCategory()
        {
            if (SelectedCategory == null) return;
            if (_db.Products.Any(p => p.CategoryId == SelectedCategory.Id)) return;
            _db.Categories.Remove(SelectedCategory);
            _db.SaveChanges();
            Categories.Remove(SelectedCategory);
        }

        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(NewProductName) || SelectedCategoryForProduct == null) return;
            var prod = new Product
            {
                Name = NewProductName,
                SKU = NewProductSKU,
                CategoryId = SelectedCategoryForProduct.Id,
                Quantity = 0
            };
            _db.Products.Add(prod);
            _db.SaveChanges();
            LoadData();
            NewProductName = "";
            NewProductSKU = "";
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;
            _db.Products.Remove(SelectedProduct);
            _db.SaveChanges();
            LoadData();
            Movements.Clear();
        }

        private void AddMovement(string moveType)
        {
            if (SelectedProduct == null || !int.TryParse(MoveQty, out int qty) || qty <= 0) return;

            var product = _db.Products.Find(SelectedProduct.Id);
            if (product == null) return;

            if (moveType == "Расход" && product.Quantity < qty)
            {
                System.Windows.MessageBox.Show("Недостаточно товара!");
                return;
            }

            if (moveType == "Приход")
                product.Quantity += qty;
            else
                product.Quantity -= qty;

            _db.SaveChanges();

            _db.StockMovements.Add(new StockMovement
            {
                ProductId = SelectedProduct.Id,
                Type = moveType,
                Quantity = qty,
                Comment = MoveComment,
                Date = DateTime.Now
            });
            _db.SaveChanges();

            SelectedProduct.Quantity = product.Quantity;

            MoveQty = "1";
            MoveComment = "";

            LoadMovements();
        }

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(NewProductName) && string.IsNullOrWhiteSpace(NewProductName))
                    return "Введите название";
                if (columnName == nameof(NewProductSKU) && string.IsNullOrWhiteSpace(NewProductSKU))
                    return "Введите SKU";
                if (columnName == nameof(NewCategoryName) && string.IsNullOrWhiteSpace(NewCategoryName))
                    return "Введите название категории";
                return string.Empty;
            }
        }

        public string Error => string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private class RelayCommand : ICommand
        {
            private readonly Action _execute;
            private readonly Func<bool>? _canExecute;

            public RelayCommand(Action execute, Func<bool>? canExecute = null)
            {
                _execute = execute;
                _canExecute = canExecute;
            }

            public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();
            public void Execute(object? parameter) => _execute();

            public event EventHandler? CanExecuteChanged
            {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }
        }
    }
}