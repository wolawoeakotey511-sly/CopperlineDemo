using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class DetailPage : ContentPage
{
    private readonly Excursion _excursion;
    private Departure? _selectedDeparture;

    public DetailPage(Excursion excursion)
    {
        InitializeComponent();
        _excursion = excursion;
        BindingContext = excursion;
        DepartureList.ItemsSource = excursion.Departures;
    }

    private void OnDepartureSelected(object? sender, SelectionChangedEventArgs e)
    {
        _selectedDeparture = e.CurrentSelection.FirstOrDefault() as Departure;
        BookButton.IsEnabled = _selectedDeparture != null;
    }

    private async void OnBookClicked(object? sender, EventArgs e)
    {
        if (_selectedDeparture != null)
        {
            await Navigation.PushAsync(new PassengerPage(_excursion, _selectedDeparture));
        }
    }
}