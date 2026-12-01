
using SQLite;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Collections.ObjectModel;


namespace HarryPotterPotions.Models
{
    public class Potion
    {
        [PrimaryKey, AutoIncrement]
        public string Id { get; set; } = String.Empty;
        public string Name { get; set; } = String.Empty;
        public string Ingredients { get; set; } = String.Empty;

        [Ignore]
        public List<Ingredient> IngredientsList { get; set; } = new List<Ingredient>();

        /// <summary>
        /// empty constructor for SQLite
        /// </summary>
        public Potion()
        {
        }   

        public Potion(string id, string name, string ingredients)
        {
            Id = id;
            Name = name;
            Ingredients = ingredients;
        }
    }

}
