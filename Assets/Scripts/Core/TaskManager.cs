using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    [System.Serializable]
    public class TaskItem
    {
        public string text;
        [HideInInspector] public bool done;
    }

    public List<TaskItem> tasks = new List<TaskItem>();
    public TMP_Text taskListText;
    public int currentTaskIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        currentTaskIndex = 0;
        RefreshUI();
    }

    public void CompleteTask(int index)
    {
        if (index < 0 || index >= tasks.Count) return;
        if (tasks[index].done) return;
        tasks[index].done = true;

        while (currentTaskIndex < tasks.Count && tasks[currentTaskIndex].done)
            currentTaskIndex++;

        RefreshUI();
    }

    public void OnPassengerChecked(int checkedCount, int total)
    {
        Debug.Log($"OnPassengerChecked: checked={checkedCount}, total={total}, currentTaskIndex={currentTaskIndex}");
        if (checkedCount >= 1 && currentTaskIndex == 1)
        {
            Debug.Log("Закрываю задачу 1");
            CompleteTask(1);
        }
        if (checkedCount >= total && currentTaskIndex == 2)
        {
            Debug.Log("Закрываю задачу 2");
            CompleteTask(2);
        }
    }

    public bool AllDone()
    {
        foreach (var t in tasks) if (!t.done) return false;
        return true;
    }

    private void RefreshUI()
    {
        if (taskListText == null) return;

        if (currentTaskIndex >= tasks.Count)
        {
            taskListText.text = "Все задачи выполнены";
            return;
        }

        taskListText.text = "Задача: " + tasks[currentTaskIndex].text;
    }
}