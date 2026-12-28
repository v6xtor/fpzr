namespace PrezaoFree;

public partial class App : Application
{
    public App() => InitializeComponent();

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var page = new MainPage();
        var navigation = new NavigationPage(page)
        {
            BarBackgroundColor = Color.FromArgb("#111116"),
            BarTextColor = Colors.White
        };
        var window = new Window(navigation);
        window.Stopped += (_, _) => page.StopSimulation();
        return window;
    }
}
