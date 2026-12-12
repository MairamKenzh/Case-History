using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Case History/Dialogue")]
public class DialogueData : ScriptableObject
{
    [System.Serializable]
    public class Line
    {
        public string speaker;
        public Sprite portrait;
        [TextArea(2, 5)] public string text;
    }

    [SerializeField] private Line[] lines;

    public Line[] Lines => lines;
}