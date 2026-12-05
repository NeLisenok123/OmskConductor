// using UnityEngine;
// using TMPro;

// public class EndingScreen : MonoBehaviour
// {
//     public TMP_Text endingTitleText;
//     public TMP_Text endingDescriptionText;

//     private void OnEnable()
//     {
//         if (GameManager.Instance == null) return;

//         switch (GameManager.Instance.lastEnding)
//         {
//             case GameManager.EndingType.Good:
//                 endingTitleText.text = "Идеальная работа";
//                 endingDescriptionText.text = "Вы не совершили ни одной ошибки. Начальство вами довольно! Все виновники были наказаны, а честные пассажиры остались нетронуты!";
//                 // Можно поменять цвет: endingTitleText.color = Color.green;
//                 break;

//             case GameManager.EndingType.Neutral:
//                 endingTitleText.text = "Смена окончена";
//                 endingDescriptionText.text = "Вы допустили пару ошибок, но план выполнен. Никто не идеален и вы не исключение (но в следующий раз старайтесь лучше)";
//                 break;

//             case GameManager.EndingType.Bad:
//                 endingTitleText.text = "Не пытайся покинуть Омск";
//                 endingDescriptionText.text = "Слишком много ошибок. Вас вышвырнули из омского автобуса с позором. У вас нет работы, не денег и вы никогда не накопите денег, чтобы сбежать из Омска";
//                 // Можно поменять цвет: endingTitleText.color = Color.red;
//                 break;
//         }
//     }
// }

using UnityEngine;
using TMPro;

public class EndingScreen : MonoBehaviour
{
    public TMP_Text endingTitleText;
    public TMP_Text endingDescriptionText;
    public TMP_Text statsText; // Сюда выведем статистику

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;

        int total = GameManager.Instance.GetTotalPassengers();
        int correct = GameManager.Instance.GetCorrectCount();
        int errors = GameManager.Instance.GetErrors();

        // 1. Вывод заголовка и описания
        switch (GameManager.Instance.lastEnding)
        {
            case GameManager.EndingType.Good:
                endingTitleText.text = "Идеальная смена";
                endingDescriptionText.text = "Вы не совершили ни одной ошибки. Начальство вами довольно!";
                break;
            case GameManager.EndingType.Neutral:
                endingTitleText.text = "Смена окончена";
                endingDescriptionText.text = "Вы допустили пару ошибок, но план выполнен.";
                break;
            case GameManager.EndingType.Bad:
                endingTitleText.text = "Вы уволены";
                endingDescriptionText.text = "Слишком много ошибок. Вас вышвырнули из маршрутки с позором.";
                break;
        }

        // 2. Вывод статистики
        if (statsText != null)
        {
            statsText.text = $"--- СТАТИСТИКА ---\n" +
                             $"Всего проверено: {total}\n" +
                             $"Правильных решений: {correct}\n" +
                             $"Ошибок: {errors}\n";
        }
    }
}