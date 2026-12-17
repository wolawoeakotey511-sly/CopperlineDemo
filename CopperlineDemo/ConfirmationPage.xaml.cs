using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class ConfirmationPage : ContentPage
{
    public ConfirmationPage(Excursion excursion, Departure departure, List<Passenger> passengers)
    {
        InitializeComponent();
        var bookingId = $"CR-2026-{DateTime.Now.Millisecond}";
        ExcursionLabel.Text = $"{excursion.Name} · {departure.DateTime:dd.MM HH:mm} · {passengers.Count} passengers";
        BookingIdLabel.Text = $"Booking ID: {bookingId}";
        QrView.Value = $"{bookingId}|{departure.Id}|CHECKSUM";
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}