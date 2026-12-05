using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardLogic : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    static readonly Color32 NormalColor = new Color32(255, 255, 255, 255);
    static readonly Color32 DraggingColor = new Color32(255, 255, 255, 170);

    RectTransform rectTransform;
    CanvasGroup canvasGroup;
    [SerializeField] Canvas canvas;
    Vector2 startingPosition;
    Quaternion startingRotation;
    public Card card;
    Image inspectionImage;
    [SerializeField] Image cardImage;
    [SerializeField] GameObject cardBackImage;
    bool isDragging;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (rectTransform != null)
        {
            startingPosition = rectTransform.anchoredPosition;
            startingRotation = rectTransform.rotation;
        }

        if (cardImage != null && card != null)
        {
            cardImage.sprite = card.CardArt;
        }

        GameObject inspectionObj = GameObject.FindGameObjectWithTag("Inspection");
        if (inspectionObj != null)
        {
            inspectionImage = inspectionObj.GetComponent<Image>();
        }

        Flip();
    }

    public void CardChanged(Card _card)
    {
        card = _card;
        if (cardImage != null && card != null)
        {
            cardImage.sprite = card.CardArt;
        }
    }

    void Start()
    {
        if (inspectionImage != null)
        {
            inspectionImage.gameObject.SetActive(false);
        }
    }

    public void Flip()
    {
        if (cardBackImage != null)
        {
            cardBackImage.SetActive(!cardBackImage.activeInHierarchy);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (card == null || (PlayManager.Instance != null && PlayManager.Instance.CurrentState != GameState.PlayerTurn))
        {
            isDragging = false;
            return;
        }

        isDragging = true;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        if (inspectionImage != null)
        {
            inspectionImage.gameObject.SetActive(false);
        }

        if (cardImage != null)
        {
            cardImage.color = DraggingColor;
        }

        if (rectTransform != null)
        {
            rectTransform.rotation = Quaternion.identity;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || rectTransform == null)
        {
            return;
        }

        float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;
        rectTransform.anchoredPosition += eventData.delta / scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        if (cardImage != null)
        {
            cardImage.color = NormalColor;
        }

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = startingPosition;
            rectTransform.rotation = startingRotation;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (inspectionImage == null || card == null)
        {
            return;
        }

        inspectionImage.gameObject.SetActive(true);
        inspectionImage.sprite = card.CardArt;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (inspectionImage != null)
        {
            inspectionImage.gameObject.SetActive(false);
        }
    }
}
