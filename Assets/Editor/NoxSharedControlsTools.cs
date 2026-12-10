using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class NoxSharedControlsTools
{
    const string Kit = "Assets/gacha nox ui/";
    static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Kit + name + ".png");
    [MenuItem("Tools/Gacha Nox/Update Close Buttons And Studio Strip")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode first.");
        EditorSceneManager.SaveOpenScenes();
        foreach (string path in new[] { "Assets/_Game/Prefabs/tst/PlayPanel.prefab", "Assets/_Game/Prefabs/tst/RightPanel.prefab" })
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                CloseButtons(root);
                foreach (var panel in root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "AnimationPanel").ToArray()) Studio(panel.gameObject);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        var scene = EditorSceneManager.OpenScene("Assets/_Game/Scenes/_Game.unity", OpenSceneMode.Single);
        foreach (var root in scene.GetRootGameObjects()) CloseButtons(root);
        var ui = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<UiMnager>(true)).First();
        Studio(ui.SelectModBtn); Studio(ui.SelectModBtnLSCP);
        foreach (var root in scene.GetRootGameObjects())
            foreach (var component in root.GetComponentsInChildren<Component>(true))
                if (component != null && PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        Debug.Log("NOX_SHARED_CONTROLS_APPLIED: unified close icons and Studio strip with character arrows.");
    }
    static void Rect(Transform t, float x0, float y0, float x1, float y1)
    {
        var r = (RectTransform)t; r.anchorMin = new Vector2(x0,y0); r.anchorMax = new Vector2(x1,y1);
        r.offsetMin = r.offsetMax = Vector2.zero; r.localScale = Vector3.one;
    }
    public static void CloseButtons(GameObject root)
    {
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            var graphic = button.GetComponent<Image>();
            bool close = button.name == "Back" || button.name.IndexOf("close", StringComparison.OrdinalIgnoreCase) >= 0 ||
                Enumerable.Range(0, button.onClick.GetPersistentEventCount()).Any(i => button.onClick.GetPersistentMethodName(i) == "Init") ||
                button.GetComponentsInChildren<Image>(true).Any(i => i.sprite != null && (i.sprite.name == "close-button" || i.sprite.name == "icon-close"));
            if (!close || graphic == null) continue;
            foreach (var child in button.GetComponentsInChildren<Graphic>(true)) if (child != graphic) child.enabled = false;
            graphic.sprite = Sprite("settings/close"); graphic.type = Image.Type.Simple; graphic.color = Color.white;
            graphic.enabled = true; graphic.preserveAspect = true; button.targetGraphic = graphic;
        }
    }
    public static void Studio(GameObject root)
    {
        if (root == null) return;
        var buttons = root.GetComponentsInChildren<Button>(true).Where(b => Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)=="SelectPlayerByIndex")).ToArray();
        if (buttons.Length == 0) return;
        Rect(root.transform, 0, .005f, 1, .145f);
        var background = root.GetComponent<Image>(); background.sprite = Sprite("character choice frame"); background.type = Image.Type.Simple; background.color = Color.white; background.enabled = true;
        foreach (var image in root.GetComponentsInChildren<Image>(true))
            if (image != background && !buttons.Any(b => image.transform.IsChildOf(b.transform)) && !image.name.StartsWith("Nox Studio")) image.enabled = false;
        foreach (var layout in root.GetComponentsInChildren<LayoutGroup>(true)) layout.enabled = false;
        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            for (var parent = button.transform.parent; parent != root.transform; parent = parent.parent) Rect(parent,0,0,1,1);
            float width = .79f / buttons.Length;
            Rect(button.transform,.105f+i*width,.12f,.105f+i*width+width*.8f,.88f);
            var preview = button.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.Find("Eyes")!=null);
            foreach (var image in button.GetComponentsInChildren<Image>(true))
                if (image.transform != button.transform && (preview == null || !image.transform.IsChildOf(preview))) image.enabled = false;
            var graphic = button.GetComponent<Image>(); graphic.enabled = true; graphic.sprite = Sprite("default character button selected");
            graphic.type = Image.Type.Simple; graphic.color = Color.white; button.targetGraphic = graphic;
        }
        var strip = root.GetComponent<NoxStudioStrip>() ?? root.AddComponent<NoxStudioStrip>();
        strip.slots = buttons; strip.tile = Sprite("default character button"); strip.outlinedTile = Sprite("default character button selected");
        strip.previous = Arrow(root.transform,"Nox Studio Previous","back button",.015f,.075f);
        strip.next = Arrow(root.transform,"Nox Studio Next","next button",.925f,.985f);
        EditorUtility.SetDirty(strip);
    }
    static Button Arrow(Transform parent,string name,string sprite,float left,float right)
    {
        var child = parent.Find(name);
        var obj = child != null ? child.gameObject : new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));
        obj.transform.SetParent(parent,false); obj.layer = parent.gameObject.layer; Rect(obj.transform,left,.25f,right,.75f);
        var image = obj.GetComponent<Image>(); image.sprite = Sprite(sprite); image.color = Color.white; image.type = Image.Type.Simple;
        var button = obj.GetComponent<Button>(); button.targetGraphic=image; return button;
    }
}
