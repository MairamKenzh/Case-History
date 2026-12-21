using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DifficultyHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Difficulty level;
    [SerializeField] private GameObject infoBox;
    [SerializeField] private TMP_Text infoTitle;
    [SerializeField] private TMP_Text infoText;

    public void OnPointerEnter(PointerEventData eventData)
    {
        infoTitle.text = GetTitle(level);
        infoText.text = GetInfo(level);
        infoBox.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        infoBox.SetActive(false);
    }

    private void OnDisable()
    {
        if (infoBox != null) infoBox.SetActive(false);
    }

    private string GetTitle(Difficulty d)
    {
        switch (d)
        {
            case Difficulty.Novice: return "Жаңы баштоочу";
            case Difficulty.Detective: return "Детектив";
            default: return "Эксперт";
        }
    }

    private string GetInfo(Difficulty d)
    {
        switch (d)
        {
            case Difficulty.Novice:
                return "◆ Кеңеш ар бир 30 секундда\n◆ Маанилүү буюмдар жаркырайт\n◆ Табышмакты 1 мүнөттөн кийин өткөрүп жиберсе болот";
            case Difficulty.Detective:
                return "◆ Кеңеш ар бир 90 секундда\n◆ Буюмдар жаркырабайт\n◆ Табышмакты 3 мүнөттөн кийин өткөрүп жиберсе болот";
            default:
                return "◆ Кеңеш жок\n◆ Өткөрүп жиберүү жок\nБаары сенин көзүңдө.";
        }
    }
}