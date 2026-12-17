namespace CopperlineDemo;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    private async void OnSignInClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlertAsync("Validation", "Please enter email and password.", "OK");
            return;
        }
        await Navigation.PushAsync(new MainPage());
    }

    private async void OnGuestClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }
}