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
    public class FavouritesViewModel : INotifyPropertyChanged

    {


        private Potion _selectedPotion;

        public Potion SelectedPotion
        {
            get => _selectedPotion;
            set

            {
                _selectedPotion = value;
                OnPropertyChanged();
            }

        }

        private readonly Repository _repository;

        public ObservableCollection<Potion> SavedPotionsToMake =>
            _repository.SavedPotionsToMake;

        public Command ButtonSearchCommand { get; private set; }
        public Command TapViewPotionCommand { get; private set; }
        public Command DeletePotionCommand { get; private set; }

        public Command<Potion> SetSelectedPotionCommand { get; private set; }

        public FavouritesViewModel(Repository repository)
        {

            _repository = repository;
            TapViewPotionCommand = new Command<Potion>((selectedPotion) => ViewPotion(selectedPotion));
            DeletePotionCommand = new Command<Potion>((selectedPotion) => DeletePotion(selectedPotion));
            SetSelectedPotionCommand = new Command<Potion>((selectedPotion) => SetSelectedPotion(selectedPotion));

        }


        public void SetSelectedPotion(Potion selectedPotion)
        {
            _selectedPotion = selectedPotion;
        }

        public void ViewPotion(Potion selectedPotion) 
        {
            if (selectedPotion != null)
            {
                
            }
        }

        public void DeletePotion(Potion selectedPotion)
        {
            if (selectedPotion != null)
            {
                SavedPotionsToMake.Remove(selectedPotion);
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
