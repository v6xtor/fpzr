namespace PrezaoFree;

public partial class MainPage : ContentPage
{
    private const int Total = 3;
    private const int Duration = 3;
    private CancellationTokenSource? _run;
    private int _completed;

    public MainPage() => InitializeComponent();

    private void UpdateCounters()
    {
        CompletedLabel.Text = $"{_completed} de {Total}";
        PointsLabel.Text = (_completed * 10).ToString();
    }

    private void SetRunning(bool running)
    {
        StartButton.IsEnabled = !running;
        StopButton.IsEnabled = running;
        ResetButton.IsEnabled = !running;
        ToolsButton.IsEnabled = !running;
    }

    private void ResetDisplay()
    {
        _completed = 0;
        UpdateCounters();
        PreviewLabel.Text = "Pronto para testar";
        CountdownLabel.Text = "3 segundos por anúncio";
        StatusLabel.Text = "Aguardando início";
        SimulationProgress.Progress = 0;
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (_run != null) return;
        var run = new CancellationTokenSource();
        _run = run;
        ResetDisplay();
        SetRunning(true);
        try
        {
            while (_completed < Total)
            {
                run.Token.ThrowIfCancellationRequested();
                PreviewLabel.Text = $"Anúncio fictício {_completed + 1}";
                StatusLabel.Text = "Simulando exibição local";
                SimulationProgress.Progress = 0;
                for (int remaining = Duration; remaining > 0; remaining--)
                {
                    CountdownLabel.Text = $"Fecha em {remaining}s";
                    await Task.Delay(TimeSpan.FromSeconds(1), run.Token);
                    run.Token.ThrowIfCancellationRequested();
                    SimulationProgress.Progress = (Duration - remaining + 1d) / Duration;
                }
                _completed++;
                UpdateCounters();
                PreviewLabel.Text = "Anúncio fictício fechado";
                CountdownLabel.Text = "+10 pontos de teste";
                StatusLabel.Text = "Fechamento automático simulado";
                await Task.Delay(400, run.Token);
            }
            PreviewLabel.Text = "Simulação concluída";
            CountdownLabel.Text = "Nenhum anúncio real exibido";
            StatusLabel.Text = "Todos os testes concluídos";
        }
        catch (OperationCanceledException)
        {
            PreviewLabel.Text = "Simulação interrompida";
            CountdownLabel.Text = "Somente testes locais concluídos foram contados";
            StatusLabel.Text = "Parado";
        }
        catch (Exception ex)
        {
            Android.Util.Log.Error("FPZR", ex.ToString());
            PreviewLabel.Text = "Falha na simulação";
            StatusLabel.Text = "Tente iniciar novamente";
        }
        finally
        {
            _run = null;
            run.Dispose();
            SetRunning(false);
        }
    }

    public void StopSimulation() => _run?.Cancel();

    private void OnStopClicked(object sender, EventArgs e) => StopSimulation();
    private void OnResetClicked(object sender, EventArgs e) { if (_run == null) ResetDisplay(); }

    private async void OnToolsClicked(object sender, EventArgs e)
    {
        if (_run != null) return;
        ToolsButton.IsEnabled = false;
        try { await Navigation.PushAsync(new MonitorPage()); }
        catch (Exception ex)
        {
            Android.Util.Log.Error("FPZR", ex.ToString());
            await DisplayAlertAsync("Ferramentas", "Não foi possível abrir as ferramentas manuais.", "OK");
        }
        finally { ToolsButton.IsEnabled = true; }
    }

    protected override void OnDisappearing()
    {
        StopSimulation();
        base.OnDisappearing();
    }
}
