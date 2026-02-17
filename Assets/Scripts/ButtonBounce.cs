using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class ButtonBounce : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
    private Vector3 originalScale;

    void Start() { originalScale = transform.localScale; }

    public void OnPointerDown(PointerEventData e) {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(originalScale * 0.9f, 0.08f));
    }

    public void OnPointerUp(PointerEventData e) {
        StopAllCoroutines();
        StartCoroutine(ScaleTo(originalScale * 1.12f, 0.1f, () =>
            StartCoroutine(ScaleTo(originalScale, 0.12f))));
    }

    IEnumerator ScaleTo(Vector3 target, float dur, System.Action done = null) {
        float t = 0; Vector3 start = transform.localScale;
        while (t < dur) {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(start, target, t / dur);
            yield return null;
        }
        transform.localScale = target;
        done?.Invoke();
    }
}