using UnityEngine;
using UnityEngine.SceneManagement;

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

            BusController bus = FindAnyObjectByType<BusController>();
            if (bus != null) bus.StartBus();

            if (AudioManager.Instance != null) 
                AudioManager.Instance.StartGameAudio();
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
        PlayerPrefs.SetInt("SkipMenu", 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartToMainMenu()
    {
        PlayerPrefs.SetInt("SkipMenu", 0);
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