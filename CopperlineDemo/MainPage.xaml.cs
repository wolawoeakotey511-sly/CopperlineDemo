using CopperlineDemo.Data;
using CopperlineDemo.Models;

namespace CopperlineDemo;

public partial class MainPage : ContentPage
{
    private readonly List<Excursion> _allExcursions = MockData.Excursions;

    public MainPage()
    {
        InitializeComponent();
        ExcursionList.ItemsSource = _allExcursions;
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.ToLower() ?? string.Empty;
        ExcursionList.ItemsSource = string.IsNullOrEmpty(query)
            ? _allExcursions
            : _allExcursions.Where(x => x.Name.ToLower().Contains(query)).ToList();
    }

    private async void OnBookNowClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Excursion excursion)
        {
            await Navigation.PushAsync(new DetailPage(excursion));
        }
    }
}