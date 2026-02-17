using UnityEngine;

public class FaceFilterController : MonoBehaviour {
    [SerializeField] private GameObject[] filterPrefabs;
    private GameObject activeFilter;

    void OnEnable()  => ARSceneManager.OnFilterSelected += SelectFilter;
    void OnDisable() => ARSceneManager.OnFilterSelected -= SelectFilter;

    public void SelectFilter(int index) {
        if (activeFilter != null) Destroy(activeFilter);
        if (index < 0 || index >= filterPrefabs.Length) return;
        activeFilter = Instantiate(filterPrefabs[index], transform);
        activeFilter.transform.localPosition = Vector3.zero;
        activeFilter.transform.localRotation = Quaternion.identity;
    }

    public void ClearFilter() {
        if (activeFilter != null) Destroy(activeFilter);
        activeFilter = null;
    }
}