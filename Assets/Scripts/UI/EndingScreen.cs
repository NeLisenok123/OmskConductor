using UnityEngine;
using TMPro;

public class EndingScreen : MonoBehaviour
{
    public TMP_Text endingTitleText;
    public TMP_Text endingDescriptionText;
    public TMP_Text statsText; 

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;

        int total = GameManager.Instance.GetTotalPassengers();
        int correct = GameManager.Instance.GetCorrectCount();
        int errors = GameManager.Instance.GetErrors();

        switch (GameManager.Instance.lastEnding)
        {
            case GameManager.EndingType.Good:
                endingTitleText.text = "Концовка: Идеальная смена";
                endingDescriptionText.text = "Вы не совершили ни одной ошибки. Начальство вами довольно! Вы прирожденный контроллер.";
                break;
            case GameManager.EndingType.Neutral:
                endingTitleText.text = "Концовка: Еще один день позади";
                endingDescriptionText.text = "Вы допустили пару ошибок, но план выполнен. Работа есть работа, никто не идеален. Хотя, стать идеальным у вас шанс еще есть)";
                break;
            case GameManager.EndingType.Bad:
                endingTitleText.text = "Концовка: Вы никогда не покините Омск";
                endingDescriptionText.text = "Вы ошиблись во всем, в чем только могли (и делали это намеренно). Вы уволены с позором, теперь у вас нет работы, нет денег и вы не сможете выбраться из Омска.";
                break;
        }

        if (statsText != null)
        {
            statsText.text = $"--- СТАТИСТИКА ---\n" +
                             $"Всего проверено: {total}\n" +
                             $"Правильных решений: {correct}\n" +
                             $"Ошибок: {errors}\n";
        }
    }
}