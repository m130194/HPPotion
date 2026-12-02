using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace HarryPotterPotions.ViewModels
{
    public class AppViewModel : INotifyPropertyChanged
    {

        

        private double _globalFontSize = Preferences.Default.Get("GlobalFontSize", (double)14d);
        public double GlobalFontSize
        {
            get => _globalFontSize;
            set
            {
                double roundedValue = Math.Round(value);
                _globalFontSize = roundedValue;

                Preferences.Default.Set(
                        "GlobalFontSize",
                        roundedValue);

                OnPropertyChanged(nameof(GlobalFontSize));

                Application.Current!.Resources["GlobalFontSize"] = roundedValue;
            }
        }


        public AppViewModel()
        {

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
