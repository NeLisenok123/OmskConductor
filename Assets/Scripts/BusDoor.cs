// using UnityEngine;
// using UnityEngine.InputSystem;
// using UnityEngine.UI;
// using System.Collections;

// public class BusDoor : MonoBehaviour
// {
//     public enum DoorMode { Enter, Exit }
//     public DoorMode mode;

//     [Header("Teleport")]
//     public Transform teleportTarget;
//     public Image fadeImage;       // чёрный Image на Canvas (Overlay!)
//     public float fadeDuration = 0.5f;

//     [Header("Task")]
//     public int taskToCompleteOnUse;   // 0 для Enter, 3 для Exit

//     public void TryUse()
//     {
//         if (mode == DoorMode.Exit && !IsExitAllowed()) return;
//         StartCoroutine(UseDoor());
//     }

//     private bool IsExitAllowed()
//     {
//         return TaskManager.Instance != null && TaskManager.Instance.currentTaskIndex >= 3;
//     }

//     private IEnumerator UseDoor()
//     {
//         if (fadeImage != null)
//         {
//             fadeImage.gameObject.SetActive(true);
//             float t = 0f;
//             while (t < fadeDuration)
//             {
//                 t += Time.deltaTime;
//                 var c = fadeImage.color;
//                 c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
//                 fadeImage.color = c;
//                 yield return null;
//             }
//         }

//         if (teleportTarget != null && PlayerRoot.Instance != null)
//             PlayerRoot.Instance.Teleport(teleportTarget.position, teleportTarget.rotation);

//         if (TaskManager.Instance != null)
//             TaskManager.Instance.CompleteTask(taskToCompleteOnUse);

//         if (fadeImage != null)
//         {
//             float t = 0f;
//             while (t < fadeDuration)
//             {
//                 t += Time.deltaTime;
//                 var c = fadeImage.color;
//                 c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
//                 fadeImage.color = c;
//                 yield return null;
//             }
//             fadeImage.gameObject.SetActive(false);
//         }
//     }
// }



using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BusDoor : MonoBehaviour
{
    public enum DoorMode { Enter, Exit }
    public DoorMode mode;

    [Header("Teleport")]
    public Transform teleportTarget;
    public Image fadeImage;       // чёрный Image на Canvas (Overlay!)
    public float fadeDuration = 0.5f;

    [Header("Task")]
    public int taskToCompleteOnUse;   // 1 для Enter, 4 для Exit

    public void TryUse()
    {
        if (TaskManager.Instance == null) return;

        // Проверка для ВХОДА: сработает только когда текущая задача - "Сесть в автобус" (индекс 1)
        if (mode == DoorMode.Enter && TaskManager.Instance.currentTaskIndex != 1) 
            return;

        // Проверка для ВЫХОДА: сработает только когда текущая задача - "Выйти из автобуса" (индекс 4)
        if (mode == DoorMode.Exit && TaskManager.Instance.currentTaskIndex < 4) 
            return;

        StartCoroutine(UseDoor());
    }

    private IEnumerator UseDoor()
    {
        // 1. Плавно затемняем
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
                fadeImage.color = c;
                yield return null;
            }
        }

        // 2. Телепортируем
        if (teleportTarget != null && PlayerRoot.Instance != null)
            PlayerRoot.Instance.Teleport(teleportTarget.position, teleportTarget.rotation);

        // 3. Выполняем задачу
        if (TaskManager.Instance != null && taskToCompleteOnUse >= 0)
            TaskManager.Instance.CompleteTask(taskToCompleteOnUse);

        // 4. Плавно убираем затемнение
        if (fadeImage != null)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
                fadeImage.color = c;
                yield return null;
            }
            fadeImage.gameObject.SetActive(false);
        }
    }
}