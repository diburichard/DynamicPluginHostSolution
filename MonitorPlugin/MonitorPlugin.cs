using PluginContracts;
using System.IO;


namespace MonitorPlugin
{
    public class MonitorPlugin : IPlugin
    {
        private IHostContext? _host;
        private FileSystemWatcher? _watcher;

        public string Name => "Monitor de Archivos";

        public void Initialize(IHostContext hostContext)
        {
            _host = hostContext;
            _watcher = new FileSystemWatcher(@"C:\files2")
            {
                IncludeSubdirectories = false,
                EnableRaisingEvents = false,
                Filter = "*.*"
            };

            _watcher.Created += OnFileCreated;
            _watcher.Deleted += OnFileDeleted;
            _watcher.Changed += OnFileChanged;
        }

        public void Start()
        {
            if (_watcher != null)
                _watcher.EnableRaisingEvents = true;

            _host?.ShowNotification(Name, "Monitoreo iniciado en C:\\files2");
        }

        public void Stop()
        {
            if (_watcher != null)
                _watcher.EnableRaisingEvents = false;

            _host?.ShowNotification(Name, "Monitoreo detenido 2");
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            _host?.ShowNotification(Name, $"Archivo creado 2: {e.Name}");
        }

        private void OnFileDeleted(object sender, FileSystemEventArgs e)
        {
            _host?.ShowNotification(Name, $"Archivo eliminado 2: {e.Name}");
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            _host?.ShowNotification(Name, $"Archivo modificado 2: {e.Name}");
        }

        public void Dispose()
        {
            if (_watcher != null)
            {
                _watcher.Created -= OnFileCreated;
                _watcher.Deleted -= OnFileDeleted;
                _watcher.Changed -= OnFileChanged;
                _watcher.Dispose();
            }
        }
    }

}
