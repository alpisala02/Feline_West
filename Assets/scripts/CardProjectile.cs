using UnityEngine;
using DG.Tweening;

public class CardProjectile : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;
    [SerializeField] Vector3 targetScale;

    void Awake()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }
    }

    public void Attack(Vector2 pos, float speed = 0.5f)
    {
        transform.DOLookAt(pos, speed / 4f);
        transform.DOScale(targetScale, speed / 2f);

        if (rectTransform != null)
        {
            rectTransform.DOAnchorPos(pos, speed);
        }
    }

    void OnDestroy()
    {
        transform.DOKill();
        if (rectTransform != null)
        {
            rectTransform.DOKill();
        }
    }
}
