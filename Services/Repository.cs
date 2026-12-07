
using CommunityToolkit.Mvvm.ComponentModel;
using HarryPotterPotions.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;


namespace HarryPotterPotions.Services
{
    public class Repository
    {



        /// <summary>
        /// Gets the collection of saved potions that the user wants to make. This collection is used to generate the list of ingredients needed for those potions.
        /// </summary>
        public ObservableCollection<Potion> SavedPotionsToMake { get; } = new();

        /// <summary>
        /// Collection of items saved to the user's inventory. This collection is used to determine which ingredients the user already has and which ingredients they need to purchase for their potions.
        /// </summary>
        public ObservableCollection<CartItem> Inventory { get; } = new();

        /// <summary>
        /// "A list of all of the ingredients and their allocated prices that my app knows about in a general form"
        /// </summary>
        public List<Ingredient> Ingredients { get; } = new();

        /// <summary>
        /// A collection representing the user's shopping cart
        /// </summary>
        public ObservableCollection<CartItem> ShoppingCart { get; } = new();

        /// <summary>
        /// Sum of all individual item prices in collection ShoppingCart
        /// </summary>
        public int TotalCartPrice => ShoppingCart.Sum(item => item.Price);

        public Repository(SQLService SqlService)
        {


            // Initialize the Ingredients collection with some sample ingredients and prices
            Ingredients = new List<Ingredient>()
            {
                new Ingredient("Mandrake", 10),
                new Ingredient("Bezoar", 20),
                new Ingredient("Powdered Unicorn Horn", 15),
                new Ingredient("Mistletoe berries", 5),
                new Ingredient("Fire seeds", 25),
                new Ingredient("Powdered Graphorn horn", 30),
                new Ingredient("Billywig stings", 12),
                new Ingredient("Chizpurfle carapaces", 8),
                new Ingredient("Liquorice roots", 3),
                new Ingredient("Castor oil", 7),
                new Ingredient("Extract of Gurdyroot", 18)
            };


            //ShoppingCart.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalCartPrice));


        }



        //Methods for ShoppingCart

        public void AddItemToShoppingCart(Ingredient ingredient)
        {

            CartItem cartItem = ShoppingCart.FirstOrDefault(cartItem => cartItem.IngredientName == ingredient.Name);

            if (cartItem is not null)
            {
                cartItem.Quantity++;
            }
            else
            {
                string ingredientName = ingredient.Name;
                int ingredientPrice = ingredient.IngredientPrice;
                CartItem newCartItem = new CartItem(ingredientName, 1, ingredientPrice);
                ShoppingCart.Add(newCartItem);
            }
        }

        public void RemoveItemFromShoppingCart(CartItem item)
        {
            ShoppingCart.Remove(item);
        }

        public void UpdateItemQuantityInShoppingCart(CartItem item, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                ShoppingCart.Remove(item);
            }
            else
            {
                item.Quantity = newQuantity;
            }
        }

        public void UpdateCartItemPurchaseStatusToTrue(CartItem item)
        {
            item.PurchasedOrderStatus = true;
        }

        public void ClearShoppingCart()
        {
            ShoppingCart.Clear();
        }


        //Methods for SavedPotionsToMake
        public void AddPotionToSavedPotionsToMake(Potion newPotion)
        {
            SavedPotionsToMake.Add(newPotion);
        }

        public void RemovePotionFromSavedPotionsToMake(Potion potionToRemove)
        {
            SavedPotionsToMake.Remove(potionToRemove);
        }



        //Methods for Inventory
        public void AddItemToInventory(CartItem newItem)
        {
            Inventory.Add(newItem);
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
