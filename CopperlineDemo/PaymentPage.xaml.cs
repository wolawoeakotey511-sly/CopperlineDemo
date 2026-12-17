using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class PaymentPage : ContentPage
{
    private readonly Excursion _excursion;
    private readonly Departure _departure;
    private readonly List<Passenger> _passengers;
    private readonly double _total;

    public PaymentPage(Excursion excursion, Departure departure, List<Passenger> passengers)
    {
        InitializeComponent();
        _excursion = excursion;
        _departure = departure;
        _passengers = passengers;
        _total = excursion.BasePrice * passengers.Count;
        TotalLabel.Text = $"Total: {_total:0} ₽";
        MethodPicker.SelectedIndex = 0;
    }

    private async void OnPayClicked(object? sender, EventArgs e)
    {
        if (MethodPicker.SelectedIndex == 0)
        {
            if (string.IsNullOrWhiteSpace(CardNumberEntry.Text) ||
                string.IsNullOrWhiteSpace(ExpiryEntry.Text) ||
                string.IsNullOrWhiteSpace(CvvEntry.Text))
            {
                await DisplayAlertAsync("Payment", "Please fill card details.", "OK");
                return;
            }
        }

        PayButton.IsEnabled = false;
        await Task.Delay(800);
        await Navigation.PushAsync(new ConfirmationPage(_excursion, _departure, _passengers));
    }
}