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
    public class PotionsViewModel : INotifyPropertyChanged

    {
        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged(string searchParam)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(searchParam));
        }

        private string _searchParam;

        public string SearchParam
        {
            get => _searchParam;
            set

                {
                    _searchParam = value;
                    OnPropertyChanged(nameof(SearchParam));
                }
            
        }

        //private Potion _selectedPotion;

        private readonly APIService _apiService;

        private readonly SQLService _sqlService;
        private readonly Repository _repository;

        public ObservableCollection<Potion> SavedPotionsToMake =>
            _repository.SavedPotionsToMake;
        public ObservableCollection<Potion> PotionSearchResults { get; set; } = new();
        public Command ButtonSearchCommand { get; private set; }
        public Command TapAddPotionCommand { get; private set; }
        public Command DeletePotionCommand { get; private set; }

        public Command<Potion> SetSelectedPotionCommand { get; private set; }

        public PotionsViewModel(APIService apiService, SQLService sqlService, Repository repository)
        {
            _apiService = apiService;
            _sqlService = sqlService;
            _repository = repository;
            ButtonSearchCommand = new Command(async () => await SearchPotionsAsync());
            TapAddPotionCommand = new Command<Potion>((selectedPotion) => AddPotion(selectedPotion));
            DeletePotionCommand = new Command<Potion>((selectedPotion) => DeletePotion(selectedPotion));
            //SetSelectedPotionCommand = new Command<Potion>((selectedPotion) => SetSelectedPotion(selectedPotion));
            SeePotionsAsync();
        }

        public async Task SearchPotionsAsync()
        {
            PotionSearchResults.Clear();
            var potions = await _apiService.GetPotionsAsync(SearchParam);
            foreach (var potion in potions)
            {
                PotionSearchResults.Add(potion);
            }
        }

        //public void SetSelectedPotion(Potion selectedPotion)
        //{
        //    _selectedPotion = selectedPotion;
        //}

        public void AddPotion(Potion selectedPotion) 
        {
            if (selectedPotion != null)
            {
                //_repository.AddPotionToSavedPotionsToMake(_selectedPotion);
                SavedPotionsToMake.Add(selectedPotion);
                _sqlService.AddPotionAsync(selectedPotion);
            }
        }

        public void DeletePotion(Potion selectedPotion)
        {
            if (selectedPotion != null)
            {
                SavedPotionsToMake.Remove(selectedPotion);
            }
        }

        public async Task SeePotionsAsync()
        {
            //SavedPotionsToMake.Clear();
            var potions = await _sqlService.BrowsePotionsAsync();
            foreach (var potion in potions)
            {
                SavedPotionsToMake.Add(potion);
            }
        }
    }
}
