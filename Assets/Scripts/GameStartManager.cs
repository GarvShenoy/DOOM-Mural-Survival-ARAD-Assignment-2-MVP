//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class GameStartManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnvironmentManager environmentManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private GameObject startPanel;

    private bool gameStarted;

    private void Start()
    {
        if (enemySpawner != null)
            enemySpawner.enabled = false;

        if (playerShooting != null)
            playerShooting.enabled = false;

        if (startPanel != null)
            startPanel.SetActive(true);
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        if (environmentManager == null ||
            !environmentManager.AreaReady)
        {
            Debug.LogWarning("No suitable playing area detected.");
            return;
        }

        gameStarted = true;

        HidePlaneVisualisations();

        if (startPanel != null)
            startPanel.SetActive(false);

        if (playerShooting != null)
            playerShooting.enabled = true;

        if (enemySpawner != null)
            enemySpawner.enabled = true;

        Debug.Log("GAME STARTED!");
    }

    private void HidePlaneVisualisations() //removes the visuals made by the plane tracking system to make the game look more realistic.
    {
        if (planeManager == null)
        {
            Debug.LogError("AR Plane Manager is not assigned!");
            return;
        }

        int hiddenPlanes = 0;

        foreach (ARPlane plane in planeManager.trackables)
        {
            // Disable plane mesh visualisers.
            ARPlaneMeshVisualizer meshVisualizer =
                plane.GetComponent<ARPlaneMeshVisualizer>();

            if (meshVisualizer != null)
                meshVisualizer.enabled = false;

            // Disable all renderers, including child objects.
            Renderer[] renderers =
                plane.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer planeRenderer in renderers)
                planeRenderer.enabled = false;

            // Disable boundary outlines.
            LineRenderer[] lines =
                plane.GetComponentsInChildren<LineRenderer>(true);

            foreach (LineRenderer line in lines)
                line.enabled = false;

            hiddenPlanes++;
        }

        Debug.Log("Hidden plane visualisations: " + hiddenPlanes);
    }
}
