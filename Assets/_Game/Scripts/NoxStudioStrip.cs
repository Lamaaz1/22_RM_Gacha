using UnityEngine;
using UnityEngine.UI;

public sealed class NoxStudioStrip : MonoBehaviour
{
    public Button[] slots;
    public Button previous, next;
    public Sprite tile, outlinedTile;
    private int current;
    private bool bound;
    private void Start() { Initialize(); }
    public void Initialize()
    {
        if (bound) return;
        bound = true;
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            slots[i].onClick.AddListener(() => current = index);
        }
        previous.onClick.AddListener(() => Move(-1));
        next.onClick.AddListener(() => Move(1));
        Refresh();
    }
    private void Move(int direction)
    {
        for (int step = 1; step <= slots.Length; step++)
        {
            int index = (current + direction * step + slots.Length) % slots.Length;
            if (!slots[index].interactable) continue;
            current = index;
            slots[index].onClick.Invoke();
            return;
        }
    }
    private void LateUpdate() { Refresh(); }
    public void Refresh()
    {
        if (slots == null) return;
        foreach (var slot in slots)
        {
            var image = slot.GetComponent<Image>();
            image.sprite = slot.interactable ? outlinedTile : tile;
            image.color = Color.white;
            var cover = slot.transform.Find("Studio Character Lock");
            if (cover != null && cover.GetComponent<Image>() != null)
            {
                var background = cover.GetComponent<Image>();
                background.sprite = tile; background.color = Color.white; background.type = Image.Type.Simple;
            }
        }
    }
}
