// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class UIManager : MonoBehaviour
// {
//     public static UIManager Instance { get; private set; }

//     [Header("Panels")]
//     public GameObject mainMenuPanel;
//     public GameObject tutorialPanel;
//     public GameObject gameHUDPanel;
//     public GameObject endingPanel;

//     [Header("Player")]
//     public GameObject playerRoot;       // сюда игрока (или контроллер)
//     public MonoBehaviour playerController; // PlayerController

//     private void Awake()
//     {
//         if (Instance != null && Instance != this) { Destroy(gameObject); return; }
//         Instance = this;
//     }

//     private void Start()
//     {
//         ShowMainMenu();
//     }

//     public void ShowMainMenu()
//     {
//         SetPanels(mainMenu: true, tutorial: false, hud: false, ending: false);
//         SetPlayerActive(false);
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void StartGame()
//     {
//         SetPanels(mainMenu: false, tutorial: false, hud: true, ending: false);
//         SetPlayerActive(true);
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;
//     }

//     public void ShowTutorial()
//     {
//         SetPanels(mainMenu: false, tutorial: true, hud: false, ending: false);
//         SetPlayerActive(false);
//     }

//     public void BackToMenuFromTutorial()
//     {
//         ShowMainMenu();
//     }

//     public void ShowEnding()
//     {
//         SetPanels(mainMenu: false, tutorial: false, hud: false, ending: true);
//         SetPlayerActive(false);
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void QuitDemo()
//     {
// #if UNITY_EDITOR
//         UnityEditor.EditorApplication.isPlaying = false;
// #else
//         Application.Quit();
// #endif
//     }

//     private void SetPanels(bool mainMenu, bool tutorial, bool hud, bool ending)
//     {
//         if (this.mainMenuPanel) this.mainMenuPanel.SetActive(mainMenu);
//         if (this.tutorialPanel) this.tutorialPanel.SetActive(tutorial);
//         if (this.gameHUDPanel) this.gameHUDPanel.SetActive(hud);
//         if (this.endingPanel) this.endingPanel.SetActive(ending);
//     }

// private void SetPlayerActive(bool on)
// {
//     // Камеру НЕ выключаем — только контроллер и его движение
//     if (playerController != null) playerController.enabled = on;

//     var cc = playerRoot != null ? playerRoot.GetComponent<CharacterController>() : null;
//     if (cc != null) cc.enabled = on;

//     // Если игрок должен «исчезнуть» из мира в меню — прячем только тело, камеру оставляем
//     // Но если камера — ребёнок playerRoot, а playerRoot выключать нельзя, оставь playerRoot включённым.
// }
// }



// using UnityEngine;

// public class UIManager : MonoBehaviour
// {
//     public static UIManager Instance { get; private set; }

//     [Header("Panels")]
//     public GameObject mainMenuPanel;
//     public GameObject tutorialPanel;
//     public GameObject gameHUDPanel;
//     public GameObject endingPanel;

//     [Header("Player")]
//     public GameObject playerRoot;
//     public MonoBehaviour playerController;   // PlayerController

//     private void Awake()
//     {
//         if (Instance != null && Instance != this) { Destroy(gameObject); return; }
//         Instance = this;
//     }

//     private void Start()
//     {
//         ShowMainMenu();
//     }

//     public void ShowMainMenu()
//     {
//         SetPanels(true, false, false, false);
//         SetPlayerActive(false);
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void StartGame()
//     {
//         SetPanels(false, false, true, false);
//         SetPlayerActive(true);
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;
//     }

//     public void ShowTutorial()
//     {
//         SetPanels(false, true, false, false);
//         SetPlayerActive(false);
//     }

//     public void BackToMenuFromTutorial()
//     {
//         ShowMainMenu();
//     }

//     public void ShowEnding()
//     {
//         SetPanels(false, false, false, true);
//         SetPlayerActive(false);
//         Cursor.lockState = CursorLockMode.None;
//         Cursor.visible = true;
//     }

//     public void QuitDemo()
//     {
// #if UNITY_EDITOR
//         UnityEditor.EditorApplication.isPlaying = false;
// #else
//         Application.Quit();
// #endif
//     }

//     private void SetPanels(bool mainMenu, bool tutorial, bool hud, bool ending)
//     {
//         if (mainMenuPanel) mainMenuPanel.SetActive(mainMenu);
//         if (tutorialPanel) tutorialPanel.SetActive(tutorial);
//         if (gameHUDPanel) gameHUDPanel.SetActive(hud);
//         if (endingPanel) endingPanel.SetActive(ending);
//     }

//     private void SetPlayerActive(bool on)
//     {
//         // Камеру не трогаем, playerRoot не выключаем
//         if (playerController != null) playerController.enabled = on;

//         if (playerRoot != null)
//         {
//             var cc = playerRoot.GetComponent<CharacterController>();
//             if (cc != null) cc.enabled = on;
//         }
//     }
// }



using UnityEngine;
using UnityEngine.SceneManagement; // Обязательно добавить!

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject tutorialPanel;
    public GameObject gameHUDPanel;
    public GameObject endingPanel;

    [Header("Player")]
    public GameObject playerRoot;
    public MonoBehaviour playerController;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("SkipMenu", 0) == 1)
        {
            PlayerPrefs.SetInt("SkipMenu", 0); 
            SetPanels(false, false, true, false); 
            SetPlayerActive(true); 
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // ЗАПУСКАЕМ АВТОБУС
            BusController bus = FindAnyObjectByType<BusController>();
            if (bus != null) bus.StartBus();
        }
        else
        {
            ShowMainMenu();
        }
    }

    public void ShowMainMenu()
    {
        SetPanels(true, false, false, false);
        SetPlayerActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        // СБРОС ИГРЫ: перезагружаем сцену
        // Но чтобы игра началась сразу, минуя главное меню, используем PlayerPrefs
        PlayerPrefs.SetInt("SkipMenu", 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartToMainMenu()
    {
        // Возврат в меню через перезагрузку сцены
        PlayerPrefs.SetInt("SkipMenu", 0); // Сбрасываем флаг
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ShowTutorial()
    {
        SetPanels(false, true, false, false);
        SetPlayerActive(false);
    }

    public void BackToMenuFromTutorial()
    {
        ShowMainMenu();
    }

    public void ShowEnding()
    {
        SetPanels(false, false, false, true);
        SetPlayerActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void QuitDemo()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetPanels(bool mainMenu, bool tutorial, bool hud, bool ending)
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(mainMenu);
        if (tutorialPanel) tutorialPanel.SetActive(tutorial);
        if (gameHUDPanel) gameHUDPanel.SetActive(hud);
        if (endingPanel) endingPanel.SetActive(ending);
    }

    private void SetPlayerActive(bool on)
    {
        if (playerController != null) playerController.enabled = on;
        if (playerRoot != null)
        {
            var cc = playerRoot.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = on;
        }
    }
}