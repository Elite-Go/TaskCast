using UnityEngine;

/// 월드를 옮기면 낚시터의 땅, 물, 풀을 그 월드의 그림으로 바꾼다. 그림은 WorldData에 있다.
public class WorldView : MonoBehaviour, IGameView
{
    [SerializeField] SpriteRenderer ground, waterBack, waterFront;
    [SerializeField] Flipbook surface, weeds, reeds;

    public void Bind(Session session)
    {
        session.Changed += () => Show(session.World);
        Show(session.World);
    }

    public void Show(WorldData world)
    {
        if (ground.sprite == world.ground) return;
        ground.sprite = world.ground;
        waterBack.sprite = world.waterBack;
        waterFront.sprite = world.waterFront;
        surface.Play(world.surface);
        weeds.Play(world.weeds);
        reeds.Play(world.reeds);
    }
}
