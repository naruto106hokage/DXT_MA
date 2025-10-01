using System;
using UnityEngine;

public class AppLauncher : MonoBehaviour
{
    public static AppLauncher Instance;

    private void Start()
    {
        LaunchApp("com.dimenxion.dxt00002");
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void LaunchApp(string packageName)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
    try
    {
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
        using (AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager"))
        {
            AndroidJavaObject launchIntent = packageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", packageName);
            if (launchIntent != null)
            {
                currentActivity.Call("startActivity", launchIntent);
                Debug.Log("Successfully launched: " + packageName);
            }
            else
            {
                Debug.LogError("Launch intent not found for: " + packageName);
            }
        }
    }
    catch (System.Exception e)
    {
        Debug.LogError("Launch failed: " + e.Message);
    }
#else
        Debug.Log("Would launch app: " + packageName + " (only works on Android device)");
#endif
    }
}
