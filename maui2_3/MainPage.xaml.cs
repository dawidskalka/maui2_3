namespace maui2_3;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnRegisterClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FirstNameEntry.Text) ||
            string.IsNullOrWhiteSpace(LastNameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            MessageLabel.TextColor = Microsoft.Maui.Graphics.Colors.Red;
            MessageLabel.Text = "Wszystkie pola muszą być wypełnione!";
        }
        else
        {
            MessageLabel.TextColor = Microsoft.Maui.Graphics.Colors.Green;
            MessageLabel.Text = "Rejestracja pomyślna!";
        }
    }
}