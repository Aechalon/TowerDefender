using UnityEngine;
using UnityEngine.UI;

public class UIGIScrollBar : MonoBehaviour
{
    public ScrollRect Scroll {  get; private set; }
    public Scrollbar Scrollbar { get; private set; }
    private void Awake()
    {
        Scroll = GetComponentInParent<ScrollRect>();
        Scrollbar = GetComponentInParent<Scrollbar>();
    }
    public void SetScrollBarValue(float step)
    {
        Scrollbar.value = step;
    }

}
