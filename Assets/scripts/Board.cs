using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Board : MonoBehaviour, IDropHandler
{
    static readonly Color32 ActiveCardColor = new Color32(255, 37, 37, 255);
    static readonly Color32 InactiveCardColor = new Color32(106, 37, 37, 255);
    static readonly Vector2 DiscardTargetPos = new Vector2(-1200f, 1000f);
    static readonly WaitForSeconds ProjectileWait = new WaitForSeconds(0.6f);

    [SerializeField] GameObject cardProjectilePrefab;
    public List<Card> CardsOnBoard = new List<Card>();
    public List<TMP_Text> cardVisuals = new List<TMP_Text>();
    public List<Card> CardsOnDiscardPile = new List<Card>();
    public int DiscardBuffer = 0;
    public CardLogic lastCard;

    bool isProcessingMove;

    public void OnDrop(PointerEventData eventData)
    {
        if (isProcessingMove || eventData.pointerDrag == null)
        {
            return;
        }

        if (PlayManager.Instance == null || PlayManager.Instance.CurrentState != GameState.PlayerTurn)
        {
            return;
        }

        if (!eventData.pointerDrag.TryGetComponent(out CardLogic draggedCard) || draggedCard.card == null)
        {
            return;
        }

        lastCard = draggedCard;
        Card card = draggedCard.card;
        draggedCard.transform.localScale = Vector3.zero;

        if (!CardsOnBoard.Contains(card))
        {
            StartCoroutine(PlayerPlacedCard(draggedCard, card));
        }
        else
        {
            StartCoroutine(PlayerDiscardCard(draggedCard, card));
        }
    }

    GameObject SpawnProjectile(Card card, Vector2 targetPos, float speed, AudioClip audioClip)
    {
        if (cardProjectilePrefab == null)
        {
            return null;
        }

        GameObject projectileObj = Instantiate(cardProjectilePrefab, transform.position, Quaternion.identity);
        projectileObj.transform.SetParent(transform);

        Image projectileImage = projectileObj.GetComponentInChildren<Image>();
        if (projectileImage != null && card != null)
        {
            projectileImage.sprite = card.CardArt;
        }

        if (projectileObj.TryGetComponent(out CardProjectile projectile))
        {
            projectile.Attack(targetPos, speed);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(audioClip);
        }

        return projectileObj;
    }

    Vector2 GetCardVisualPosition(Card card)
    {
        if (card != null && card.CardType >= 0 && card.CardType < cardVisuals.Count && cardVisuals[card.CardType] != null)
        {
            return cardVisuals[card.CardType].rectTransform.anchoredPosition;
        }

        return Vector2.zero;
    }

    IEnumerator PlayerPlacedCard(CardLogic draggedCard, Card card)
    {
        isProcessingMove = true;
        GameObject projectile = SpawnProjectile(card, GetCardVisualPosition(card), 0.5f, PlayManager.Instance.cardAudio);

        yield return ProjectileWait;

        if (projectile != null)
        {
            Destroy(projectile);
        }

        CardPlaced(card);
        PlayManager.Instance.PlayerDrawCard(card);
        PlayManager.Instance.UpdateGameStates(GameState.EnemyTurn);

        if (draggedCard != null)
        {
            draggedCard.transform.localScale = Vector3.one;
        }

        isProcessingMove = false;
    }

    IEnumerator PlayerDiscardCard(CardLogic draggedCard, Card card)
    {
        isProcessingMove = true;
        GameObject projectile = SpawnProjectile(card, DiscardTargetPos, 0.3f, PlayManager.Instance.shotAudio);

        yield return ProjectileWait;

        if (projectile != null)
        {
            Destroy(projectile);
        }

        if (draggedCard != null)
        {
            draggedCard.transform.localScale = Vector3.one;
        }

        PlayManager.Instance.P2Health.TakeDamage();
        if (PlayManager.Instance.P2Health.health <= 0)
        {
            PlayManager.Instance.UpdateGameStates(GameState.Victory);
            isProcessingMove = false;
            yield break;
        }

        PlayManager.Instance.PlayerDrawCard(card);
        CardDiscarded(card);

        if (DiscardBuffer >= 3)
        {
            DiscardBuffer = 0;
            PlayManager.Instance.P1Health.Heal();
            PlayManager.Instance.UpdateGameStates(GameState.EnemyTurn);
        }

        isProcessingMove = false;
    }

    public void CardPlaced(Card card)
    {
        CardsOnBoard.Add(card);
        SetCardVisualColor(card, ActiveCardColor);
    }

    public void CardDisplaced(Card card)
    {
        CardsOnBoard.Remove(card);
        SetCardVisualColor(card, InactiveCardColor);
    }

    public void CardDiscarded(Card card)
    {
        CardsOnDiscardPile.Add(card);
        CardDisplaced(card);
        DiscardBuffer++;
    }

    void SetCardVisualColor(Card card, Color32 color)
    {
        if (card != null && card.CardType >= 0 && card.CardType < cardVisuals.Count && cardVisuals[card.CardType] != null)
        {
            cardVisuals[card.CardType].color = color;
        }
    }
}
