using UnityEngine;

public class Passenger : MonoBehaviour
{
    [Header("Identity")]
    public int id;
    public string passengerName;
    public Sprite passengerPhoto; 
    [HideInInspector] public bool isChecked = false; 


    [Header("Data")]
    public string correctAction;   
    public string[] docIds;        
    
    public bool hasIdCard;        
    public string idCardDocId;     

    public string line;

    [Header("Replies")]
    public string replyOnAsk;
    public string replyOnAskNoDoc;
    public string replyOnPass;
    public string replyOnPay;
    public string replyOnFine;
}