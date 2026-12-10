using UnityEngine;
using UnityEngine.UI;

public sealed class NoxNavigationBar : MonoBehaviour
{
    public Button view, studio, background, settings;
    private bool bound;
    private void Start() { Initialize(); }
    public void Initialize()
    {
        if (bound) return;
        bound = true;
        view.onClick.AddListener(() => { if (UiMnager.instance != null) UiMnager.instance.SeeViews(); });
        studio.onClick.AddListener(() => { if (UiMnager.instance != null) UiMnager.instance.AnimationPanel(); });
        background.onClick.AddListener(() => { if (UiMnager.instance != null) UiMnager.instance.ChooseBackGroundP(); });
        settings.onClick.AddListener(() => { if (UiMnager.instance != null) UiMnager.instance.ShowSettings(); });
    }
}
