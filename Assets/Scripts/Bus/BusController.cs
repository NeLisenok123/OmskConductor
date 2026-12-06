using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BusController : MonoBehaviour
{
    [Header("Movement")]
    public Transform startPoint;    
    public Transform endPoint;      
    public float moveSpeed = 5f;
    public float arrivalDelay = 1f; 

    [Header("Teleport on Arrival")]
    public Transform playerSeatPoint; 
    public Image fadeImage;           

    [Header("Doors")]
    public GameObject doorEnter;    
    public GameObject doorExit;     

    private void Start()
    {
        if (startPoint != null)
            transform.position = startPoint.position;

        if (doorEnter != null) doorEnter.SetActive(false);
        if (doorExit != null) doorExit.SetActive(false);
        
    }

    public void StartBus()
    {
        StartCoroutine(DriveRoutine());
    }

    private IEnumerator DriveRoutine()
    {
        // Едем
        while (Vector3.Distance(transform.position, endPoint.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, endPoint.position, moveSpeed * Time.deltaTime);
            yield return null;
        }

        // Доехали
        yield return new WaitForSeconds(arrivalDelay);

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopCity();

        yield return StartCoroutine(TeleportPlayerInside());

        if (doorEnter != null) doorEnter.SetActive(true); 
        
        if (TaskManager.Instance != null)
            TaskManager.Instance.CompleteTask(0); 
            
        Debug.Log("Автобус приехал! Игрок телепортирован внутрь.");
    }

    private IEnumerator TeleportPlayerInside()
    {
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float t = 0f;
            while (t < 1f) 
            {
                t += Time.deltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(0f, 1f, t);
                fadeImage.color = c;
                yield return null;
            }
        }

        if (playerSeatPoint != null && PlayerRoot.Instance != null)
            PlayerRoot.Instance.Teleport(playerSeatPoint.position, playerSeatPoint.rotation);

        if (fadeImage != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(1f, 0f, t);
                fadeImage.color = c;
                yield return null;
            }
            fadeImage.gameObject.SetActive(false);
        }
    }

    public void EnableExitDoor()
    {
        if (doorExit != null) doorExit.SetActive(true);
    }
}