namespace HaS_MauiClient;

public partial class MapPage : ContentPage
{
    public MapPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            await DisplayAlert("No connection", "The map needs internet to load.", "OK");
    }
}