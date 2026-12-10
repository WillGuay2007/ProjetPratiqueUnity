using UnityEngine;

public class ColorGradingZoneEffect : MonoBehaviour, IZoneEffect
{
    [SerializeField] private PostProcessController m_postProcessController;
    [SerializeField] private Color m_color = Color.white;
    [SerializeField] private float m_colorFadeDuration = 1f;

    public void Apply(PlayerController controller) => m_postProcessController.SetColorFilter(m_color, m_colorFadeDuration);
    public void Unapply(PlayerController controller) => m_postProcessController.ResetColorFilter(m_colorFadeDuration);
}