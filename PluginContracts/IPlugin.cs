using System;


namespace PluginContracts
{
    public interface IPlugin : IDisposable
    {
        string Name { get; }
        void Initialize(IHostContext hostContext);
        void Start();
        void Stop();
    }
}
