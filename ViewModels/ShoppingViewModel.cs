using HarryPotterPotions.Models;
using HarryPotterPotions.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;



namespace HarryPotterPotions.ViewModels
{


    public class ShoppingViewModel : INotifyPropertyChanged
    {

        private readonly SQLService _sqlService;
        private readonly Repository _repository;

        public List<Ingredient> Ingredients =>
            _repository.Ingredients;

        public ObservableCollection<Item> ShoppingCart => _repository.ShoppingCart;

        public ObservableCollection<Item> Inventory => _repository.Inventory;

        //public int TotalCartPrice => _repository.TotalCartPrice;

        //public int TotalCartPrice
        //{
        //    get
        //    {
        //        int totalPrice = 0;
        //        foreach (Item item in ShoppingCart)
        //        {
        //            totalPrice += item.ItemPrice;
        //        }
        //        return totalPrice;
        //    }
        //}

        private int _totalCartPrice;

        public int TotalCartPrice
        {
            get => _totalCartPrice;
            set
            {
                if (_totalCartPrice != value)
                {
                    _totalCartPrice = value;
                    OnPropertyChanged();
                }
            }
        }



        public Command HandleIngredientClickedAddCommand { get; private set; }
        public Command ButtonDeleteItemFromShoppingCartCommand { get; private set; }

        //public Command ButtonAddItemsToInventoryCommand { get; private set; }





        //private void OnShoppingCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
        //{
        //    // This method runs whenever items are added, removed, moved, or cleared
        //    CalculateTotalPriceShoppingCart();
        //}




        private void CalculateTotalPriceShoppingCart()
        {
            // add the code here which calculates the shopping cart total price
            int totalPrice = 0;
            foreach (Item item in ShoppingCart)
            {
                totalPrice += item.ItemPrice;
            }
            TotalCartPrice = totalPrice;
        }


        private void OnShoppingCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // This method runs whenever items are added, removed, moved, or cleared
            CalculateTotalPriceShoppingCart();
            if (e.OldItems != null)
            {
                foreach (Item item in e.OldItems)
                    item.PropertyChanged -= OnItemPropertyChanged;
            }

            if (e.NewItems != null)
            {
                foreach (Item item in e.NewItems)
                    item.PropertyChanged += OnItemPropertyChanged;
            }

            OnPropertyChanged(nameof(TotalCartPrice));
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Item.Quantity))
            {
                CalculateTotalPriceShoppingCart();
                OnPropertyChanged(nameof(TotalCartPrice));
            }
        }










        public ShoppingViewModel(SQLService sqlService, Repository repository)
        {
            _repository = repository;
            _sqlService = sqlService;
            HandleIngredientClickedAddCommand = new Command<Ingredient>(AddItemToShoppingCart);
            ButtonDeleteItemFromShoppingCartCommand = new Command<Item>(RemoveItemFromShoppingCart);

            //ButtonAddItemsToInventoryCommand = new Command<ObservableCollection<Item>>(AddItemsToInventory);

            //ShoppingCart.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalCartPrice));

            ShoppingCart.CollectionChanged += OnShoppingCartChanged;
        }

        

        public void AddItemToShoppingCart(Ingredient ingredient)
        {
           _repository.AddItemToShoppingCart(ingredient);
        }


        public void RemoveItemFromShoppingCart(Item item)
        {
            _repository.RemoveItemFromShoppingCart(item);
        }







        //public void AddItemsToInventory(ObservableCollection<Item> items)
        //{
        //    foreach (var item in items)
        //    {
        //        var existingItem = Inventory.FirstOrDefault(i => i.Ingredient == item.Ingredient);
        //        if (existingItem != null)
        //        {
        //            existingItem.Quantity += item.Quantity;
        //        }
        //        else
        //        {
        //            Inventory.Add(item);
        //        }
        //    }
        //}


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
