using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour {
    public static SceneTransition Instance;
    public CanvasGroup fadePanel;
    public float fadeDuration = 0.5f;

    void Awake() { Instance = this; DontDestroyOnLoad(gameObject); }

    void Start() { StartCoroutine(FadeIn()); }

    public void GoToScene(string sceneName) {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeOutAndLoad(string scene) {
        yield return FadeTo(1f);
        SceneManager.LoadScene(scene);
    }

    IEnumerator FadeIn() {
        yield return FadeTo(0f);
    }

    IEnumerator FadeTo(float target) {
        float start = fadePanel.alpha, t = 0;
        fadePanel.blocksRaycasts = true;
        while (t < fadeDuration) {
            t += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = target;
        if (target == 0) fadePanel.blocksRaycasts = false;
    }
}