using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace HarryPotterPotions.Models
{
    public partial class CartItem: ObservableObject
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string IngredientName { get; set; }

        public int IngredientPrice { get; set; }

        [property: Ignore]
        public int Price
        {
            get => IngredientPrice * _quantity;
        }

        public bool PurchasedOrderStatus { get; set; } = false;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Price))]
        private int _quantity;
        







        // Created parameterless constructor due to SQLite's requirement for a default constructor when using the ORM. This allows SQLite to create instances of the Item class when retrieving data from the database.
        public CartItem()
        {

        }

        public CartItem(string ingredientName, int quantity, int ingredientPrice)
        {
            IngredientName = ingredientName;
            _quantity = quantity;
            IngredientPrice = ingredientPrice;
        }





        //public event PropertyChangedEventHandler? PropertyChanged;

        //protected void OnPropertyChanged(
        //    [CallerMemberName] string? propertyName = null)
        //{
        //    PropertyChanged?.Invoke(
        //        this,
        //        new PropertyChangedEventArgs(propertyName));
        //}
    }
}
