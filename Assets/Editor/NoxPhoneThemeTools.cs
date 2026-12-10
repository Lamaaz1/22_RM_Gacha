using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class NoxPhoneThemeTools
{
    const string Kit = "Assets/gacha nox ui/";
    const string ScenePath = "Assets/_Game/Scenes/_Game.unity";
    static readonly Color Ink = new Color(.22f, .13f, .30f);

    [MenuItem("Tools/Gacha Nox/Update Supplied Backgrounds Only")]
    public static void UpdateBackgroundsOnly()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode first.");
        EditorSceneManager.SaveOpenScenes();
        ConfigureImports();
        string path = "Assets/_Game/Prefabs/tst/PlayPanel.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            foreach (var panel in root.GetComponentsInChildren<LightBackgroundPanel>(true)) Gallery(panel.gameObject);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var ui = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<UiMnager>(true)).First();
        ConfigureBackgrounds(ui);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("NOX_BACKGROUNDS_APPLIED: " + ui.BackgrounButtonsLSCP.Count + " backgrounds; first is the new-player default.");
    }

    static void ConfigureBackgrounds(UiMnager ui)
    {
        Gallery(ui.BackgroundsP); Gallery(ui.BackgroundsPLSCP);
        ui.BackgrounButtons = ui.BackgroundsP.GetComponent<LightBackgroundPanel>().items.ToList();
        ui.BackgrounButtonsLSCP = ui.BackgroundsPLSCP.GetComponent<LightBackgroundPanel>().items.ToList();
        var first = ui.BackgrounButtonsLSCP.First().backgroundSprite;
        foreach (var stage in new[] { ui.BackgroundImage, ui.BackgroundImageLSCP })
        {
            var image = stage.GetComponent<Image>(); image.sprite = first; image.color = Color.white; image.type = Image.Type.Simple;
        }
    }

    [MenuItem("Tools/Gacha Nox/Apply Supplied Nox Phone UI")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Stop Play Mode before applying the UI.");
        EditorSceneManager.SaveOpenScenes();
        string backup = "Redesign/NoxPhone/backups/";
        Directory.CreateDirectory(backup);
        foreach (string file in new[] { ScenePath, "Assets/_Game/Prefabs/tst/RightPanel.prefab", "Assets/_Game/Prefabs/tst/PlayPanel.prefab", "Assets/_Game/Prefabs/CharacterButton.prefab" })
        {
            string destination = backup + Path.GetFileName(file);
            if (!File.Exists(destination)) File.Copy(file, destination);
        }
        ConfigureImports();
        foreach (string file in new[] { "Assets/_Game/Prefabs/tst/RightPanel.prefab", "Assets/_Game/Prefabs/tst/PlayPanel.prefab" })
        {
            var root = PrefabUtility.LoadPrefabContents(file);
            try { Style(root); PrefabUtility.SaveAsPrefabAsset(root, file); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var root in scene.GetRootGameObjects()) Style(root);
        var ui = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<UiMnager>(true)).First();
        foreach (var panel in new[] { ui.LeftPanel, ui.LeftPanelLSCP }) if (panel != null) SetRect(panel.transform, .004f, .165f, .159f, .985f);
        foreach (var panel in new[] { ui.RightPanel, ui.RightPanelLSCP }) if (panel != null) SetRect(panel.transform, .572f, .16f, .995f, .99f);
        var orientation = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<OrientationUI>(true)).FirstOrDefault();
        Navigation(ui.downp, orientation != null ? orientation.portraitLayout.transform : null);
        Navigation(ui.downpLSCP, orientation != null ? orientation.landscapeLayout.transform : null);
        foreach (var stage in new[] { ui.BackgroundImage, ui.BackgroundImageLSCP })
        {
            if (stage == null) continue;
            foreach (Transform child in stage.transform) if (child.name == "Light Theme Stage Title") child.gameObject.SetActive(false);
        }
        var dress = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<DressUpScript>(true)).First();
        foreach (var template in new[] { dress.PortraitPlayerTransform, dress.LandscapPlayerTransform })
        {
            SetRect(template, .165f, .155f, .567f, .97f);
            if (template.childCount > 0) SetRect(template.GetChild(0), 0, 0, 1, 1);
        }
        SetRect(dress.PlayerTransform.transform, .165f, .155f, .567f, .97f);
        foreach (Transform character in dress.PlayerTransform.transform) SetRect(character, 0, 0, 1, 1);
        dress.LandscapSwitch();
        ConfigureBackgrounds(ui);
        foreach (var panel in new[] { ui.SettingsPanel, ui.SettingsPanelLSCP })
        {
            if (panel == null) continue;
            var frame = panel.GetComponentsInChildren<Image>(true).FirstOrDefault(i => i.sprite != null && i.sprite.name == "panel") ?? panel.GetComponent<Image>();
            if (frame != null) { frame.sprite = Sprite("phone bg"); frame.type = Image.Type.Simple; frame.color = Color.white; }
        }
        foreach (var panel in new[] { ui.SelectModBtn, ui.SelectModBtnLSCP }) Studio(panel);
        foreach (var panel in new[] { ui.LeftPanel, ui.LeftPanelLSCP, ui.RightPanel, ui.RightPanelLSCP, ui.downp, ui.downpLSCP }) if (panel != null) panel.SetActive(true);
        foreach (var panel in new[] { ui.SettingsPanel, ui.SettingsPanelLSCP, ui.BackgroundsP, ui.BackgroundsPLSCP, ui.SelectModBtn, ui.SelectModBtnLSCP, ui.ScreenShotBtn, ui.ScreenShotBtnLSCP }) if (panel != null) panel.SetActive(false);
        if (orientation != null) { orientation.portraitLayout.SetActive(false); orientation.landscapeLayout.SetActive(true); }
        for (int i = 0; i < dress.PlayerTransform.transform.childCount; i++) dress.PlayerTransform.transform.GetChild(i).gameObject.SetActive(i == 0);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("NOX_PHONE_UI_APPLIED: supplied sprites, phone home and choice pages, ten character slots, four navigation buttons, preserved game events and character data.");
    }

    static void ConfigureImports()
    {
        foreach (string file in Directory.GetFiles(Kit, "*.png", SearchOption.AllDirectories))
        {
            var importer = AssetImporter.GetAtPath(file) as TextureImporter;
            if (importer == null) continue;
            if (importer.textureType == TextureImporterType.Sprite && importer.spriteImportMode == SpriteImportMode.Single &&
                importer.alphaIsTransparency && !importer.mipmapEnabled && importer.maxTextureSize == 2048) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    static Sprite Sprite(string name) { return AssetDatabase.LoadAssetAtPath<Sprite>(Kit + name + ".png"); }
    static void SetRect(Transform transform, float x0, float y0, float x1, float y1)
    {
        var rect = transform as RectTransform;
        if (rect == null) return;
        rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1);
        rect.offsetMin = rect.offsetMax = Vector2.zero; rect.localScale = Vector3.one;
    }
    static Image Widget(Transform parent, string name, Sprite sprite, float x0, float y0, float x1, float y1, bool button = false)
    {
        var existing = parent.Find(name);
        var go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false); go.layer = parent.gameObject.layer;
        SetRect(go.transform, x0, y0, x1, y1);
        var image = go.GetComponent<Image>(); image.sprite = sprite; image.color = Color.white; image.type = Image.Type.Simple; image.preserveAspect = true; image.raycastTarget = button;
        if (button) { var control = go.GetComponent<Button>(); if (control == null) control = go.AddComponent<Button>(); control.targetGraphic = image; }
        return image;
    }

    static void Style(GameObject root)
    {
        foreach (var text in root.GetComponentsInChildren<Text>(true)) text.color = Ink;
        foreach (var panel in root.GetComponentsInChildren<LightCharacterPanel>(true)) Characters(panel);
        foreach (var panel in root.GetComponentsInChildren<LightCustomizePanel>(true)) Phone(panel);
        foreach (var bar in root.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Down").ToArray()) Navigation(bar.gameObject, root.transform);
    }

    static void Characters(LightCharacterPanel panel)
    {
        panel.noxStyle = true;
        panel.panelSprite = Sprite("character choice frame"); panel.normalTile = Sprite("default character button");
        panel.selectedOutline = Sprite("default character button selected"); panel.lockSprite = Sprite("add character icon");
        foreach (Transform child in panel.transform) if (child.GetComponent<CharacterButtonScrpt>() == null) child.gameObject.SetActive(false);
        SetRect(panel.transform, .004f, .165f, .159f, .985f);
        panel.Rebuild();
        foreach (var slot in panel.GetComponentsInChildren<CharacterButtonScrpt>(true))
        {
            slot.gameObject.SetActive(true);
            if (slot.GetComponent<RectMask2D>() == null) slot.gameObject.AddComponent<RectMask2D>();
        }
    }

    static void Phone(LightCustomizePanel panel)
    {
        panel.usePhoneLayout = true;
        var frame = panel.GetComponent<Image>(); frame.sprite = Sprite("phone bg"); frame.color = Color.white; frame.type = Image.Type.Simple; frame.preserveAspect = false;
        SetRect(panel.transform, .572f, .16f, .995f, .99f);
        foreach (Transform child in panel.transform)
            if (child.name.StartsWith("Light Customize Sparkle") || child.name == "Light Wardrobe Divider") child.gameObject.SetActive(false);
        string[] buttons = { "face", "clothes", "hair", "hat", "body", "presets" };
        string[] titles = { "Face", "Clothes", "Hair", "Hats", "Body", "Presets" };
        int[] positions = { 1, 3, 2, 4, 0, 5 };
        var face = panel.categories[0].CategoryParts;
        face.Remove(ChildrenParts.Body);
        foreach (var part in new[] { ChildrenParts.Blush, ChildrenParts.Nose }) if (!face.Contains(part)) face.Add(part);
        var body = panel.categories[4].CategoryParts;
        if (!body.Contains(ChildrenParts.Body)) body.Insert(0, ChildrenParts.Body);
        for (int i = 0; i < panel.categories.Length; i++)
        {
            var category = panel.categories[i];
            var serialized = new SerializedObject(category);
            var text = serialized.FindProperty("mytext").objectReferenceValue as Text;
            if (text != null) text.text = titles[i];
            int pos = positions[i]; float x = .115f + (pos % 3) * .274f, top = pos < 3 ? .84f : .475f;
            SetRect(category.transform, x, top - .205f, x + .222f, top);
            panel.categoryImages[i].sprite = Sprite(buttons[i] + " button"); panel.categoryImages[i].type = Image.Type.Simple; panel.categoryImages[i].preserveAspect = true;
            panel.categoryIcons[i].gameObject.SetActive(false); panel.categoryLabels[i].gameObject.SetActive(false); panel.categoryBadges[i].SetActive(false);
            Widget(category.transform, "Nox Category Caption", Sprite(titles[i]), -.03f, -.31f, 1.03f, -.09f);
            category.gameObject.SetActive(true);
        }
        panel.normalCard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/UI/LightTheme/button.png");
        panel.selectedCard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/UI/LightTheme/button-selected.png");
        SetRect(panel.previousButton.transform, .13f, .265f, .24f, .325f);
        SetRect(panel.nextButton.transform, .76f, .265f, .87f, .325f);
        panel.previousButton.GetComponent<Image>().sprite = Sprite("back button"); panel.nextButton.GetComponent<Image>().sprite = Sprite("next button");
        foreach (var button in new[] { panel.previousButton, panel.nextButton }) { button.GetComponent<Image>().color = Color.white; button.GetComponent<Image>().preserveAspect = true; }
        SetRect(panel.colorButton.transform, .12f, .15f, .88f, .235f);
        SetRect(panel.clearButton.transform, .865f, .84f, .925f, .89f);
        SetRect(panel.colorHost, .11f, .265f, .89f, .89f);
        for (int i = 0; i < panel.pageDots.Length; i++) SetRect(panel.pageDots[i].transform, .43f + i * .065f, .28f, .45f + i * .065f, .296f);
        var heading = panel.transform.Find("Light Theme Heading").GetComponent<Text>();
        SetRect(heading.transform, .16f, .845f, .84f, .91f); heading.fontSize = 32; heading.color = Ink;
        var home = Widget(panel.transform, "Nox Phone Home", Sprite("home"), .45f, .07f, .55f, .125f, true);
        var navigation = panel.GetComponent<NoxPhoneNavigation>(); if (navigation == null) navigation = panel.gameObject.AddComponent<NoxPhoneNavigation>();
        navigation.customize = panel; navigation.homeButton = home.GetComponent<Button>(); navigation.heading = heading;
        navigation.pageElements = panel.wardrobeElements.Concat(new[] { panel.colorButton.gameObject, panel.clearButton.gameObject }).Where(g => g != null).Distinct().ToArray();
        navigation.InitializeForPreview();
        EditorUtility.SetDirty(panel); foreach (var category in panel.categories) EditorUtility.SetDirty(category);
    }

    static void Navigation(GameObject root, Transform scope = null)
    {
        if (root == null) return;
        string[] methods = { "SeeViews", "AnimationPanel", "ChooseBackGroundP", "ShowSettings" };
        string[] sprites = { "view button", "studio button", "background button", "settings button" };
        foreach (var button in (scope != null ? scope : root.transform).GetComponentsInChildren<Button>(true))
        {
            if (button.name.StartsWith("Nox Nav ")) continue;
            if (!Enumerable.Range(0, button.onClick.GetPersistentEventCount()).Any(i => methods.Contains(button.onClick.GetPersistentMethodName(i)))) continue;
            if (button.gameObject == root) button.enabled = false;
            else button.gameObject.SetActive(false);
        }
        foreach (var layout in root.GetComponents<LayoutGroup>()) layout.enabled = false;
        SetRect(root.transform, .002f, .006f, .998f, .146f);
        var background = root.GetComponent<Image>(); if (background != null) background.enabled = false;
        foreach (Transform child in root.transform) if (!child.name.StartsWith("Nox Nav ")) child.gameObject.SetActive(false);
        var controls = new Button[4];
        string[] names = { "View", "Studio", "Background", "Settings" };
        for (int i = 0; i < controls.Length; i++)
        {
            var image = Widget(root.transform, "Nox Nav " + names[i], Sprite(sprites[i]), i * .25f + .001f, .01f, (i + 1) * .25f - .001f, .99f, true);
            image.preserveAspect = false; image.gameObject.SetActive(true); controls[i] = image.GetComponent<Button>();
        }
        var navigation = root.GetComponent<NoxNavigationBar>(); if (navigation == null) navigation = root.AddComponent<NoxNavigationBar>();
        navigation.view = controls[0]; navigation.studio = controls[1]; navigation.background = controls[2]; navigation.settings = controls[3];
    }

    static void Studio(GameObject root)
    {
        if (root == null) return;
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            if (!Enumerable.Range(0, button.onClick.GetPersistentEventCount()).Any(i => button.onClick.GetPersistentMethodName(i) == "SelectPlayerByIndex")) continue;
            var image = button.GetComponent<Image>();
            image.sprite = Sprite("default character button"); image.type = Image.Type.Simple; image.color = Color.white;
        }
    }

    static void Gallery(GameObject root)
    {
        if (root == null) return;
        var panel = root.GetComponent<LightBackgroundPanel>(); if (panel == null) return;
        var rect = (RectTransform)root.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(900, 1000);
        var grid = root.transform.Find("Grid");
        if (grid != null) SetRect(grid, .10f, .22f, .90f, .76f);
        var header = root.transform.Find("Panel");
        if (header != null) SetRect(header, .10f, .78f, .90f, .89f);
        var footer = root.transform.Find("Down");
        if (footer != null) SetRect(footer, .10f, .08f, .90f, .18f);
        var paths = Directory.GetFiles(Kit + "gacha nox backgrounds", "*.png").OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray();
        for (int i = 0; i < panel.items.Length && i < paths.Length; i++)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(paths[i].Replace('\\', '/'));
            panel.items[i].backgroundSprite = sprite;
            panel.items[i].i = i;
            panel.items[i].gameObject.SetActive(true);
            EditorUtility.SetDirty(panel.items[i]);
            var preview = panel.items[i].transform.Find("Light Background Preview"); if (preview != null) preview.GetComponent<Image>().sprite = sprite;
        }
        foreach (var item in panel.items.Skip(paths.Length)) item.gameObject.SetActive(false);
        panel.items = panel.items.Take(paths.Length).ToArray();
        panel.cards = panel.cards.Take(panel.items.Length).ToArray();
        panel.badges = panel.badges.Take(panel.items.Length).ToArray();
        panel.Refresh();
        EditorUtility.SetDirty(panel);
        var frame = root.GetComponent<Image>(); if (frame != null) { frame.sprite = Sprite("phone bg"); frame.type = Image.Type.Simple; frame.color = Color.white; }
    }
}
