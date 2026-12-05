using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class MatchStartScreen : MonoBehaviour
{
    static readonly WaitForSeconds DisplayWait = new WaitForSeconds(1f);

    [SerializeField] TMP_Text text;

    void Start()
    {
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        if (text != null)
        {
            text.transform.DOScale(Vector3.one, 1f);
        }

        yield return DisplayWait;

        if (text != null)
        {
            text.transform.DOKill();
        }

        Destroy(gameObject);
    }
}
