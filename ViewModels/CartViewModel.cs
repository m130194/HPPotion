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
    
    public class CartViewModel : INotifyPropertyChanged
    {
        

        private readonly SQLService _sqlService;
        private readonly Repository _repository;
        public ObservableCollection<CartItem> ShoppingCart => _repository.ShoppingCart;

        public Command ButtonRefreshCommand { get; private set; }
        public Command ButtonSaveCommand { get; private set; }
        public Command ButtonDeleteCommand { get; private set; }
        public Command SearchCommand { get; private set; }
        public Command EditQuantityCommand { get; private set; }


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



        //private string _searchText;
        //public string SearchText
        //{
        //    get => _searchText;
        //    set
        //    {
        //        _searchText = value;
        //        OnPropertyChanged(nameof(SearchText));
        //        SearchItemByNameAsync();
        //        // Trigger the search command whenever the search text changes
        //        //_sqlService.FindItemByNameWildcardAsync(_searchText);
        //    }
        //}



        public CartViewModel(SQLService SqlService, Repository repository)
        {
            
            _sqlService = SqlService;
            _repository = repository;

            // this line needs to be looked at
            SeeItemsAsync();

            ////initialize the command property in the constructor
            ButtonRefreshCommand = new Command(async () => await SeeItemsAsync());
            ////ButtonRefreshCommand.CanExecute
            //SearchCommand = new Command(async () => await SearchItemByNameAsync());
            EditQuantityCommand = new Command<CartItem>(async (item) => await UpdateItemQuantityAsync(item, item.Quantity));
            ButtonSaveCommand = new Command<CartItem>(async (newItem) => await SaveItemAsync(newItem));

            ButtonDeleteCommand = new Command<CartItem>(async (item) => await RemoveItemAsync(item));


            ShoppingCart.CollectionChanged += OnShoppingCartChanged;
        }

        public async Task SeeItemsAsync()
        {
            //SearchText = string.Empty; // Clear the search text when refreshing the inventory
            ShoppingCart.Clear();
            var items = await _sqlService.BrowseItemsAsync();
            foreach (var item in items)
            {
                ShoppingCart.Add(item);
            }
        }

        //public async Task SearchItemByNameAsync()
        //{
        //    ShoppingCart.Clear();
        //    var items = await _sqlService.FindItemByNameWildcardAsync(SearchText);
        //    if (items != null)
        //    {
        //        foreach (var item in items)
        //        {
        //            ShoppingCart.Add(item);
        //        }
        //    }
        //}



        //TODO: Add a method to save a new ingredient to the database and update the Inventory collection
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

        public async Task UpdateItemQuantityAsync(CartItem item, int newQuantity)
        {
            int itemId = item.Id;
            newQuantity = item.Quantity; // Assuming you want to use the updated quantity from the item object
            int result = await _sqlService.UpdateItemQuantityByIdAsync(itemId, newQuantity);
            if (result == 0)
                return;
            if (result != 0)
            {

                //item.Quantity = newQuantity;

                OnPropertyChanged(nameof(ShoppingCart)); // Notify that the Inventory collection has changed
            }
            SeeItemsAsync(); // Refresh the inventory to reflect the updated quantity
        }





        private void CalculateTotalPriceShoppingCart()
        {
            // add the code here which calculates the shopping cart total price
            int totalPrice = 0;
            foreach (CartItem item in ShoppingCart)
            {
                totalPrice += item.Price;
            }
            TotalCartPrice = totalPrice;
        }


        private void OnShoppingCartChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // This method runs whenever items are added, removed, moved, or cleared
            CalculateTotalPriceShoppingCart();
            if (e.OldItems != null)
            {
                foreach (CartItem item in e.OldItems)
                    item.PropertyChanged -= OnItemPropertyChanged;
            }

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
                CalculateTotalPriceShoppingCart();
                OnPropertyChanged(nameof(TotalCartPrice));
            }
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
