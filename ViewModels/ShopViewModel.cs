using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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


    public partial class ShopViewModel : ObservableObject
    {

        private readonly SQLService _sqlService;
        private readonly Repository _repository;

        public List<Ingredient> Ingredients =>
            _repository.Ingredients;

        public ObservableCollection<CartItem> ShoppingCart => _repository.ShoppingCart;

        public int TotalCartPrice => _repository.TotalCartPrice;



        //private int _totalCartPrice;

        //public int TotalCartPrice
        //{
        //    get => _totalCartPrice;
        //    set
        //    {
        //        if (_totalCartPrice != value)
        //        {
        //            _totalCartPrice = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}



        //public Command HandleIngredientClickedAddCommand { get; private set; }
        //public Command ButtonDeleteItemFromShoppingCartCommand { get; private set; }

        //public Command ButtonAddCartItemsToInventoryCommand { get; private set; }



        public ShopViewModel(SQLService sqlService, Repository repository)
        {
            _repository = repository;
            _sqlService = sqlService;
            //HandleIngredientClickedAddCommand = new Command<Ingredient>(AddItemToShoppingCart);
            //ButtonDeleteItemFromShoppingCartCommand = new Command<CartItem>(RemoveItemFromShoppingCart);



            //ButtonAddCartItemsToInventoryCommand = new Command<ObservableCollection<CartItem>>(AddItemsToInventory);


            //delegate the OnShoppingCartCollectionChanged method to the CollectionChanged event of the ShoppingCart collection
            ShoppingCart.CollectionChanged += OnShoppingCartCollectionChanged;
        }


        [RelayCommand]
        public async Task AddItemToShoppingCart(Ingredient ingredient)
        {
            await _sqlService.InsertCartItemAsync(ingredient.Name, ingredient.IngredientPrice);
            _repository.AddItemToShoppingCart(ingredient);
        }

        [RelayCommand]
        public void RemoveItemFromShoppingCart(CartItem item)
        {
            _repository.RemoveItemFromShoppingCart(item);
        }



        [RelayCommand]
        public async Task SaveCartItemAsync(CartItem newCartItem)
        {
            
            int result = await _sqlService.AddItemAsync(newCartItem);
            if (result != 1)
            {
                ShoppingCart.Remove(newCartItem);
                //add some error handling here, maybe a message box to the user
            }
        }




        //public async Task IncreaseItemQuantityAsync(CartItem item, int newQuantity)
        //{
        //    int itemId = item.Id;
        //    newQuantity = item.Quantity; // Assuming you want to use the updated quantity from the item object
        //    int result = await _sqlService.UpdateItemQuantityByIdAsync(itemId, newQuantity);
        //    if (result == 0)
        //        return;
        //    if (result != 0)
        //    {
        //        item.Quantity = newQuantity;
        //        OnPropertyChanged(nameof(ShoppingCart)); // Notify that the ShoppingCart collection has changed
        //    }
        //}







        //public void AddItemsToInventory(ObservableCollection<CartItem> items)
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


        //delegate adding that method to it's list of methods to run when that CollectionChanged event happens
        //It looks at each item within the observable collection and it then modifies that items PropertyChanged event… adds a delgate/method ‘OnItemPropertyChanged’.
        //Notice how that same method name is mentioned two times
        //So the first one adds it… to a list of methods it needs to run, and the conditional below it removes it.
        private void OnShoppingCartCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // This method runs whenever items are added, removed, moved, or cleared
            //CalculateTotalPriceShoppingCart();

            // If there are old items (items that were removed), unsubscribe from their PropertyChanged event
            if (e.OldItems != null)
            {
                foreach (CartItem item in e.OldItems)
                    item.PropertyChanged -= OnItemPropertyChanged;
            }

            // If there are new items (items that were added), subscribe to their PropertyChanged event
            if (e.NewItems != null)
            {
                foreach (CartItem item in e.NewItems)
                    item.PropertyChanged += OnItemPropertyChanged;
            }

            OnPropertyChanged(nameof(TotalCartPrice));
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CartItem.Quantity))
            {
                //CalculateTotalPriceShoppingCart();
                OnPropertyChanged(nameof(TotalCartPrice));
            }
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
