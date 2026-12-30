using System;
using UnityEngine;
using UnityEngine.UI;

/// 상점의 상품 한 칸.
public class ShopCell : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Text title, detail;
    [SerializeField] LabelButton button;

    public void Show(Sprite picture, string name, string about, string action, bool enabled, Action act)
    {
        Ui.Put(icon, picture);
        title.text = name;
        detail.text = about;
        button.Show(action, enabled);
        button.OnClick(act);
    }
}
