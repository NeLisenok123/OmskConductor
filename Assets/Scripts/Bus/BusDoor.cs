using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BusDoor : MonoBehaviour
{
    public enum DoorMode { Enter, Exit }
    public DoorMode mode;

    [Header("Teleport")]
    public Transform teleportTarget;
    public Image fadeImage;       
    public float fadeDuration = 0.5f;

    [Header("Task")]
    public int taskToCompleteOnUse;   

    public void TryUse()
    {
        if (TaskManager.Instance == null) return;

        if (mode == DoorMode.Enter && TaskManager.Instance.currentTaskIndex != 1) 
            return;

        if (mode == DoorMode.Exit && TaskManager.Instance.currentTaskIndex < 4) 
            return;

        StartCoroutine(UseDoor());
    }

    private IEnumerator UseDoor()
    {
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

        if (teleportTarget != null && PlayerRoot.Instance != null)
            PlayerRoot.Instance.Teleport(teleportTarget.position, teleportTarget.rotation);

        if (TaskManager.Instance != null && taskToCompleteOnUse >= 0)
            TaskManager.Instance.CompleteTask(taskToCompleteOnUse);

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