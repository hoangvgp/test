using UnityEngine;

public sealed class MobileRuntimeSettings : MonoBehaviour
{
    [SerializeField, Range(30, 120)] private int targetFrameRate = 60;
    [SerializeField, Range(0.5f, 1f)] private float mobileResolutionScale = 0.85f;
    [SerializeField] private bool keepScreenAwake = true;

    private void Awake()
    {
#if UNITY_ANDROID || UNITY_IOS
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrameRate;

        int width = Mathf.Max(1, Mathf.RoundToInt(Screen.currentResolution.width * mobileResolutionScale));
        int height = Mathf.Max(1, Mathf.RoundToInt(Screen.currentResolution.height * mobileResolutionScale));
        Screen.SetResolution(width, height, Screen.fullScreenMode);

        Screen.sleepTimeout = keepScreenAwake ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
#endif
    }
}
