// // using UnityEngine;
// // using System.Collections.Generic;

// // public class GameManager : MonoBehaviour
// // {
// //     public static GameManager Instance { get; private set; }

// //     [Header("Counters")]
// //     public int softErrors = 0;
// //     public int hardErrors = 0;
// //     public int currentIndex = 0;

// //     [Header("Passengers")]
// //     public List<Passenger> passengers = new List<Passenger>();

// //     private void Awake()
// //     {
// //         if (Instance != null && Instance != this) { Destroy(gameObject); return; }
// //         Instance = this;
// //     }

// //     public PassengerScreen passengerScreen; // протяни в инспекторе

// //     public void OpenPassenger(Passenger p)
// //     {
// //         Debug.Log($"Открыт пассажир: {p.passengerName}");
// //         if (passengerScreen != null)
// //             passengerScreen.Show(p);
// //         else
// //             Debug.LogError("passengerScreen не протянут в инспекторе GameManager!");
// //     }

// //     public void OnActionChosen(string action, Passenger p)
// //     {
// //         if (action == p.correctAction)
// //         {
// //             Debug.Log("Верно");
// //         }
// //         else
// //         {
// //             Debug.Log("Ошибка: " + p.errorType);
// //             if (p.errorType == "soft") softErrors++;
// //             else hardErrors++;
// //         }
// //         currentIndex++;
// //         if (currentIndex >= passengers.Count) EndShift();
// //     }

// //     private void EndShift()
// //     {
// //         Debug.Log($"Финал. soft={softErrors}, hard={hardErrors}");
// //     }
// // }


// using UnityEngine;
// using System.Collections.Generic;

// public class GameManager : MonoBehaviour
// {
//     public static GameManager Instance { get; private set; }

//     [Header("Counters")]
//     public int softErrors = 0;
//     public int hardErrors = 0;
//     public int currentIndex = 0;

//     [Header("Passengers")]
//     public List<Passenger> passengers = new List<Passenger>();

//     [Header("Refs")]
//     public PassengerScreen passengerScreen;

//     public enum EndingType { Good, Neutral, Bad }
//     public EndingType lastEnding;

//     private void Awake()
//     {
//         if (Instance != null && Instance != this) { Destroy(gameObject); return; }
//         Instance = this;
//     }

//     public void OpenPassenger(Passenger p)
//     {
//         if (passengerScreen != null)
//             passengerScreen.Show(p);
//         else
//             Debug.LogError("passengerScreen не протянут в инспекторе GameManager!");
//     }

//     public void OnActionChosen(string action, Passenger p)
//     {
//         if (action == p.correctAction)
//         {
//             Debug.Log("Верно");
//         }
//         else
//         {
//             Debug.Log("Ошибка: " + p.errorType);
//             if (p.errorType == "soft") softErrors++;
//             else hardErrors++;
//         }

//         currentIndex++;
//         if (currentIndex >= passengers.Count) EndShift();
//     }

//     private void EndShift()
//     {
//         int totalErrors = softErrors + hardErrors;
//         int total = passengers.Count;

//         if (totalErrors == 0) lastEnding = EndingType.Good;
//         else if (totalErrors >= total) lastEnding = EndingType.Bad;
//         else lastEnding = EndingType.Neutral;

//         Debug.Log($"Финал. soft={softErrors}, hard={hardErrors}, ending={lastEnding}");
//         // сюда потом повесишь показ экрана концовки по lastEnding
//     }
// }



using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int GetTotalPassengers() { return passengers.Count; }
    public int GetCorrectCount() { return passengers.Count - errors; }
    public int GetErrors() { return errors; }

    [Header("Counters")]
    public int errors = 0;
    public int currentIndex = 0;

    [Header("Passengers")]
    public List<Passenger> passengers = new List<Passenger>();

    [Header("Refs")]
    public PassengerScreen passengerScreen;

    public enum EndingType { Good, Neutral, Bad }
    public EndingType lastEnding;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void OpenPassenger(Passenger p)
    {
        if (passengerScreen != null) passengerScreen.Show(p);
        else Debug.LogError("passengerScreen не протянут!");
    }

    public void OnActionChosen(string action, Passenger p)
    {
        if (action != p.correctAction)
        {
            errors++;
            Debug.Log($"Ошибка у {p.passengerName}. Всего: {errors}");
        }
        else
        {
            Debug.Log($"Верно: {p.passengerName}");
        }

        currentIndex++;
        TaskManager.Instance?.OnPassengerChecked(currentIndex, passengers.Count);

        // ВКЛЮЧАЕМ ВТОРУЮ ДВЕРЬ, КОГДА ВСЕ ПРОВЕРЕНЫ
        if (currentIndex >= passengers.Count)
        {
            BusController bus = FindAnyObjectByType<BusController>();
            if (bus != null)
            {
                bus.EnableExitDoor(); // Включаем дверь
                Debug.Log("Все пассажиры проверены! Дверь выхода активирована.");
            }
        }
    }

    public void EndShiftPublic()
    {
        int total = passengers.Count;
        if (errors == 0) lastEnding = EndingType.Good;
        else if (errors >= total) lastEnding = EndingType.Bad;
        else lastEnding = EndingType.Neutral;

        Debug.Log($"Финал: errors={errors}/{total}, ending={lastEnding}");
    }
}