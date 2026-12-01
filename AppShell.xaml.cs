using HarryPotterPotions.Views;

namespace HarryPotterPotions
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute("//" + nameof(ShopPage), typeof(ShopPage));
            Routing.RegisterRoute(nameof(CartPage), typeof(CartPage));
            Routing.RegisterRoute(nameof(PreferencesPage), typeof(PreferencesPage));
            Routing.RegisterRoute(nameof(FavouritesPage), typeof(FavouritesPage));
        }
    }
}
