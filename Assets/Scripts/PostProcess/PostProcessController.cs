using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessController : MonoBehaviour
{
    [SerializeField] private Volume m_volume;
    private Vignette m_vignette;
    private ColorAdjustments m_colorAdjustments;
    private Coroutine m_vignetteCoroutine;
    private Coroutine m_colorFilterCoroutine;
    private Color m_defaultColorFilter;

    private void Awake()
    {
        m_volume.profile.TryGet(out m_vignette);
        m_volume.profile.TryGet(out m_colorAdjustments);
        if (m_colorAdjustments != null) m_defaultColorFilter = m_colorAdjustments.colorFilter.value;
    }

    public void ResetColorFilter(float duration) => SetColorFilter(m_defaultColorFilter, duration);

    public void SetVignette(float intensity, float duration)
    {
        if (m_vignette == null) return;
        float start = m_vignette.intensity.value;
        StartFade(ref m_vignetteCoroutine, duration,
            progress => m_vignette.intensity.value = Mathf.Lerp(start, intensity, progress));
    }

    public void SetColorFilter(Color color, float duration)
    {
        if (m_colorAdjustments == null) return;
        Color start = m_colorAdjustments.colorFilter.value;
        StartFade(ref m_colorFilterCoroutine, duration,
            progress => m_colorAdjustments.colorFilter.value = Color.Lerp(start, color, progress));
    }

    private void StartFade(ref Coroutine activeCoroutine, float duration, Action<float> onProgress)
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        activeCoroutine = StartCoroutine(Fade(duration, onProgress));
    }

    private IEnumerator Fade(float duration, Action<float> onProgress)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            onProgress(elapsed / duration);
            yield return null;
        }
        onProgress(1f);
    }
}