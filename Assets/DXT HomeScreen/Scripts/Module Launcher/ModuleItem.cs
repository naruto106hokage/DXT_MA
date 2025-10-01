using System;
using UnityEngine;
using UnityEngine.UI;

public class ModuleItem : MonoBehaviour
{
    [SerializeField] private Button launchButton;
    [SerializeField] private Button button;
    [SerializeField] private Text text;
    
    [SerializeField]private RectTransform rectTransform;
    [SerializeField]private int maxCharacter = 10;

    private string packageName;

    private void Start()
    {
        button = gameObject.GetComponent<Button>();
        button.onClick.AddListener(OnLaunchApp);
        
        string originalText = text.text;

        if (originalText.Length > maxCharacter)
        {
            text.text = originalText.Substring(0, maxCharacter)+"...";
        }
    }

    // Called by ModuleLoader after instantiating
    public void Initialize(string pkgName)
    {
        packageName = pkgName;

        if (launchButton != null)
        {
            launchButton.onClick.AddListener(OnLaunchApp);
        }
    }

    private void OnLaunchApp()
    {
        AppLauncher.Instance.LaunchApp(packageName);
    }
}