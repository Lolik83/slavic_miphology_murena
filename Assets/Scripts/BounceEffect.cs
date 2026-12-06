using System.Collections;
using UnityEngine;

public class BounceEffect : MonoBehaviour
{
    public float bounceHeight = 0.3f;
    public float bounceDuration = 0.4f;
    public int bounceCount = 2;
    public void StartBounce()
    {
        StartCoroutine(BounceHandler());
    }

    private IEnumerator BounceHandler()
    {
        Vector3 startPosition = transform.position;
        float loacalHeight = bounceHeight;
        float loacalDuration = bounceDuration;

        for (int i =0; i< bounceCount; i++)
        {
            yield return Bounce(startPosition, loacalHeight, loacalDuration/2);
            loacalHeight *= 0.5f;
            loacalDuration *= 0.8f;
        }

        transform.position = startPosition;
    }

    private IEnumerator Bounce (Vector3 start, float height,  float duration)
    {
        Vector3 peak = start +Vector3.up*height;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(start, peak, elapsed/duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(peak, start, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
