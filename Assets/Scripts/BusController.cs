// using UnityEngine;
// using System.Collections;

// public class BusController : MonoBehaviour
// {
//     [Header("Movement")]
//     public Transform startPoint;    // Откуда начинает ехать
//     public Transform endPoint;      // Где останавливается
//     public float moveSpeed = 5f;
//     public float arrivalDelay = 1f; // Пауза перед открытием дверей

//     [Header("Doors")]
//     public GameObject doorEnter;    // Объект двери для входа
//     public GameObject doorExit;     // Объект двери для выхода (будет выключена до поры до времени)

//     private void Start()
//     {
//         // Ставим автобус на стартовую точку
//         if (startPoint != null)
//             transform.position = startPoint.position;

//         // Выключаем двери в начале игры
//         if (doorEnter != null) doorEnter.SetActive(false);
//         if (doorExit != null) doorExit.SetActive(false);

//         // Запускаем движение (или можно запускать по событию)
//         StartCoroutine(DriveRoutine());
//     }

//     private IEnumerator DriveRoutine()
//     {
//         // Едем к конечной точке
//         while (Vector3.Distance(transform.position, endPoint.position) > 0.1f)
//         {
//             transform.position = Vector3.MoveTowards(transform.position, endPoint.position, moveSpeed * Time.deltaTime);
//             yield return null;
//         }

//         // Приехали, ждём чуток
//         yield return new WaitForSeconds(arrivalDelay);

//         // Включаем дверь для входа
//         if (doorEnter != null) doorEnter.SetActive(true);
        
//         Debug.Log("Автобус приехал! Дверь входа активна.");
//         if (TaskManager.Instance != null)
//             TaskManager.Instance.CompleteTask(0); // Закрываем "Дождаться автобуса"
//     }

//     // Вызывать этот метод, когда все пассажиры проверены (например, из GameManager)
//     public void EnableExitDoor()
//     {
//         if (doorExit != null) doorExit.SetActive(true);
//         Debug.Log("Проверка окончена, дверь выхода открыта.");
//     }
// }


// using UnityEngine;
// using System.Collections;

// public class BusController : MonoBehaviour
// {
//     [Header("Movement")]
//     public Transform startPoint;    
//     public Transform endPoint;      
//     public float moveSpeed = 5f;
//     public float arrivalDelay = 1f; 

//     [Header("Doors")]
//     public GameObject doorEnter;    
//     public GameObject doorExit;     

//     [Header("Audio")]
//     public AudioSource engineAudio;

//     private void Start()
//     {
//         // Ставим автобус на стартовую точку, но НЕ начинаем ехать
//         if (startPoint != null)
//             transform.position = startPoint.position;

//         if (doorEnter != null) doorEnter.SetActive(false);
//         if (doorExit != null) doorExit.SetActive(false);
        
//         if (engineAudio != null) engineAudio.Stop();
//     }

//     // Этот метод мы вызовем из UIManager
//     public void StartBus()
//     {
//         StartCoroutine(DriveRoutine());
//         if (engineAudio != null) engineAudio.Play();
//     }

//     private IEnumerator DriveRoutine()
//     {
//         while (Vector3.Distance(transform.position, endPoint.position) > 0.1f)
//         {
//             transform.position = Vector3.MoveTowards(transform.position, endPoint.position, moveSpeed * Time.deltaTime);
//             yield return null;
//         }

//         yield return new WaitForSeconds(arrivalDelay);

//         // Автобус приехал:
//         if (engineAudio != null) engineAudio.Stop(); // Глушим мотор
//         if (doorEnter != null) doorEnter.SetActive(true); // Включаем дверь для входа
        
//         if (TaskManager.Instance != null)
//             TaskManager.Instance.CompleteTask(0); // Закрываем задачу "Дождаться автобуса"
            
//         Debug.Log("Автобус приехал!");
//     }

//     public void EnableExitDoor()
//     {
//         if (doorExit != null) doorExit.SetActive(true);
//     }
// }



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
    public Transform playerSeatPoint; // Пустышка внутри автобуса
    public Image fadeImage;           // Черный Image на Canvas

    [Header("Doors")]
    public GameObject doorEnter;    
    public GameObject doorExit;     

    [Header("Audio")]
    public AudioSource engineAudio;

    private void Start()
    {
        if (startPoint != null)
            transform.position = startPoint.position;

        if (doorEnter != null) doorEnter.SetActive(false);
        if (doorExit != null) doorExit.SetActive(false);
        
        if (engineAudio != null) engineAudio.Stop();
    }

    public void StartBus()
    {
        StartCoroutine(DriveRoutine());
        if (engineAudio != null) engineAudio.Play();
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

        if (engineAudio != null) engineAudio.Stop(); 

        // --- НОВАЯ ЛОГИКА ТЕЛЕПОРТА ПРИ ПОСАДКЕ ---
        yield return StartCoroutine(TeleportPlayerInside());

        // Включаем дверь для входа (если она нужна, но по сути мы уже внутри)
        if (doorEnter != null) doorEnter.SetActive(true); 
        
        if (TaskManager.Instance != null)
            TaskManager.Instance.CompleteTask(0); // Закрываем задачу "Дождаться автобуса"
            
        Debug.Log("Автобус приехал! Игрок телепортирован внутрь.");
    }

    private IEnumerator TeleportPlayerInside()
    {
        // 1. Затемняем
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float t = 0f;
            while (t < 1f) // 1 секунда на затемнение
            {
                t += Time.deltaTime;
                var c = fadeImage.color;
                c.a = Mathf.Lerp(0f, 1f, t);
                fadeImage.color = c;
                yield return null;
            }
        }

        // 2. Перемещаем
        if (playerSeatPoint != null && PlayerRoot.Instance != null)
            PlayerRoot.Instance.Teleport(playerSeatPoint.position, playerSeatPoint.rotation);

        // 3. Убираем затемнение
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