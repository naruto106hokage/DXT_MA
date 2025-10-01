using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class ModuleData
{
    public string AppName_English;
    public string AppName_Korean;
    public string AppName_Arabic;
    public string AppName_Spanish;
    public string AppName_Portuguese;
    public string AppName_SimplifiedChinese;
    public string AppName_TraditionalChinese;
    public string AppName_Vietnamese;
    public string AppName_Polish;
    public string AppName_Indonesea;
    public string AppName_Philipins;
    public string AppName_French;
    public string AppName_Malay;
    public string AppName_Russian;
    public string AppName_Turkish;
    public string AppName_Thai;
    public string AppName_Hindi;
    public string AppName_Marathi;
    public string package;
    public string topic;
    public string thumb_image;
}

[System.Serializable]
public class ModuleList
{
    public List<ModuleData> module;
}

public class ModuleLoader : MonoBehaviour
{
    [Header("References")]
    public GameObject moduleParent;       // Parent with GridLayoutGroup
    public GameObject modulePrefab;       // The Module prefab (UI)

    [Header("Resource Settings")]
    public string jsonFileName = "demoModule"; 

    void Start()
    {
        LoadModules();
    }

    void LoadModules()
     {
        // Load the JSON from Resources
        TextAsset jsonText = Resources.Load<TextAsset>(jsonFileName);
        if (jsonText == null)
        {
            Debug.LogError("JSON file not found at Resources/PNG/" + jsonFileName);
            return;
        }

        // Parse JSON
        ModuleList moduleList = JsonUtility.FromJson<ModuleList>(jsonText.text);

        // Destroy existing children (optional)
        foreach (Transform child in moduleParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Loop through the module data
        foreach (ModuleData data in moduleList.module)
        {
            // Create UI item
            GameObject moduleGO = Instantiate(modulePrefab, moduleParent.transform);

            ModuleItem moduleItem = moduleGO.GetComponent<ModuleItem>();
            moduleItem.Initialize(data.package);
            // Set Text
            Text textComponent = moduleGO.GetComponentInChildren<Text>();
            if (textComponent != null)
            {
                textComponent.text = data.AppName_English;
            }
            else
            {
                Debug.LogWarning("Text component not found in prefab.");
            }

            // Set Image
            Image[] imageComponents = moduleGO.GetComponentsInChildren<Image>();
            foreach (Image img in imageComponents)
            {
                if (img.gameObject.name == "Thumbnail")
                {
                    Sprite thumbnail = Resources.Load<Sprite>("PNG/" + data.thumb_image.Replace(".png", ""));
                    if (thumbnail != null)
                    {
                        img.sprite = thumbnail;
                    }
                    else
                    {
                        Debug.LogWarning("Thumbnail not found for: " + data.thumb_image);
                    }
                    break;
                }
            }
        }
    }
    
}
