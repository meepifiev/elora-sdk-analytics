using UnityEngine;

namespace Elora.SDK.Analytics
{
    public static class AnalyticsCounter
    {
        public static string Read()
        {
            EloraSDKSettings settings = Resources.Load<EloraSDKSettings>(EloraSDKSettings.ResourcePath);
            SdkConfiguration configuration = settings == null ? null : settings.ActiveConfiguration;
            return configuration == null ? "" : configuration.YandexMetricaCounter;
        }
    }
}
