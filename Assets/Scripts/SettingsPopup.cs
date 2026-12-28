using System;
using UnityEngine;

public class SettingsPopup : Popup
{
    [Tooltip("x1, x2, x3")] [SerializeField] LabelButton[] scales;
    [Tooltip("끔, 1, 2, 3")] [SerializeField] LabelButton[] volumes;
    [SerializeField] LabelButton quit;

    public override void Setup(Game game, Action closed)
    {
        base.Setup(game, closed);
        for (int i = 0; i < scales.Length; i++)
        {
            int scale = i + 1;
            scales[i].OnClick(() => game.SetScale(scale));
        }
        for (int i = 0; i < volumes.Length; i++)
        {
            int volume = i;
            volumes[i].OnClick(() => game.SetVolume(volume));
        }
        quit.OnClick(game.Quit);
    }

    public override void Refresh()
    {
        for (int i = 0; i < scales.Length; i++)
            scales[i].Show(scales[i].label.text, i + 1 == game.Scale ? LabelButton.State.Selected : game.Fits(i + 1) ? LabelButton.State.Normal : LabelButton.State.Disabled);
        for (int i = 0; i < volumes.Length; i++)
            volumes[i].Show(volumes[i].label.text, i == Save.volume ? LabelButton.State.Selected : LabelButton.State.Normal);
    }
}
