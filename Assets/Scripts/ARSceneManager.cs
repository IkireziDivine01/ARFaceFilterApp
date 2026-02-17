using UnityEngine;
using UnityEngine.SceneManagement;

public class ARSceneManager : MonoBehaviour {
    public static ARSceneManager Instance;
    public static event System.Action<int> OnFilterSelected;

    void Awake() { Instance = this; }

    public void SelectFilter(int index) => OnFilterSelected?.Invoke(index);
    public void ClearFilter() => OnFilterSelected?.Invoke(-1);

    public void GoToMainMenu() {
        SceneManager.LoadScene("MainMenu");
    }
}