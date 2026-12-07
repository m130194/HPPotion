

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HarryPotterPotions.Models;
using HarryPotterPotions.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HarryPotterPotions.ViewModels
{

    public partial class CartViewModel : ObservableObject
    {


        private readonly SQLService _sqlService;
        private readonly Repository _repository;
        public ObservableCollection<CartItem> ShoppingCart => _repository.ShoppingCart;

        //public Command ButtonRefreshCommand { get; private set; }
        //public Command ButtonSaveCommand { get; private set; }
        //public Command ButtonDeleteCommand { get; private set; }
        //public Command SearchCommand { get; private set; }
        //public Command EditQuantityCommand { get; private set; }

        //[ObservableProperty]
        //private int _totalCartPrice;


        public int TotalCartPrice => _repository.TotalCartPrice;

        public CartViewModel(SQLService SqlService, Repository repository)
        {

            _sqlService = SqlService;
            _repository = repository;


            SeeItemsAsync();


            //ButtonRefreshCommand = new Command(async () => await SeeItemsAsync());
            //EditQuantityCommand = new Command<CartItem>(async (item) => await IncreaseItemQuantityAsync(item, item.Quantity));
            //ButtonSaveCommand = new Command<CartItem>(async (newItem) => await SaveItemAsync(newItem));
            //ButtonDeleteCommand = new Command<CartItem>(async (item) => await RemoveItemAsync(item));


            //delegate the OnShoppingCartCollectionChanged method to the CollectionChanged event of the ShoppingCart collection
            // ShoppingCart which is an ObservableCollection has an event called CollectionChanged… that's the one that looks at add, remove, move etc and tells the UI "something has changed, you need to update…

            //But here it is doing += which means to add something…

            //The thing it is adding is OnItemsCollectionChanged which is… a method(you'll also hear it called a delegate I think.

            //Basically it's adding that method to it's list of methods to run when that CollectionChanged event happens
            ShoppingCart.CollectionChanged += OnShoppingCartCollectionChanged;
        }

        [RelayCommand]
        public async Task SeeItemsAsync()
        {
            ShoppingCart.Clear();
            var items = await _sqlService.BrowseItemsAsync();
            foreach (var item in items)
            {
                if (item.PurchasedOrderStatus == false) // Only add items not paid for
                {
                    ShoppingCart.Add(item);
                }
            }
        }



        [RelayCommand]
        public async Task RemoveItemAsync(CartItem item)
        {
            if (item == null)
                return;

            int result = await _sqlService.DeleteItemAsync(item);
            if (result == 1)
            {
                _repository.RemoveItemFromShoppingCart(item);
            }
        }


        [RelayCommand]
        public async Task IncreaseItemQuantityAsync(CartItem item)
        {
            int itemId = item.Id;
            int newQuantity = (item.Quantity + 1); // Assuming you want to increase the quantity by 1
            int result = await _sqlService.UpdateItemQuantityByIdAsync(itemId, newQuantity);
            if (result ==1)
            {
                _repository.UpdateItemQuantityInShoppingCart(item, newQuantity);
            }
            //if (result == 0)
            //{
            //    // Handle the error, e.g., show a message to the user
            //}
            SeeItemsAsync(); // Refresh the inventory to reflect the updated quantity
        }

        [RelayCommand]
        public async Task DecreaseItemQuantityAsync(CartItem item)
        {
            int itemId = item.Id;
            int newQuantity = (item.Quantity - 1); // Assuming you want to increase the quantity by 1
            int result = await _sqlService.UpdateItemQuantityByIdAsync(itemId, newQuantity);
            if (result == 1)
            {
                _repository.UpdateItemQuantityInShoppingCart(item, newQuantity);
            }
            if (result == 0)
            {
                // Handle the error, e.g., show a message to the user
            }
            SeeItemsAsync(); // Refresh the inventory to reflect the updated quantity
        }


        [RelayCommand]
        public async Task PurchaseAllItemsInShoppingCart()
        {             
            foreach (CartItem item in ShoppingCart)
            {
                int updateResult = await _sqlService.UpdateCartItemsPurchasedOrderStatus(item);
                if (updateResult == 1)
                {
                    _repository.UpdateCartItemPurchaseStatusToTrue(item);
                }
                
            }
            _repository.ClearShoppingCart();

        }


        //private void CalculateTotalPriceShoppingCart()
        //{
        //    // the code here which calculates the shopping cart total price
        //    int totalPrice = 0;
        //    foreach (CartItem item in ShoppingCart)
        //    {
        //        totalPrice += item.Price;
        //    }
        //    TotalCartPrice = totalPrice;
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
