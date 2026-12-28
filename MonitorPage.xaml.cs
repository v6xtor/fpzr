using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Storage;

namespace PrezaoFree;

public partial class MonitorPage : ContentPage
{
    private readonly IDispatcherTimer _refreshTimer;

    public MonitorPage()
    {
        InitializeComponent();
        _refreshTimer = Dispatcher.CreateTimer();
        _refreshTimer.Interval = TimeSpan.FromSeconds(1);
        _refreshTimer.Tick += (_, _) => RefreshStatus();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshStatus();
        _refreshTimer.Start();
    }

    protected override void OnDisappearing()
    {
        _refreshTimer.Stop();
        base.OnDisappearing();
    }

    private void RefreshStatus()
    {
        try { RefreshStatusCore(); }
        catch (Exception ex)
        {
            Android.Util.Log.Warn("FPZR", ex.ToString());
            StatusLabel.Text = "Monitor indisponível";
            LastEventLabel.Text = "O simulador continua disponível.";
        }
    }

    private void RefreshStatusCore()
    {
        var context = Android.App.Application.Context;
        var enabled = Android.Provider.Settings.Secure.GetString(context.ContentResolver,
            "enabled_accessibility_services") ?? string.Empty;
        string service = $"{context.PackageName}/{MonitorAccessibilityService.ServiceName}";
        string shortService = $"{context.PackageName}/.MonitorAccessibilityService";
        bool active = enabled.Split(':').Any(x => x == service || x == shortService);
        StatusLabel.Text = active ? "Serviço habilitado" : "Serviço desabilitado";
        StatusLabel.TextColor = Color.FromArgb(active ? "#69D79C" : "#FFFFFF");
        long last = Preferences.Default.Get(MonitorAccessibilityService.LastEventKey, 0L);
        LastEventLabel.Text = last > 0
            ? $"Último evento: {DateTimeOffset.FromUnixTimeMilliseconds(last).ToLocalTime():dd/MM HH:mm:ss}"
            : "Nenhum evento registrado";
        long deadline = SessionReminder.Deadline;
        var remaining = TimeSpan.FromMilliseconds(Math.Max(0,
            deadline - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
        TimerLabel.Text = deadline == 0 ? "00:00" : remaining.TotalSeconds <= 0
            ? "Concluído" : $"{(int)remaining.TotalMinutes:00}:{remaining.Seconds:00}";
    }

    private async void OnAccessibilityClicked(object sender, EventArgs e)
    {
        try
        {
            var context = Android.App.Application.Context;
            using var intent = new Android.Content.Intent(Android.Provider.Settings.ActionAccessibilitySettings);
            intent.AddFlags(Android.Content.ActivityFlags.NewTask);
            context.StartActivity(intent);
        }
        catch (Exception ex) { await DisplayAlertAsync("Acessibilidade", ex.Message, "OK"); }
    }

    private async void OnOpenClicked(object sender, EventArgs e)
    {
        try
        {
            var context = Android.App.Application.Context;
            using var intent = context.PackageManager?.GetLaunchIntentForPackage(MonitorAccessibilityService.TargetPackage);
            if (intent == null)
            {
                await DisplayAlertAsync("Aplicativo não encontrado", "Instale o Prezão Free original.", "OK");
                return;
            }
            intent.AddFlags(Android.Content.ActivityFlags.NewTask);
            context.StartActivity(intent);
        }
        catch (Exception ex) { await DisplayAlertAsync("Não foi possível abrir", ex.Message, "OK"); }
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(MinutesEntry.Text, out int minutes) || minutes is < 1 or > 120)
        {
            await DisplayAlertAsync("Duração inválida", "Escolha de 1 a 120 minutos.", "OK");
            return;
        }
        try
        {
            var permission = await Permissions.RequestAsync<Permissions.PostNotifications>();
            SessionReminder.Start(minutes);
            ReminderLabel.Text = permission == PermissionStatus.Granted
                ? "Lembrete programado. O Android pode atrasar a notificação em segundo plano."
                : "Temporizador iniciado. Permita notificações nas configurações para receber lembretes.";
            RefreshStatus();
        }
        catch (Exception ex) { await DisplayAlertAsync("Temporizador", ex.Message, "OK"); }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        SessionReminder.Stop();
        RefreshStatus();
        ReminderLabel.Text = "Temporizador cancelado.";
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        Preferences.Default.Remove(MonitorAccessibilityService.LastEventKey);
        RefreshStatus();
    }
}
