namespace PrezaoFree;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCheckStatusClicked(object sender, EventArgs e)
    {
        StatusLabel.Text = "Painel funcionando";
        await DisplayAlert("Prezao Free Monitor",
            "A interface está funcionando. A integração de acessibilidade ainda não está ativada.",
            "OK");
    }
}
