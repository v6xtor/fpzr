using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Microsoft.Maui.Storage;

namespace PrezaoFree;

internal static class SessionReminder
{
    public const string DeadlineKey = "manual_reminder_deadline";
    private const string Channel = "session_reminders";
    private const int RequestCode = 2001;
    private const int NotificationId = 2002;
    private static Context AppContext => Android.App.Application.Context;

    public static long Deadline => Preferences.Default.Get(DeadlineKey, 0L);

    private static PendingIntent? GetAlarm(long deadline)
    {
        var intent = new Intent(AppContext, typeof(SessionReminderReceiver));
        intent.PutExtra(DeadlineKey, deadline);
        return PendingIntent.GetBroadcast(AppContext, RequestCode, intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
    }

    public static void Start(int minutes)
    {
        Stop();
        long deadline = DateTimeOffset.UtcNow.AddMinutes(minutes).ToUnixTimeMilliseconds();
        var alarm = (AlarmManager?)AppContext.GetSystemService(Context.AlarmService)
            ?? throw new InvalidOperationException("Temporizador indisponível");
        using var operation = GetAlarm(deadline)
            ?? throw new InvalidOperationException("Não foi possível programar o lembrete");
        // Inexact by design: no special exact-alarm permission is required.
        Preferences.Default.Set(DeadlineKey, deadline);
        try { alarm.SetAndAllowWhileIdle(AlarmType.RtcWakeup, deadline, operation); }
        catch { Preferences.Default.Remove(DeadlineKey); throw; }
    }

    public static void Stop()
    {
        var alarm = (AlarmManager?)AppContext.GetSystemService(Context.AlarmService);
        using var operation = GetAlarm(0);
        if (operation != null) alarm?.Cancel(operation);
        Preferences.Default.Remove(DeadlineKey);
        (AppContext.GetSystemService(Context.NotificationService) as NotificationManager)?.Cancel(NotificationId);
    }

    public static void Notify(long deadline)
    {
        if (deadline <= 0 || deadline != Deadline ||
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() < deadline)
            return;
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu &&
            AppContext.CheckSelfPermission("android.permission.POST_NOTIFICATIONS") != Permission.Granted)
            return;
        var manager = AppContext.GetSystemService(Context.NotificationService) as NotificationManager;
        if (manager == null || !manager.AreNotificationsEnabled()) return;
        manager.CreateNotificationChannel(new NotificationChannel(Channel,
            "Lembretes de sessão", NotificationImportance.Default));
        var open = new Intent(AppContext, typeof(MainActivity));
        open.AddFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
        using var pending = PendingIntent.GetActivity(AppContext, NotificationId, open,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);
        using var builder = new Notification.Builder(AppContext, Channel)
            .SetSmallIcon(Android.Resource.Drawable.IcDialogInfo)
            .SetContentTitle("Temporizador concluído")
            .SetContentText("O tempo escolhido por você terminou.")
            .SetContentIntent(pending)
            .SetAutoCancel(true);
        manager.Notify(NotificationId, builder.Build());
    }
}

[BroadcastReceiver(Enabled = true, Exported = false)]
public class SessionReminderReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (intent != null)
            SessionReminder.Notify(intent.GetLongExtra(SessionReminder.DeadlineKey, 0L));
    }
}
