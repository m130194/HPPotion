
using HarryPotterPotions.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.AccessControl;
using System.Text;

namespace HarryPotterPotions.Services
{

    public class SQLService
    {

        private SQLService _databaseService;
        private SQLiteAsyncConnection _connection;


        public async Task InitAsync()
        {
            if (_databaseService == null)
            {
                var databasePath =
                    Path.Combine(Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData), "items.db"
                    );

//#if DEBUG
//                // Delete the existing database on every debug launch
//                if (File.Exists(databasePath))
//                {
//                    File.Delete(databasePath);
//                }
//#endif

                //pass in database path
                _connection = new SQLiteAsyncConnection(databasePath);

                //asynchronous set up database with generic type function inside constructor
                _connection.CreateTableAsync<CartItem>().Wait();
                _connection.CreateTableAsync<Potion>().Wait();
            }
        }

        //Set up functionality - CRUD/BREAD operations
        public async Task<List<CartItem>> BrowseItemsAsync()
        {
            await InitAsync();
            //query table
            return await _connection.Table<CartItem>().ToListAsync();
        }

        public async Task<List<Potion>> BrowsePotionsAsync()
        {
            await InitAsync();
            return await _connection.Table<Potion>().ToListAsync();
        }

        public async Task<int> AddItemAsync(CartItem item)
        {
            await InitAsync();
            return await _connection.InsertAsync(item);
        }

        public async Task<int> AddPotionAsync(Potion potion)
        {
            await InitAsync();
            return await _connection.InsertAsync(potion);
        }

        public async Task<int> EditItemAsync(CartItem item)
        {
            await InitAsync();
            return await _connection.UpdateAsync(item);
        }

        public async Task<int> UpdateCartItemsPurchasedOrderStatus(CartItem item)
        {
            await InitAsync();
            item.PurchasedOrderStatus = true;
            return await _connection.UpdateAsync(item);
        }

        public async Task<int> DeleteItemAsync(CartItem item)
        {
            await InitAsync();
            return await _connection.DeleteAsync(item);
        }

        public async Task<int> DeletePotionAsync(Potion potion)
        {
            await InitAsync();
            return await _connection.DeleteAsync(potion);
        }

        public async Task<CartItem> ReadItemAsync(int id)
        {
            await InitAsync();
            return await _connection.FindAsync<CartItem>(id);
        }

        public async Task<CartItem> ReadItemByNameAsync(string name)
        {
            await InitAsync();
            return await _connection.Table<CartItem>().Where(i => i.IngredientName == name).FirstOrDefaultAsync();
        }

        public async Task<CartItem> FindItemByNameAsync(string name)
        {
            await InitAsync();
            return await _connection.FindAsync<CartItem>(i => i.IngredientName == name);
        }

        public async Task<List<CartItem>> FindItemByNameWildcardAsync(string name)
        {
            await InitAsync();
            var items = await _connection.QueryAsync<CartItem>(
    "SELECT * FROM CartItem WHERE Name LIKE ?",
    $"%{name}%"
);
            return items; // Return all matching items
        }

        public async Task<int> UpdateItemQuantityByNameAsync(string name, int newQuantity)
        {
            await InitAsync();

            var item = await _connection.Table<CartItem>().Where(i => i.IngredientName == name).FirstOrDefaultAsync();
            if (item != null)
            {
                int rowsAffected = await _connection.ExecuteAsync(
                    "UPDATE CartItem SET Quantity = ? WHERE Name = ?",
                    newQuantity,
                    name
                );
                return rowsAffected;
            }
            return 0; // Return 0 if the item was not found
        }

        public async Task<int> UpdateItemQuantityByIdAsync(int id, int newQuantity)
        {
            await InitAsync();
            var result = await _connection.FindAsync<CartItem>(id);
            if (result != null)
            {
                await _connection.ExecuteAsync(
                    "UPDATE CartItem SET Quantity = ? WHERE Id = ?",
                    newQuantity,
                    id
                );
            }
            return 0; // Return 0 if the item was not found
        }



        //new methods


        public async Task InsertCartItemAsync(string ingredientName, int ingredientPrice)
        {
            await InitAsync();
            CartItem cartItem = await GetCartItemAsync(ingredientName);
            if (cartItem is null)
            {
                // create new cart item then add it
                await _connection.InsertAsync(new CartItem(ingredientName, 1, ingredientPrice));
            }
            else
            {
                // if row already exists
                cartItem.Quantity++;
                await _connection.UpdateAsync(cartItem);
            }
        }


        public async Task<CartItem> GetCartItemAsync(string ingredientName)
        {
            return await _connection.Table<CartItem>().Where(item => item.IngredientName == ingredientName).FirstOrDefaultAsync();

        }

    }
}
