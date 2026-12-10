using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class NoxSettingsThemeTools
{
    const string Folder = "Assets/gacha nox ui/settings/";
    [MenuItem("Tools/Gacha Nox/Apply Supplied Settings UI")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode first.");
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.Refresh();
        foreach (string path in Directory.GetFiles(Folder, "*.png"))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        string prefab = "Assets/_Game/Prefabs/tst/PlayPanel.prefab";
        var contents = PrefabUtility.LoadPrefabContents(prefab);
        try
        {
            var holder = contents.transform.Find("SettingPanels");
            if (holder != null)
            {
                Rect(holder, 0, 0, 1, 1);
                var image = holder.GetComponent<Image>(); if (image != null) image.enabled = false;
                foreach (Transform child in holder) if (child.name.StartsWith("Nox Settings")) child.gameObject.SetActive(false);
                Configure(holder.Find("Panel").gameObject);
            }
            PrefabUtility.SaveAsPrefabAsset(contents, prefab);
        }
        finally { PrefabUtility.UnloadPrefabContents(contents); }
        var scene = EditorSceneManager.OpenScene("Assets/_Game/Scenes/_Game.unity", OpenSceneMode.Single);
        var ui = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<UiMnager>(true)).First();
        Configure(ui.SettingsPanel); Configure(ui.SettingsPanelLSCP);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        Debug.Log("NOX_SETTINGS_APPLIED: supplied phone artwork and music/sound states; existing settings actions retained.");
    }
    static bool IsClose(Button b) => Enumerable.Range(0, b.onClick.GetPersistentEventCount()).Any(i => b.onClick.GetPersistentMethodName(i) == "Init");
    static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Folder + name + ".png");
    static void Rect(Transform transform, float x0, float y0, float x1, float y1)
    {
        var rect = (RectTransform)transform; rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1);
        rect.offsetMin = rect.offsetMax = Vector2.zero; rect.localScale = Vector3.one;
    }
    static void StretchParents(Transform child, Transform root)
    {
        for (var parent = child.parent; parent != null && parent != root; parent = parent.parent) Rect(parent, 0, 0, 1, 1);
    }
    public static void Configure(GameObject root)
    {
        if (root == null) return;
        var switches = root.GetComponentsInChildren<LightSettingsSwitch>(true);
        var close = root.GetComponentsInChildren<Button>(true).First(IsClose);
        var font = root.GetComponentsInChildren<Text>(true).Select(t => t.font).First(f => f != null);
        foreach (var graphic in root.GetComponentsInChildren<Graphic>(true)) graphic.enabled = false;
        var rect = (RectTransform)root.transform; rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(900, 1000); rect.localScale = Vector3.one;
        var frame = root.GetComponent<Image>() ?? root.AddComponent<Image>();
        frame.enabled = true; frame.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/gacha nox ui/phone bg.png");
        frame.type = Image.Type.Simple; frame.color = Color.white;
        foreach (var view in switches)
        {
            bool music = view.GetComponentsInParent<Text>(true).Any(t => t.text == "Music");
            StretchParents(view.transform, root.transform);
            Rect(view.transform, .12f, music ? .50f : .21f, .88f, music ? .65f : .36f);
            view.useImageLabel = true; view.onSprite = Sprite(music ? "music on" : "sound on");
            view.offSprite = Sprite(music ? "music off" : "sound off");
            view.track.enabled = true; view.track.type = Image.Type.Simple; view.track.preserveAspect = true;
            view.Refresh(); EditorUtility.SetDirty(view);
        }
        StretchParents(close.transform, root.transform); Rect(close.transform, .82f, .77f, .88f, .84f);
        var closeImage = close.GetComponent<Image>(); closeImage.enabled = true; closeImage.sprite = Sprite("close");
        closeImage.color = Color.white; closeImage.type = Image.Type.Simple; closeImage.preserveAspect = true;
        close.targetGraphic = closeImage;
        var icon = Widget(root.transform, "Nox Settings Icon"); Rect(icon.transform, .44f, .79f, .56f, .89f);
        icon.sprite = Sprite("settings icon"); icon.enabled = true; icon.color = Color.white; icon.preserveAspect = true; icon.raycastTarget = false;
        var titleObject = root.transform.Find("Nox Settings Title");
        var title = titleObject != null ? titleObject.GetComponent<Text>() : new GameObject("Nox Settings Title", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        title.transform.SetParent(root.transform, false); title.gameObject.layer = root.layer; Rect(title.transform, .3f, .73f, .7f, .79f);
        title.text = "Settings"; title.font = font; title.fontSize = 40; title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color(.64f, .37f, .87f); title.enabled = true; title.raycastTarget = false;
    }
    static Image Widget(Transform parent, string name)
    {
        var existing = parent.Find(name);
        var image = existing != null ? existing.GetComponent<Image>() : new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false); image.gameObject.layer = parent.gameObject.layer; return image;
    }
}
