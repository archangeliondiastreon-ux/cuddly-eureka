using Android.App;
using Android.Content;
using Android.OS;
using DefiArbApp.Core.Services;

namespace DefiArbApp.Android;

/// <summary>
/// Master Service carrier al estilo de los servicios de Google en Android:
/// servicio FOREGROUND persistente (notificación ongoing + StartSticky) que hospeda
/// el motor de trading local (AppServices.Master). La UI de Avalonia puede cerrarse o
/// romperse: el motor sigue corriendo en este servicio y la app se reengancha al abrir.
/// Siempre arranca en modo PAPER; el live con contrato solo se habilita desde la app
/// con AutoExecute. Honestidad: en Android el sistema puede matar el proceso si el
/// usuario fuerza el cierre o el battery saver; por eso StartSticky + estado en disco.
/// </summary>
[Service(Exported = false)]
public class MasterForegroundService : Service
{
    private const int NotificationId = 4242;
    private const string ChannelId = "defiarbapp.master";

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        CreateNotificationChannel();

        var notif = new Notification.Builder(this, ChannelId)!
            .SetContentTitle("DeFi Arb App - Master Service")!
            .SetContentText("Motor de trading local corriendo (modo paper)")!
            .SetSmallIcon(Resource.Mipmap.Icon)!
            .SetOngoing(true)!
            .Build();

        StartForeground(NotificationId, notif);

        AppServices.Initialize();
        if (!AppServices.Master.IsRunning)
            AppServices.Master.Start(paperOnly: true);

        // Sticky: si Android mata el proceso, lo reinicia solo
        return StartCommandResult.Sticky;
    }

    public override void OnDestroy()
    {
        if (AppServices.Master.IsRunning)
            AppServices.Master.Stop();
        base.OnDestroy();
    }

    public override IBinder? OnBind(Intent? intent) => null; // servicio no-vinculado (started service)

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O) return;
        var channel = new NotificationChannel(ChannelId, "Master Service", NotificationImportance.Low);
        channel.Description = "Motor de trading local corriendo en segundo plano";
        var mgr = (NotificationManager?)GetSystemService(NotificationService)!;
        mgr.CreateNotificationChannel(channel);
    }

    /// <summary>Arranca el servicio foreground desde cualquier parte de la app.</summary>
    public static void StartMaster(Context context)
    {
        var intent = new Intent(context, typeof(MasterForegroundService));
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            context.StartForegroundService(intent);
        else
            context.StartService(intent);
    }
}
