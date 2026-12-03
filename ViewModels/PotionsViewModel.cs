using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HarryPotterPotions.Models;
using HarryPotterPotions.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;



namespace HarryPotterPotions.ViewModels
{
    public partial class PotionsViewModel : ObservableObject

    {

        [ObservableProperty]
        private string _searchParam;


        private readonly APIService _apiService;

        private readonly SQLService _sqlService;
        private readonly Repository _repository;

        public ObservableCollection<Potion> SavedPotionsToMake =>
            _repository.SavedPotionsToMake;
        public ObservableCollection<Potion> PotionSearchResults { get; set; } = new();
        
        
        //public Command ButtonSearchCommand { get; private set; }
        //public Command TapAddPotionCommand { get; private set; }
        //public Command DeletePotionCommand { get; private set; }

        public Command<Potion> SetSelectedPotionCommand { get; private set; }

        public PotionsViewModel(APIService apiService, SQLService sqlService, Repository repository)
        {
            _apiService = apiService;
            _sqlService = sqlService;
            _repository = repository;

            //ButtonSearchCommand = new Command(async () => await SearchPotionsAsync());
            //TapAddPotionCommand = new Command<Potion>((selectedPotion) => AddPotion(selectedPotion));
            //DeletePotionCommand = new Command<Potion>((selectedPotion) => DeletePotion(selectedPotion));

            SeePotionsAsync();
        }

        [RelayCommand]
        public async Task SearchPotionsAsync()
        {
            PotionSearchResults.Clear();
            var potions = await _apiService.GetPotionsAsync(SearchParam);
            foreach (var potion in potions)
            {
                PotionSearchResults.Add(potion);
            }
        }


        [RelayCommand]
        public async Task AddPotion(Potion selectedPotion) 
        {
            if (selectedPotion != null)
            {
                
                //SavedPotionsToMake.Add(selectedPotion);
                int result = await _sqlService.AddPotionAsync(selectedPotion);
                if (result > 0)
                {
                    _repository.AddPotionToSavedPotionsToMake(selectedPotion);
                }
            }
        }

        [RelayCommand]
        public async Task DeletePotion(Potion selectedPotion)
        {
            if (selectedPotion != null)
            {
                int result = await _sqlService.DeletePotionAsync(selectedPotion);
                if (result > 0)
                {
                    _repository.RemovePotionFromSavedPotionsToMake(selectedPotion);
                }
            }
        }

        public async Task SeePotionsAsync()
        {
            SavedPotionsToMake.Clear();
            var potions = await _sqlService.BrowsePotionsAsync();
            foreach (var potion in potions)
            {
                potion.IngredientsList = potion.CreateIngredientList(potion.Ingredients);
                SavedPotionsToMake.Add(potion);
            }
        }

        //public event PropertyChangedEventHandler? PropertyChanged;
        //void OnPropertyChanged(string searchParam)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(searchParam));
        //}
    }
}
