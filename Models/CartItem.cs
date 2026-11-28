using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace HarryPotterPotions.Models
{
    public class CartItem: INotifyPropertyChanged
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        //[Unique]
        //public Ingredient Ingredient { get; set; }

        public string IngredientName { get; set; }

        public int Price { get; set; }
        //{
        //    get => Ingredient.IngredientPrice * Quantity;

        //}

        public bool PurchasedOrderStatus { get; set; } = false;

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Price));

                }
            }
        }







        // Created parameterless constructor due to SQLite's requirement for a default constructor when using the ORM. This allows SQLite to create instances of the Item class when retrieving data from the database.
        public CartItem()
        {

        }

        public CartItem(string ingredientName, int quantity)
        {
            //Ingredient = ingredient;
            IngredientName = ingredientName;
            Quantity = quantity;
            //Price = ingredient.IngredientPrice * quantity;
        }





        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
