using PluginContracts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Windows.Forms;

namespace DynamicPluginHost;

internal static class Program
{
    private static NotifyIcon? _trayIcon;
    private static IPlugin? _plugin;
    private static AssemblyLoadContext? _pluginContext;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        _trayIcon = new NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true,
            Text = "Dynamic Plugin Host",
            ContextMenuStrip = new ContextMenuStrip()
        };

        _trayIcon.ContextMenuStrip.Items.Add("Start Plugin", null, (s, e) => StartPlugin());
        _trayIcon.ContextMenuStrip.Items.Add("Stop Plugin", null, (s, e) => StopPlugin());
        _trayIcon.ContextMenuStrip.Items.Add("Update Plugin", null, (s, e) => UpdatePlugin());
        _trayIcon.ContextMenuStrip.Items.Add("Exit", null, (s, e) => Exit());

        Application.Run();
    }

    private static void StartPlugin()
    {
        if (_plugin != null) return;

        string pluginPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", "MonitorPlugin.dll");

        if (!File.Exists(pluginPath))
        {
            MessageBox.Show("Plugin no encontrado.");
            return;
        }

        _pluginContext = new AssemblyLoadContext("PluginContext", isCollectible: true);
        using var fs = new FileStream(pluginPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var assembly = _pluginContext.LoadFromStream(fs);

        var pluginType = assembly.GetTypes().FirstOrDefault(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);
        if (pluginType != null)
        {
            _plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
            _plugin.Initialize(new HostContext(_trayIcon!));
            _plugin.Start();
        }
    }

    private static void StopPlugin()
    {
        _plugin?.Stop();
        _plugin?.Dispose();
        _plugin = null;

        _pluginContext?.Unload();
        _pluginContext = null;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    private static void UpdatePlugin()
    {
        StopPlugin();

        string pluginFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
        string updateFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PluginUpdates");

        if (Directory.Exists(updateFolder))
        {
            foreach (var file in Directory.GetFiles(updateFolder, "*.dll"))
            {
                var dest = Path.Combine(pluginFolder, Path.GetFileName(file));
                File.Copy(file, dest, true);
            }
        }

        StartPlugin();
    }

    private static void Exit()
    {
        StopPlugin();
        _trayIcon!.Visible = false;
        Application.Exit();
    }
}

public class HostContext : IHostContext
{
    private readonly NotifyIcon _trayIcon;

    public HostContext(NotifyIcon trayIcon)
    {
        _trayIcon = trayIcon;
    }

    public void ShowNotification(string title, string message)
    {
        _trayIcon.ShowBalloonTip(3000, title, message, ToolTipIcon.Info);
    }
}
