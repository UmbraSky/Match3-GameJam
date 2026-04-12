using UnityEngine;

[CreateAssetMenu(menuName = "Match-3/Item")]
public sealed class Item : ScriptableObject
{
    public int value; 
    public Sprite sprite;
    public EmotionType type;

    public bool IsNeutral => type == EmotionType.Calm;
    
}
