using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayManager : MonoBehaviour
{
    static readonly Vector2 AiDiscardTargetPos = new Vector2(-1200f, -1000f);
    static readonly WaitForSeconds AiThinkWait = new WaitForSeconds(1.3f);
    static readonly WaitForSeconds AiProjectileWait = new WaitForSeconds(0.6f);

    public static PlayManager Instance;
    public GameState CurrentState;
    public Board board;
    public List<Card> Deck = new List<Card>();
    public HealthBarController P1Health;
    public HealthBarController P2Health;
    public List<CardLogic> playerCards = new List<CardLogic>();
    public float AIDifficulty = 0.1f;
    [SerializeField] GameObject blackScreen;
    [SerializeField] GameObject winScreen;
    [SerializeField] GameObject loseScreen;
    [SerializeField] GameObject cardProjectilePrefab;
    [SerializeField] TMP_Text deckText;
    [SerializeField] TMP_Text turText;

    public AudioClip cardAudio;
    public AudioClip shotAudio;
    [SerializeField] AudioClip matchMusic;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioClip loseMusic;

    void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(matchMusic);
        }

        if (turText != null)
        {
            turText.gameObject.SetActive(false);
        }

        UpdateDeckText();
        UpdateGameStates(GameState.PreGame);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void UpdateDeckText()
    {
        if (deckText != null)
        {
            deckText.text = Deck.Count.ToString();
        }
    }

    public void UpdateGameStates(GameState newState)
    {
        if (newState != GameState.Victory && newState != GameState.Lose && Deck.Count == 0)
        {
            newState = P1Health != null && P2Health != null && P1Health.health > P2Health.health
                ? GameState.Victory
                : GameState.Lose;
        }

        CurrentState = newState;

        if (turText != null)
        {
            turText.gameObject.SetActive(false);
        }

        if (board != null)
        {
            board.DiscardBuffer = 0;
        }

        switch (CurrentState)
        {
            case GameState.PreGame:
                HandleCoinFlip();
                break;
            case GameState.PlayerTurn:
                if (turText != null)
                {
                    turText.gameObject.SetActive(true);
                }
                break;
            case GameState.EnemyTurn:
                AIMakeDecision();
                break;
            case GameState.Victory:
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySound(winSound);
                }
                if (blackScreen != null) blackScreen.SetActive(true);
                if (winScreen != null) winScreen.SetActive(true);
                break;
            case GameState.Lose:
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayMusic(loseMusic);
                }
                if (blackScreen != null) blackScreen.SetActive(true);
                if (loseScreen != null) loseScreen.SetActive(true);
                break;
        }
    }

    void HandleCoinFlip()
    {
        RandomSortDeck();
        int coin = Random.Range(1, 3);
        foreach (CardLogic cardSlot in playerCards)
        {
            if (cardSlot != null)
            {
                PlayerDrawCard(cardSlot.card);
            }
        }

        UpdateDeckText();
        UpdateGameStates(coin == 1 ? GameState.PlayerTurn : GameState.EnemyTurn);
    }

    void AIMakeDecision()
    {
        if (Deck.Count == 0 || board == null)
        {
            UpdateGameStates(P1Health != null && P2Health != null && P1Health.health > P2Health.health
                ? GameState.Victory
                : GameState.Lose);
            return;
        }

        if (board.CardsOnBoard.Count == 0)
        {
            Card firstCard = Deck[0];
            if (firstCard != null)
            {
                StartCoroutine(AIPlayMove(firstCard, playType.PlaceOnBoard));
                return;
            }
        }

        if (board.CardsOnBoard.Count >= 9)
        {
            Card boardCard = FindDeckCard(onBoard: true, matchPlayerHand: false);
            if (boardCard != null)
            {
                StartCoroutine(AIPlayMove(boardCard, playType.Discard));
                return;
            }
        }

        float decision = Random.Range(0f, 1f) + AIDifficulty;

        Card chosenCard = null;
        playType chosenPlayType = playType.PlaceOnBoard;

        if (decision > 1f)
        {
            chosenCard = FindDeckCard(onBoard: false, matchPlayerHand: true);
        }
        else if (decision < 0.5f)
        {
            chosenCard = FindDeckCard(onBoard: true, matchPlayerHand: false);
            chosenPlayType = playType.Discard;
        }

        if (chosenCard == null)
        {
            chosenCard = FindDeckCard(onBoard: false, matchPlayerHand: false);
            chosenPlayType = playType.PlaceOnBoard;
        }

        if (chosenCard == null)
        {
            chosenCard = FindDeckCard(onBoard: true, matchPlayerHand: false);
            chosenPlayType = playType.Discard;
        }

        if (chosenCard != null)
        {
            StartCoroutine(AIPlayMove(chosenCard, chosenPlayType));
        }
        else
        {
            UpdateGameStates(GameState.PlayerTurn);
        }
    }

    Card FindDeckCard(bool onBoard, bool matchPlayerHand)
    {
        for (int i = 0; i < Deck.Count; i++)
        {
            Card candidate = Deck[i];
            if (candidate == null)
            {
                continue;
            }

            bool isOnBoard = board.CardsOnBoard.Contains(candidate);
            if (isOnBoard != onBoard)
            {
                continue;
            }

            if (matchPlayerHand && !IsCardInPlayerHand(candidate))
            {
                continue;
            }

            return candidate;
        }

        return null;
    }

    bool IsCardInPlayerHand(Card card)
    {
        for (int i = 0; i < playerCards.Count; i++)
        {
            if (playerCards[i] != null && playerCards[i].card == card)
            {
                return true;
            }
        }

        return false;
    }

    void CardPlacedOnBoard(Card card)
    {
        Deck.Remove(card);
        UpdateDeckText();
        board.CardPlaced(card);
        UpdateGameStates(GameState.PlayerTurn);
    }

    void CardDiscarded(Card card)
    {
        Deck.Remove(card);
        UpdateDeckText();
        board.CardDiscarded(card);
        P1Health.TakeDamage();

        if (P1Health.health <= 0)
        {
            UpdateGameStates(GameState.Lose);
            return;
        }

        if (board.DiscardBuffer < 3)
        {
            AIMakeDecision();
        }
        else
        {
            P2Health.Heal();
            board.DiscardBuffer = 0;
            UpdateGameStates(GameState.PlayerTurn);
        }
    }

    public void PlayerDrawCard(Card card)
    {
        CardLogic cardLogic = null;
        for (int i = 0; i < playerCards.Count; i++)
        {
            if (playerCards[i] != null && playerCards[i].card == card)
            {
                cardLogic = playerCards[i];
                break;
            }
        }

        if (cardLogic == null || Deck.Count == 0)
        {
            return;
        }

        Card newCard = Deck[0];
        Deck.RemoveAt(0);
        UpdateDeckText();

        if (newCard != null)
        {
            cardLogic.CardChanged(newCard);
        }
    }

    public void RandomSortDeck()
    {
        for (int i = Deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Card temp = Deck[i];
            Deck[i] = Deck[j];
            Deck[j] = temp;
        }
    }

    public IEnumerator AIPlayMove(Card card, playType type)
    {
        GameObject cardProjectile = null;
        if (cardProjectilePrefab != null && board != null)
        {
            cardProjectile = Instantiate(cardProjectilePrefab, board.transform.position, Quaternion.identity);
            cardProjectile.transform.SetParent(board.transform);

            Image projectileImage = cardProjectile.GetComponentInChildren<Image>();
            if (projectileImage != null && card != null)
            {
                projectileImage.sprite = card.CardArt;
            }
        }

        yield return AiThinkWait;

        CardProjectile projectile = cardProjectile != null ? cardProjectile.GetComponent<CardProjectile>() : null;

        switch (type)
        {
            case playType.PlaceOnBoard:
                if (projectile != null && card != null && card.CardType >= 0 && card.CardType < board.cardVisuals.Count && board.cardVisuals[card.CardType] != null)
                {
                    projectile.Attack(board.cardVisuals[card.CardType].rectTransform.anchoredPosition);
                }
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySound(cardAudio);
                }
                yield return AiProjectileWait;
                if (cardProjectile != null)
                {
                    Destroy(cardProjectile);
                }
                CardPlacedOnBoard(card);
                break;

            case playType.Discard:
                if (projectile != null)
                {
                    projectile.Attack(AiDiscardTargetPos, 0.3f);
                }
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySound(shotAudio);
                }
                yield return AiProjectileWait;
                if (cardProjectile != null)
                {
                    Destroy(cardProjectile);
                }
                CardDiscarded(card);
                break;
        }
    }

    public void EndGame()
    {
        if (CurrentState == GameState.Victory)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
        }
        else if (CurrentState == GameState.Lose)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

public enum playType
{
    PlaceOnBoard,
    Discard
}

public enum GameState
{
    PreGame,
    PlayerTurn,
    EnemyTurn,
    Victory,
    Lose
}
