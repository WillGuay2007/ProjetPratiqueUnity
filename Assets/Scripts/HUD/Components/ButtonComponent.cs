using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class ButtonComponent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private RectTransform m_rect;
    private Vector3 m_originalScale;
    private Vector3 m_targetScale;
    private float m_hoverScaleMultiplier = 1.1f;

    public void Awake()
    {
        m_rect = GetComponent<RectTransform>();
        m_originalScale = transform.localScale;
        m_targetScale = m_originalScale;
    }

    public void Update() => m_rect.localScale = Vector3.Lerp(transform.localScale, m_targetScale, 0.1f);
    public void OnPointerExit(PointerEventData eventData) => m_targetScale = m_originalScale;
    public void OnPointerEnter(PointerEventData eventData)
    {
        m_targetScale = m_originalScale * m_hoverScaleMultiplier;
        AudioController.Instance.PlaySound(AudioController.Sounds.ButtonHover);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        m_targetScale = m_originalScale;
        AudioController.Instance.PlaySound(AudioController.Sounds.ButtonDown);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        m_targetScale = m_originalScale * m_hoverScaleMultiplier;
        AudioController.Instance.PlaySound(AudioController.Sounds.ButtonUp);
    }
}
