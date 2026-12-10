using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public sealed class NoxPhoneNavigation : MonoBehaviour
{
    public LightCustomizePanel customize;
    public Button homeButton;
    public Text heading;
    public GameObject[] pageElements;
    private bool bound;

    private void Start()
    {
        Bind();
        ShowHome();
    }

    private void OnEnable() { if (bound) ShowHome(); }

    private void Bind()
    {
        if (bound || customize == null || homeButton == null) return;
        bound = true;
        pageElements = customize.wardrobeElements.Concat(new[] { customize.colorButton.gameObject, customize.clearButton.gameObject }).Distinct().ToArray();
        homeButton.onClick.AddListener(ShowHome);
        foreach (var category in customize.categories)
        {
            var selected = category;
            category.GetComponent<Button>().onClick.AddListener(() => ShowChoices(selected));
        }
    }

    public void ShowHome()
    {
        if (customize == null) return;
        if (customize.colorHost.gameObject.activeSelf) customize.OpenColor();
        foreach (var element in pageElements) if (element != null) element.SetActive(false);
        foreach (var category in customize.categories) category.gameObject.SetActive(true);
        if (heading != null) heading.gameObject.SetActive(false);
        SetHomePosition(true);
    }

    public void ShowChoices(BodyParts category)
    {
        if (customize == null || category == null) return;
        foreach (var element in pageElements) if (element != null) element.SetActive(true);
        customize.ShowCategory(category);
        foreach (var item in customize.categories) item.gameObject.SetActive(false);
        if (heading != null) { heading.gameObject.SetActive(true); heading.text = category.CategoryTitle; }
        SetHomePosition(false);
    }

    private void SetHomePosition(bool home)
    {
        var rect = (RectTransform)homeButton.transform;
        rect.anchorMin = new Vector2(.45f, home ? .10f : .06f);
        rect.anchorMax = new Vector2(.55f, home ? .16f : .12f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public void InitializeForPreview() { Bind(); ShowHome(); }
}
