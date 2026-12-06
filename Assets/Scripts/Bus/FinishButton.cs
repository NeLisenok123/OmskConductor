using UnityEngine;

public class FinishButton : MonoBehaviour
{
    public void TryFinish()
    {
        Debug.Log("Кнопка финиша нажата");
        
        if (TaskManager.Instance == null) return;
        
        if (TaskManager.Instance.currentTaskIndex < 3)
        {
            Debug.Log("Рано завершать, сначала выйди из автобуса!");
            return; 
        }

        TaskManager.Instance.CompleteTask(4);
        
        GameManager.Instance.EndShiftPublic();
        UIManager.Instance.ShowEnding();
    }
}