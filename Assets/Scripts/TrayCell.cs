using UnityEngine;
using UnityEngine.UI;

/// 아쿠아리움 아래쪽의 소품 한 칸.
public class TrayCell : MonoBehaviour
{
    [SerializeField] Image icon;
    [Tooltip("이미 수조에 놓은 소품의 색")] [SerializeField] Color used;

    public void Show(Sprite sprite, bool placed)
    {
        Ui.Put(icon, sprite);
        icon.color = placed ? used : Color.white;
    }
}
