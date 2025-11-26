using UnityEngine;
using System.Collections;

public class CameraEffects : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    /// <summary>
    /// Flash branco rápido
    /// </summary>
    public void FlashWhite(float intensity = 0.5f, float duration = 0.1f)
    {
        StartCoroutine(FlashRoutine(intensity, duration));
    }

    private IEnumerator FlashRoutine(float intensity, float duration)
    {
        Color originalBg = mainCamera.backgroundColor;

        mainCamera.backgroundColor = Color.Lerp(originalBg, Color.white, intensity);

        yield return new WaitForSeconds(duration);

        mainCamera.backgroundColor = originalBg;
    }

    /// <summary>
    /// Shake na câmera
    /// </summary>
    public void Shake(float intensity = 0.1f, float duration = 0.2f)
    {
        StartCoroutine(ShakeRoutine(intensity, duration));
    }

    private IEnumerator ShakeRoutine(float intensity, float duration)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;

            transform.localPosition = originalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}
