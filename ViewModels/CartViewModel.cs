using Android.Renderscripts;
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

        [ObservableProperty]
        private int _totalCartPrice;



        public CartViewModel(SQLService SqlService, Repository repository)
        {
            
            _sqlService = SqlService;
            _repository = repository;


            SeeItemsAsync();


            //ButtonRefreshCommand = new Command(async () => await SeeItemsAsync());
            //EditQuantityCommand = new Command<CartItem>(async (item) => await UpdateItemQuantityAsync(item, item.Quantity));
            //ButtonSaveCommand = new Command<CartItem>(async (newItem) => await SaveItemAsync(newItem));
            //ButtonDeleteCommand = new Command<CartItem>(async (item) => await RemoveItemAsync(item));


            //ShoppingCart.CollectionChanged += OnShoppingCartChanged;
        }

        [RelayCommand]
        public async Task SeeItemsAsync()
        {
            ShoppingCart.Clear();
            var items = await _sqlService.BrowseItemsAsync();
            foreach (var item in items)
            {
                ShoppingCart.Add(item);
            }
        }


        [RelayCommand]
        public async Task SaveItemAsync(CartItem newItem)
        {
            ShoppingCart.Add(newItem);
            int result = await _sqlService.AddItemAsync(newItem);
            if (result != 1)
            {
                ShoppingCart.Remove(newItem);
                //add some error handling here, maybe a message box to the user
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
                ShoppingCart.Remove(item);
            }
        }

        //ERROR MESSAGE MVVMTK0007 Cannot apply [RelayCommand] to methods with a signature that doesn't match any of the existing relay command types
        [RelayCommand]
        public async Task UpdateItemQuantityAsync(CartItem item, int newQuantity)
        {
            int itemId = item.Id;
            newQuantity = item.Quantity; // Assuming you want to use the updated quantity from the item object
            await _sqlService.UpdateItemQuantityByIdAsync(itemId, newQuantity);
            //if (result == 0)
            //{
            //    // Handle the case where the update failed, e.g., show an error message to the user
            //}
            //if (result != 0)
            //{
            //    //OnPropertyChanged(nameof(ShoppingCart)); // Notify that the ShoppingCart collection has changed
            //}
            SeeItemsAsync(); // Refresh the inventory to reflect the updated quantity
        }





        //private void CalculateTotalPriceShoppingCart()
        //{
        //    // add the code here which calculates the shopping cart total price
        //    int totalPrice = 0;
        //    foreach (CartItem item in ShoppingCart)
        //    {
        //        totalPrice += item.Price;
        //    }
        //    TotalCartPrice = totalPrice;
        //}


        //private void OnShoppingCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
        //{
        //    // This method runs whenever items are added, removed, moved, or cleared
        //    CalculateTotalPriceShoppingCart();
        //    if (e.OldItems != null)
        //    {
        //        foreach (CartItem item in e.OldItems)
        //            item.PropertyChanged -= OnItemPropertyChanged;
        //    }

        //    if (e.NewItems != null)
        //    {
        //        foreach (CartItem item in e.NewItems)
        //            item.PropertyChanged += OnItemPropertyChanged;
        //    }

        //    OnPropertyChanged(nameof(TotalCartPrice));
        //}

        //private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        //{
        //    if (e.PropertyName == nameof(CartItem.Quantity))
        //    {
        //        CalculateTotalPriceShoppingCart();
        //        OnPropertyChanged(nameof(TotalCartPrice));
        //    }
        //}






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
