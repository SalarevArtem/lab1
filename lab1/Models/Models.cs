using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace lab1.Models
{
    public class Product : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string SKU { get; set; } = "";

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
            }
        }

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

        public override string ToString() => Name;
    }

    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Type { get; set; } = "";
        public int Quantity { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }
        public virtual Product? Product { get; set; }
    }
}