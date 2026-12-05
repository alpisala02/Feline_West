using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    public int maxHealth;
    public int health;
    private GameObject[] heartContainers;
    private Image[] heartFills;
    public Transform heartsParent;
    public GameObject heartContainerPrefab;

    private void Start()
    {
        int containerCount = Mathf.Max(0, maxHealth);
        heartContainers = new GameObject[containerCount];
        heartFills = new Image[containerCount];
        health = containerCount;
        InstantiateHeartContainers();
        UpdateHeartsHUD();
    }

    public void TakeDamage()
    {
        health = Mathf.Clamp(health - 1, 0, maxHealth);
        UpdateHeartsHUD();
    }

    public void Heal()
    {
        health = Mathf.Clamp(health + 1, 0, maxHealth);
        UpdateHeartsHUD();
    }

    public void UpdateHeartsHUD()
    {
        SetHeartContainers();
        SetFilledHearts();
    }

    void SetHeartContainers()
    {
        if (heartContainers == null)
        {
            return;
        }

        for (int i = 0; i < heartContainers.Length; i++)
        {
            if (heartContainers[i] != null)
            {
                heartContainers[i].SetActive(i < maxHealth);
            }
        }
    }

    void SetFilledHearts()
    {
        if (heartFills == null)
        {
            return;
        }

        for (int i = 0; i < heartFills.Length; i++)
        {
            if (heartFills[i] != null)
            {
                heartFills[i].fillAmount = i < health ? 1f : 0f;
            }
        }
    }

    void InstantiateHeartContainers()
    {
        if (heartContainerPrefab == null || heartsParent == null)
        {
            return;
        }

        for (int i = 0; i < heartContainers.Length; i++)
        {
            GameObject temp = Instantiate(heartContainerPrefab);
            temp.transform.SetParent(heartsParent, false);
            heartContainers[i] = temp;

            Transform fillTransform = temp.transform.Find("HeartFill");
            if (fillTransform != null)
            {
                heartFills[i] = fillTransform.GetComponent<Image>();
            }
        }
    }
}
