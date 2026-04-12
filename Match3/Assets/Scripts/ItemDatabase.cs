using UnityEngine;
using System.Linq;

public static class ItemDatabase
{
    public static Item[] Items { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]private static void Initialize() => Items = Resources.LoadAll<Item>(path:"Items/");

    public static Item Get(EmotionType type)
    {
        return Items.First(i => i.type == type);
    }
}
