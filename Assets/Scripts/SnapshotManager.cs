using System.Collections;
using UnityEngine;

public class SnapshotManager : MonoBehaviour {
    public GameObject snapshotFlash;
    public TMPro.TextMeshProUGUI statusText;

    public void TakeSnapshot() {
        StartCoroutine(CaptureRoutine());
    }

    IEnumerator CaptureRoutine() {
        snapshotFlash.SetActive(true);
        yield return new WaitForEndOfFrame();

        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        snapshotFlash.SetActive(false);

        NativeGallery.SaveImageToGallery(
            screenshot, "ARFilters", "filter_{0}.png",
            (success, path) => {
                statusText.text = success ? "Saved!" : "Save failed";
                StartCoroutine(HideStatus());
            }
        );

        Destroy(screenshot);
    }

    IEnumerator HideStatus() {
        yield return new WaitForSeconds(2f);
        statusText.text = "";
    }
}