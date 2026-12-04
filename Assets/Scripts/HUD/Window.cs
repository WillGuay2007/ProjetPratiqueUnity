using DG.Tweening;
using UnityEngine;

public class Window : MonoBehaviour
{
    private const float SIZE_DURATION = 0.25f;
    [SerializeField] private int m_layer;
    private Vector3 m_openScale;
    private void Awake()
    {
        //Chaque window doit être dans un canva. C'est ma convention.
        gameObject.GetComponentInParent<Canvas>().sortingOrder = m_layer;
        m_openScale = transform.localScale;
        print(m_openScale);
    }
    public virtual void Show()
    {
        gameObject.SetActive(true);
        transform.DOKill();
        transform.localScale = Vector3.zero;
        transform.DOScale(m_openScale, SIZE_DURATION).SetEase(Ease.OutSine).SetUpdate(true);
    }
    public virtual void Hide()
    {
        if (!gameObject.activeSelf) return;
        transform.DOKill();
        transform.DOScale(Vector3.zero, SIZE_DURATION).SetEase(Ease.OutSine).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
    }
}
