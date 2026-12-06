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
        if (p.isChecked)
        {
            Debug.Log($"{p.passengerName} уже проверен! Повторная проверка невозможна.");
            return; 
        }

        if (passengerScreen != null) passengerScreen.Show(p);
        else Debug.LogError("passengerScreen не протянут!");
    }

    public void OnActionChosen(string action, Passenger p)
    {
        if (p.isChecked) return; 
        
        p.isChecked = true; 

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

        if (currentIndex >= passengers.Count)
        {
            BusController bus = FindAnyObjectByType<BusController>();
            if (bus != null) bus.EnableExitDoor();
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