using System.Collections.Generic;

namespace Elora.SDK.Analytics
{
    public interface IAnalyticsReporter
    {
        void Send(string name);
        void Send(string name, Dictionary<string, string> data);
    }
}
