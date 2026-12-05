// using UnityEngine;

// public class Passenger : MonoBehaviour
// {
//     [Header("Identity")]
//     public int id;
//     public string passengerName;

//     [Header("Data (заполним позже)")]
//     public string correctAction;   // "pass" / "pay" / "fine"
//     public string errorType;       // "soft" / "hard"
//     public string[] docIds; // что отдаёт сразу (билет, карта)
//     public bool hasIdCard;           // есть ли удостоверение (по кнопке "Спросить")
//     public string line;
// }

// using UnityEngine;

// public class Passenger : MonoBehaviour
// {
//     [Header("Identity")]
//     public int id;
//     public string passengerName;

//     [Header("Data")]
//     public string correctAction;   // "pass" / "pay" / "fine"
//     public string errorType;       // "soft" / "hard"
//     public string[] docIds;        // что отдаёт сразу (билет, карта)
//     public bool hasIdCard;         // есть ли удостоверение (по кнопке "Спросить")
//     public string line;            // стартовая реплика при открытии

//     [Header("Replies")]
//     public string replyOnAsk;        // что говорит при "Спросить"
//     public string replyOnAskNoDoc;   // если документа нет
//     public string replyOnPass;       // реакция на "Пропустить"
//     public string replyOnPay;        // реакция на "Заставить оплатить"
//     public string replyOnFine;       // реакция на "Штраф"
// }


// using UnityEngine;

// public class Passenger : MonoBehaviour
// {
//     [Header("Identity")]
//     public int id;
//     public string passengerName;

//     [Header("Data")]
//     public string correctAction;   // "pass" / "pay" / "fine"
//     public string[] docIds;
//     public bool hasIdCard;
//     public string line;

//     [Header("Replies")]
//     public string replyOnAsk;
//     public string replyOnAskNoDoc;
//     public string replyOnPass;
//     public string replyOnPay;
//     public string replyOnFine;
// }


using UnityEngine;

public class Passenger : MonoBehaviour
{
    [Header("Identity")]
    public int id;
    public string passengerName;

    [Header("Data")]
    public string correctAction;   // "pass" / "pay" / "fine"
    public string[] docIds;        // Что отдаёт сразу (билет, карта)
    
    public bool hasIdCard;         // Есть ли удостоверение
    public string idCardDocId;     // НОВОЕ: id документа для кнопки "Спросить" (например, "school_proof", "id_card")

    public string line;

    [Header("Replies")]
    public string replyOnAsk;
    public string replyOnAskNoDoc;
    public string replyOnPass;
    public string replyOnPay;
    public string replyOnFine;
}