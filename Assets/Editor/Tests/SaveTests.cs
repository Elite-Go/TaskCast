using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SaveTests
{
    GameData data;
    SaveData save;
    string dir, path;

    [SetUp]
    public void SetUp()
    {
        data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/GameData.asset");
        save = SaveData.New(data);
        dir = Path.Combine(Path.GetTempPath(), "taskcast-" + Guid.NewGuid());
        Directory.CreateDirectory(dir);
        path = Path.Combine(dir, "save.json");
    }

    [TearDown]
    public void TearDown() => Directory.Delete(dir, true);

    Catch Fish(string id, int quality = 0) => new() { fish = id, cm = 10, quality = quality };

    [Test]
    public void 코인이_부족하면_아무것도_바뀌지_않는다()
    {
        save.coins = 29;
        Assert.IsFalse(save.UpgradeDamage(data));
        Assert.IsFalse(save.UpgradeReel(data));
        Assert.IsFalse(save.UpgradeSight(data));
        Assert.IsFalse(save.BuyRod(data.rods[1]));
        Assert.IsFalse(save.UpgradeBucket(data));
        Assert.AreEqual(29, save.coins);
        Assert.AreEqual(0, save.damage);
        save.coins = 30;
        Assert.IsTrue(save.UpgradeDamage(data));
        Assert.AreEqual(0, save.coins);
        Assert.AreEqual(1, save.damage);
    }

    [Test]
    public void 전부_사면_더_살_수_없고_합계가_계획과_같다()
    {
        save.coins = 1_000_000;
        while (save.UpgradeDamage(data)) { }
        while (save.UpgradeReel(data)) { }
        while (save.UpgradeSight(data)) { }
        Assert.AreEqual(12640 + 6130 + 7060, 1_000_000 - save.coins);
        int before = save.coins;
        foreach (var r in data.rods) save.BuyRod(r);
        while (save.UpgradeBucket(data)) { }
        Assert.AreEqual(6000, before - save.coins);
        Assert.IsFalse(save.BuyRod(data.rods[1]));
        Assert.AreEqual(30, data.bucketSize[save.bucket]);
    }

    [Test]
    public void 판매가는_시안과_같다()
    {
        Assert.AreEqual(163, SaveData.Price(data, Fish("salmon", 1)));
        Assert.AreEqual(832, SaveData.Price(data, Fish("goldkoi", 2)));
    }

    [Test]
    public void 양동이가_가득_차면_보관은_막히고_판매는_된다()
    {
        for (int i = 0; i < 6; i++)
        {
            save.Land(Fish("minnow"), DateTime.Today);
            Assert.IsTrue(save.KeepPending(data));
        }
        save.Land(Fish("minnow"), DateTime.Today);
        Assert.IsFalse(save.KeepPending(data));
        Assert.IsTrue(save.HasPending);
        save.SellPending(data);
        Assert.AreEqual(6, save.coins);
        Assert.IsFalse(save.HasPending);
        save.coins = 150;
        Assert.IsTrue(save.UpgradeBucket(data));
        Assert.IsTrue(save.HasRoom(data));
    }

    [Test]
    public void 도감은_최대_크기와_첫_기록을_남긴다()
    {
        save.Land(new Catch { fish = "carp", cm = 50 }, new DateTime(2026, 12, 28));
        save.Land(new Catch { fish = "carp", cm = 40 }, new DateTime(2027, 1, 1));
        var e = save.dex.Single();
        Assert.AreEqual((50f, 2, "26.12.28"), (e.maxCm, e.count, e.first));
    }

    [Test]
    public void 저장하고_다시_읽는다()
    {
        save.coins = 77;
        save.Land(Fish("eel", 2), DateTime.Today);
        save.Write(path);
        var s = SaveData.Load(path, data);
        Assert.AreEqual(77, s.coins);
        Assert.AreEqual("eel", s.pending.fish);
        Assert.AreEqual(Phase.Caught, new Fishing(data, s, () => 0, 0).phase);
    }

    [TestCase("")]
    [TestCase("{\"coins\": 5")]
    [TestCase("{}")]
    [TestCase("\0\0\0\0")]
    public void 손상된_파일은_직전_저장으로_복구한다(string broken)
    {
        save.coins = 10;
        save.Write(path);
        save.coins = 20;
        save.Write(path);
        File.WriteAllText(path, broken);
        Assert.AreEqual(10, SaveData.Load(path, data).coins);
        Assert.AreEqual(broken, File.ReadAllText(path + ".corrupt"));
        File.WriteAllText(path + ".bak", broken);
        Assert.AreEqual(0, SaveData.Load(path, data).coins);
    }

    [TestCase("", 2)]
    [TestCase(",\"volume\":0", 0)]
    [TestCase(",\"volume\":9", 3)]
    public void 소리_크기가_없던_저장은_기본값으로_열린다(string field, int expected)
    {
        File.WriteAllText(path, "{\"version\":1,\"coins\":5" + field + "}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((5, expected), (s.coins, s.volume));
    }

    [TestCase(5, Daylight.Night)]
    [TestCase(6, Daylight.Day)]
    [TestCase(16, Daylight.Day)]
    [TestCase(17, Daylight.Dusk)]
    [TestCase(18, Daylight.Dusk)]
    [TestCase(19, Daylight.Night)]
    [TestCase(0, Daylight.Night)]
    public void 시간대는_정각에_바뀐다(int hour, Daylight expected) => Assert.AreEqual(expected, DaylightClock.At(hour));

    [Test]
    public void 범위를_벗어난_값은_바로잡는다()
    {
        File.WriteAllText(path, "{\"version\":1,\"coins\":-5,\"damage\":99,\"reel\":-1,\"scale\":9,\"rod\":\"x\",\"bucket\":9,"
            + "\"kept\":[{\"fish\":\"nope\"},{\"fish\":\"carp\",\"quality\":9}]}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((0, 9, 0, "rod_0", 5), (s.coins, s.damage, s.reel, s.rod, s.bucket));
        Assert.AreEqual(3, s.scale);
        Assert.AreEqual(1, s.kept.Count);
        Assert.AreEqual(2, s.kept[0].quality);
    }

    [Test]
    public void 수조가_있던_저장의_물고기는_모두_양동이로_옮긴다()
    {
        string fish = string.Join(",", Enumerable.Repeat("{\"fish\":\"carp\",\"tank\":1,\"shown\":true}", 13));
        File.WriteAllText(path, "{\"version\":1,\"coins\":7,\"tanks\":[1,0],\"props\":[\"arch\"],\"kept\":[" + fish + "]}");
        var s = SaveData.Load(path, data);
        Assert.AreEqual((13, 15, 7), (s.kept.Count, data.bucketSize[s.bucket], s.coins));
    }
}

/// 인스펙터의 칸을 비워 두면 재생 중에야 드러나므로 미리 찾는다.
public class SlotTests
{
    [Test]
    public void 모든_그림은_아틀라스_하나에만_들어간다()
    {
        T[] All<T>(string type) where T : UnityEngine.Object => AssetDatabase.FindAssets("t:" + type, new[] { "Assets/Art" })
            .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
        var atlases = All<UnityEngine.U2D.SpriteAtlas>("SpriteAtlas");
        foreach (var s in All<Sprite>("Sprite")) Assert.AreEqual(1, atlases.Count(a => a.CanBindTo(s)), s.name);
    }

    [Test]
    public void 그림과_소리_칸이_비어_있지_않다()
    {
        var data = AssetDatabase.LoadAssetAtPath<GameData>("Assets/GameData.asset");
        foreach (var f in data.fish) Assert.IsTrue(f.sprite && f.big, f.name);
        foreach (var r in data.rods) Assert.IsTrue(r.sprite && r.pulled && r.icon, r.name);

        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenPreviewScene("Assets/Scenes/SampleScene.unity");
        try
        {
            foreach (var part in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)))
            {
                Assert.IsNotNull(part, "스크립트를 찾을 수 없는 컴포넌트");
                if (part is not (Game or Popup or Popups or CatchCard or Window or SceneLight or Flipbook)) continue;
                var p = new SerializedObject(part).GetIterator();
                while (p.NextVisible(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference)
                        Assert.IsTrue(p.objectReferenceValue, $"{part.name}의 {p.displayName}");
            }
            // 조명을 받는 그림에는 모두 노멀맵이 붙어 있어야 한다
            foreach (var s in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true)))
                if (s.sharedMaterial.shader.name.Contains("Sprite-Lit"))
                    Assert.AreEqual(1, s.sprite.GetSecondaryTextureCount(), s.sprite.name + "의 노멀맵");
        }
        finally { UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene); }
    }
}
