using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PluginContracts
{
    public interface IHostContext
    {
        void ShowNotification(string title, string message);
    }
}
