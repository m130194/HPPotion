namespace HarryPotterPotions.Views;
using HarryPotterPotions.Services;
using HarryPotterPotions.Models;
using System.Collections.ObjectModel;
using HarryPotterPotions.ViewModels;

public partial class CartPage : ContentPage
{

    public CartPage(CartViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

}