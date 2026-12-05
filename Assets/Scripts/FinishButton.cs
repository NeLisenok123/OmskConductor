using UnityEngine;

public class FinishButton : MonoBehaviour
{
    public void TryFinish()
    {
        Debug.Log("Кнопка финиша нажата");
        
        if (TaskManager.Instance == null) return;
        
        // Разрешаем нажать, только если игрок уже вышел из автобуса (индекс задачи >= 3)
        if (TaskManager.Instance.currentTaskIndex < 3)
        {
            Debug.Log("Рано завершать, сначала выйди из автобуса!");
            return; 
        }

        // Принудительно закрываем задачу "Завершить смену", если она есть
        TaskManager.Instance.CompleteTask(4);
        
        // Вызываем концовку
        GameManager.Instance.EndShiftPublic();
        UIManager.Instance.ShowEnding();
    }
}