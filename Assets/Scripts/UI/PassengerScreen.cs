using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassengerScreen : MonoBehaviour
{
    [Header("UI refs")]
    public TMP_Text passengerNameText;
    public TMP_Text passengerLineText;
    public Transform docsArea;
    public GameObject documentCardPrefab;
    public UnityEngine.UI.Image passengerPhotoImage; 

    [Header("Action buttons")]
    public Button btnPass;
    public Button btnPay;
    public Button btnFine;
    public Button btnAsk;
    public Button btnContinue;

    public GameObject hudRoot;

    private Passenger currentPassenger;
    private bool idCardSpawned = false;
    private bool askUsed = false;
    private bool waitingContinue = false;
    

    private void Awake()
    {
        btnPass.onClick.RemoveAllListeners();
        btnPay.onClick.RemoveAllListeners();
        btnFine.onClick.RemoveAllListeners();
        btnAsk.onClick.RemoveAllListeners();
        if (btnContinue != null) btnContinue.onClick.RemoveAllListeners();

        btnPass.onClick.AddListener(() => OnAction("pass"));
        btnPay.onClick.AddListener(() => OnAction("pay"));
        btnFine.onClick.AddListener(() => OnAction("fine"));
        btnAsk.onClick.AddListener(() => OnAsk());
        if (btnContinue != null)
            btnContinue.onClick.AddListener(OnContinue);

        gameObject.SetActive(false);
    }

    public void Show(Passenger p)
    {
        if (hudRoot != null) hudRoot.SetActive(false); 

        currentPassenger = p;
        idCardSpawned = false;
        askUsed = false;
        waitingContinue = false;

        gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        passengerNameText.text = p.passengerName;
        passengerLineText.text = p.line;

        if (passengerPhotoImage != null)
        {
            passengerPhotoImage.sprite = p.passengerPhoto;
            passengerPhotoImage.gameObject.SetActive(p.passengerPhoto != null); 
        }

        foreach (Transform child in docsArea)
        {
            if (child != null)
            {
    #if UNITY_EDITOR
                if (!Application.isPlaying)
                    DestroyImmediate(child.gameObject);
                else
                    Destroy(child.gameObject);
    #else
                Destroy(child.gameObject);
    #endif
            }
        }

        if (p.docIds != null)
            foreach (var docId in p.docIds)
                SpawnCard(docId);

        SetActionButtonsInteractable(true);
        btnAsk.interactable = true;
        if (btnContinue != null) btnContinue.gameObject.SetActive(false);

        Canvas.ForceUpdateCanvases();
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(canvas.GetComponent<RectTransform>());
    }

    private void SpawnCard(string docId)
    {
        var go = Instantiate(documentCardPrefab, docsArea);
        var card = go.GetComponent<DocumentCard>();
        card.Setup(docId);
    }

    private void OnAsk()
    {
        if (waitingContinue || askUsed) return;

        askUsed = true;
        btnAsk.interactable = false;

        if (currentPassenger.hasIdCard && !idCardSpawned)
        {
            string docIdToSpawn = string.IsNullOrEmpty(currentPassenger.idCardDocId) 
                ? "id_card" 
                : currentPassenger.idCardDocId;

            SpawnCard(docIdToSpawn);
            idCardSpawned = true;
            
            passengerLineText.text = string.IsNullOrEmpty(currentPassenger.replyOnAsk)
                ? "Держите..." : currentPassenger.replyOnAsk;
        }
        else
        {
            passengerLineText.text = string.IsNullOrEmpty(currentPassenger.replyOnAskNoDoc)
                ? "У меня нет с собой..." : currentPassenger.replyOnAskNoDoc;
        }
    }

    private void OnAction(string action)
    {
        if (waitingContinue || currentPassenger == null || currentPassenger.isChecked) return;
        
        waitingContinue = true;
        
        passengerLineText.text = GetActionReply(action);
        GameManager.Instance.OnActionChosen(action, currentPassenger);

        SetActionButtonsInteractable(false);
        btnAsk.interactable = false;
        if (btnContinue != null) btnContinue.gameObject.SetActive(true);
    }

    private string GetActionReply(string action)
    {
        switch (action)
        {
            case "pass": return currentPassenger.replyOnPass;
            case "pay":  return currentPassenger.replyOnPay;
            case "fine": return currentPassenger.replyOnFine;
            default:     return "";
        }
    }

    private void OnContinue()
    {
        if (!waitingContinue) return;
        waitingContinue = false;
        CloseScreen();
    }

    private void CloseScreen()
    {
        if (hudRoot != null) hudRoot.SetActive(true);
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void SetActionButtonsInteractable(bool on)
    {
        btnPass.interactable = on;
        btnPay.interactable = on;
        btnFine.interactable = on;
    }
}