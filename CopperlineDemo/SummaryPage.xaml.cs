using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class SummaryPage : ContentPage
{
    private readonly Excursion _excursion;
    private readonly Departure _departure;
    private readonly List<Passenger> _passengers;

    public SummaryPage(Excursion excursion, Departure departure, List<Passenger> passengers)
    {
        InitializeComponent();
        _excursion = excursion;
        _departure = departure;
        _passengers = passengers;

        ExcursionLabel.Text = excursion.Name;
        DateTimeLabel.Text = $"Date/Time: {departure.DateTime:dd.MM.yyyy HH:mm}";
        VesselLabel.Text = $"Vessel: {excursion.VesselName}";

        foreach (var p in passengers)
        {
            PassengerList.Children.Add(new Label
            {
                Text = $"• {p.FullName} ({p.DocumentType} {p.DocumentNumber})"
            });
        }

        var subtotal = excursion.BasePrice * passengers.Count;
        SubtotalLabel.Text = $"Subtotal ({passengers.Count} × {excursion.BasePrice:0} ₽) = {subtotal:0} ₽";
        TotalLabel.Text = $"Total: {subtotal:0} ₽";
    }

    private async void OnProceedToPaymentClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new PaymentPage(_excursion, _departure, _passengers));
    }

    private async void OnEditPassengersClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}