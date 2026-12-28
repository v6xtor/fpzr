using Android.AccessibilityServices;
using Android.App;
using Android.Content;
using Android.Views.Accessibility;
using Microsoft.Maui.Storage;

namespace PrezaoFree;

[Service(Name = MonitorAccessibilityService.ServiceName, Label = "Prezao Free Monitor",
    Permission = "android.permission.BIND_ACCESSIBILITY_SERVICE", Exported = true)]
[IntentFilter(new[] { "android.accessibilityservice.AccessibilityService" })]
[MetaData("android.accessibilityservice", Resource = "@xml/accessibility_service")]
public class MonitorAccessibilityService : AccessibilityService
{
    public const string ServiceName = "br.com.prezaofree.monitor.MonitorAccessibilityService";
    public const string TargetPackage = "br.com.mobicare.clarofree";
    public const string LastEventKey = "last_window_event";

    public override void OnAccessibilityEvent(AccessibilityEvent? e)
    {
        if (e?.EventType != EventTypes.WindowStateChanged ||
            e.PackageName?.ToString() != TargetPackage)
            return;
        Preferences.Default.Set(LastEventKey, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }

    public override void OnInterrupt() { }
}
