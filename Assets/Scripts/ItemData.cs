using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Case History/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [TextArea] [SerializeField] private string description;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public string Description => description;
}