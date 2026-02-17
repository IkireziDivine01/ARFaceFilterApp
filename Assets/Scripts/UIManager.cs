using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour {
    [Header("Panels")]
    public CanvasGroup welcomePanel;
    public CanvasGroup infoPanel;
    public CanvasGroup navPanel;

    [Header("Animation")]
    public float fadeDuration = 0.4f;

    private CanvasGroup currentPanel;

    void Start() {
        SetPanelAlpha(welcomePanel, 1f, true);
        SetPanelAlpha(infoPanel, 0f, false);
        SetPanelAlpha(navPanel, 0f, false);
        currentPanel = welcomePanel;
    }

    public void ShowInfoPanel()  => StartCoroutine(Transition(currentPanel, infoPanel));
    public void ShowNavPanel()   => StartCoroutine(Transition(currentPanel, navPanel));
    public void ShowWelcome()    => StartCoroutine(Transition(currentPanel, welcomePanel));

    public void LaunchAR() {
        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad() {
        yield return StartCoroutine(FadeOut(currentPanel));
        SceneManager.LoadScene("ARScene");
    }

    IEnumerator Transition(CanvasGroup from, CanvasGroup to) {
        yield return StartCoroutine(FadeOut(from));
        yield return StartCoroutine(FadeIn(to));
        currentPanel = to;
    }

    IEnumerator FadeOut(CanvasGroup cg) {
        float t = 0;
        while (t < fadeDuration) {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
        SetPanelAlpha(cg, 0f, false);
    }

    IEnumerator FadeIn(CanvasGroup cg) {
        SetPanelAlpha(cg, 0f, true);
        float t = 0;
        while (t < fadeDuration) {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        SetPanelAlpha(cg, 1f, true);
    }

    void SetPanelAlpha(CanvasGroup cg, float alpha, bool interactable) {
        cg.alpha = alpha;
        cg.interactable = interactable;
        cg.blocksRaycasts = interactable;
    }
}