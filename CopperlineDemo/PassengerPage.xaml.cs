using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class PassengerPage : ContentPage
{
    private readonly Excursion _excursion;
    private readonly Departure _departure;
    private readonly List<Entry> _nameEntries = new();
    private readonly List<Entry> _docEntries = new();

    public PassengerPage(Excursion excursion, Departure departure)
    {
        InitializeComponent();
        _excursion = excursion;
        _departure = departure;
        SummaryLabel.Text = $"{excursion.Name} · {departure.DateTime:dd.MM HH:mm}";
        AddPassengerForm();
    }

    private void AddPassengerForm()
    {
        var index = _nameEntries.Count + 1;
        var nameEntry = new Entry { Placeholder = $"Passenger {index} Full Name *" };
        var docEntry = new Entry { Placeholder = $"Passenger {index} Document Number *" };
        _nameEntries.Add(nameEntry);
        _docEntries.Add(docEntry);

        PassengerContainer.Children.Add(new Label
        {
            Text = $"Passenger {index}",
            FontAttributes = FontAttributes.Bold
        });
        PassengerContainer.Children.Add(nameEntry);
        PassengerContainer.Children.Add(docEntry);
    }

    private void OnAddPassengerClicked(object? sender, EventArgs e)
    {
        AddPassengerForm();
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        var passengers = new List<Passenger>();
        for (int i = 0; i < _nameEntries.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(_nameEntries[i].Text) ||
                string.IsNullOrWhiteSpace(_docEntries[i].Text))
            {
                await DisplayAlertAsync("Validation", "Please fill all fields.", "OK");
                return;
            }
            passengers.Add(new Passenger
            {
                FullName = _nameEntries[i].Text,
                DocumentNumber = _docEntries[i].Text
            });
        }
        await Navigation.PushAsync(new SummaryPage(_excursion, _departure, passengers));
    }
}