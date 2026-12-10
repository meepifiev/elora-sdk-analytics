using UnityEngine;

namespace Elora.SDK.Analytics
{
    public static class AnalyticsLog
    {
        private const string Prefix = "[Elora SDK Analytics] ";

        private static bool _counterReported;

        public static void Write(string message)
        {
            if (EloraSDK.LogLevel == LogLevel.All)
            {
                Debug.Log(Prefix + message);
            }
        }

        public static void Missing(string name)
        {
            if (_counterReported || EloraSDK.LogLevel == LogLevel.None)
            {
                return;
            }

            _counterReported = true;
            Debug.LogWarning(Prefix + "goal " + name + " is not sent: the active configuration has no Yandex Metrica counter. Fill it in the toolkit, section Configurations.");
        }
    }
}
