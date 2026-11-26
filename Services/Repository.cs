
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
    public class Repository : INotifyPropertyChanged
    {
        private readonly SQLService _sqlService;


        /// <summary>
        /// Gets the collection of saved potions that the user wants to make. This collection is used to generate the shopping list of ingredients needed for those potions.
        /// </summary>
        public ObservableCollection<Potion> SavedPotionsToMake { get; } = new();

        /// <summary>
        /// Collection of items saved to the user's inventory. This collection is used to determine which ingredients the user already has and which ingredients they need to purchase for their potions.
        /// </summary>
        public ObservableCollection<CartItem> Inventory { get; } = new();

        /// <summary>
        /// "A list of all of the ingredients that my app knows about in a general form"
        /// </summary>
        public List<Ingredient> Ingredients { get; } = new();

        /// <summary>
        /// A collection representing the user's shopping cart
        /// </summary>
        public ObservableCollection<CartItem> ShoppingCart { get; } = new();

        public int TotalCartPrice //this is the code in question
        {
            get
            {
                int totalPrice = 0;
                foreach (CartItem item in ShoppingCart)
                {
                    totalPrice += item.Price;
                }
                return totalPrice;
            }
        }

        public Repository(SQLService SqlService)
        {

            _sqlService = SqlService;


            // Initialize the Ingredients collection with some sample ingredients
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


            ShoppingCart.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalCartPrice)); //this is the code in question


        }



        //Methods for ShoppingCart

        public void AddItemToShoppingCart(Ingredient ingredient)
        {

            //Commented this out for now because want to test saving a new cartItem using the SaveCartItemAsync method
            //CartItem cartItem = ShoppingCart.FirstOrDefault(cartItem => cartItem.IngredientName == ingredient.Name);

            //if (cartItem is not null)
            //{
            //    cartItem.Quantity++;
            //}
            //else
            {
                CartItem newCartItem = new CartItem(ingredient, 1);
                ShoppingCart.Add(newCartItem);
                SaveCartItemAsync(newCartItem);
            }
        }

        public async Task SaveCartItemAsync(CartItem newCartItem)
        {
            int result = await _sqlService.AddItemAsync(newCartItem);
            if (result != 1)
            {
                ShoppingCart.Remove(newCartItem);
                //add some error handling here, maybe a message box to the user
            }
        }

        public void RemoveItemFromShoppingCart(CartItem item)
        {
            ShoppingCart.Remove(item);
        }



        //Methods for SavedPotionsToMake
        public void AddPotionToSavedPotionsToMake(Potion newPotion)
        {
            SavedPotionsToMake.Add(newPotion);
        }



        //Methods for Inventory
        public void AddItemToInventory(CartItem newItem)
        {
            Inventory.Add(newItem);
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
