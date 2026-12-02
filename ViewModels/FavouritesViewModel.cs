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
    public partial class FavouritesViewModel : ObservableObject

    {

        [ObservableProperty]
        private Potion _selectedPotion;


        private readonly Repository _repository;

        private readonly SQLService _sqlService;

        public ObservableCollection<Potion> SavedPotionsToMake =>
            _repository.SavedPotionsToMake;

        public ObservableCollection<Potion> ViewPotionIngredients = new();


        //public Command TapViewPotionCommand { get; private set; }
        //public Command DeletePotionCommand { get; private set; }


        public FavouritesViewModel(SQLService sqlService, Repository repository)
        {

            _sqlService = sqlService;
            _repository = repository;
            //TapViewPotionCommand = new Command<Potion>((selectedPotion) => ViewPotion(selectedPotion));
            //DeletePotionCommand = new Command<Potion>((selectedPotion) => DeletePotion(selectedPotion));
            SeePotionsAsync();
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

        //public void SetSelectedPotion(Potion selectedPotion)
        //{
        //    _selectedPotion = selectedPotion;
        //}

        [RelayCommand]
        public void ViewPotion(Potion selectedPotion) 
        {
            if (selectedPotion != null)
            {
                ViewPotionIngredients.Add(selectedPotion);
            }
        }

        [RelayCommand]
        public void DeletePotion(Potion selectedPotion)
        {
            if (selectedPotion != null)
            {
                SavedPotionsToMake.Remove(selectedPotion);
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
