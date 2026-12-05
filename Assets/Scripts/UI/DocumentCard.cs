using UnityEngine;
using UnityEngine.UI;

public class DocumentCard : MonoBehaviour
{
    public Image cardImage;

    [System.Serializable]
    public class DocSprite
    {
        public string docId;   // "school_omka", "ticket", "id_card"
        public Sprite sprite;  // соответствующая PNG
    }

    public DocSprite[] docSprites;

    public void Setup(string docId)
    {
        if (cardImage == null) { Debug.LogError("cardImage не протянут!"); return; }

        foreach (var d in docSprites)
        {
            if (d.docId == docId)
            {
                cardImage.sprite = d.sprite;
                return;
            }
        }
        Debug.LogWarning($"Нет спрайта для docId = {docId}");
    }
}