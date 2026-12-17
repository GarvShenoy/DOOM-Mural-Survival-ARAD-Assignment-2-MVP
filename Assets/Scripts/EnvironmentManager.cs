//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class EnvironmentManager : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private Camera arCamera;

    [Header("Playable Area")]
    [SerializeField] private float minimumPlaneArea = 1.5f;
    [SerializeField] private float minimumSpawnDistance = 1.5f;
    [SerializeField] private float maximumSpawnDistance = 4f;

    [Header("Player Marker")]
    [SerializeField] private float markerSize = 0.12f;
    [SerializeField] private Color markerColor = Color.green;

    private ARPlane selectedPlane;
    private Vector3 playerGroundPosition;

    private GameObject playerMarker;
    private Material markerMaterial;

    public bool AreaReady { get; private set; }

    public Vector3 PlayerGroundPosition => playerGroundPosition;

    public ARPlane SelectedPlane => selectedPlane;

    private void Start()
    {
        CreatePlayerMarker();
    }

    private void Update()
    {
        if (selectedPlane == null ||
            selectedPlane.trackingState != TrackingState.Tracking ||
            selectedPlane.subsumedBy != null)
        {
            FindPlayablePlane();
        }

        if (AreaReady)
        {
            UpdatePlayerGroundPosition();
        }

        UpdatePlayerMarker();
    }

    private void FindPlayablePlane() //This is what grabs the largest usable plane which would be the floor to use in the MVP
    {
        ARPlane bestPlane = null; //new variable to use when we find the best plane to use which would be the floor
        float largestArea = 0f; //variable for the biggest area of the plane

        foreach (ARPlane plane in planeManager.trackables) //checks every single plane that is detected by the camera
        {
            if (plane.alignment != PlaneAlignment.HorizontalUp) //makes sure the the plane inst a wall
                continue;

            if (plane.trackingState != TrackingState.Tracking) //makes sure that the plane is finsihed being tracked
                continue;

            if (plane.subsumedBy != null) //ensures that the plane if it merges with another plane doesnt point to a null object
                continue;

            float area = plane.size.x * plane.size.y; //calculates the area to use later

            if (area > largestArea) //checks if the new plane is bigger than the last. if it is, it sets it to the new best plane to then use as the floor
            {
                largestArea = area;
                bestPlane = plane;
            }
        }

        if (bestPlane == null || largestArea < minimumPlaneArea) //stops if either the plane is null or the area isnt big enough
        {
            selectedPlane = null;
            AreaReady = false;
            return;
        }

        selectedPlane = bestPlane; //selects the best plane recieved as the selected plane to use
        AreaReady = true; //sets the plane as ready to be used as the floor 

        UpdatePlayerGroundPosition();
    }

    private void UpdatePlayerGroundPosition()
    {
        if (selectedPlane == null || arCamera == null)
            return;

        Plane floor = new Plane(
            selectedPlane.transform.up,
            selectedPlane.transform.position
        );

        playerGroundPosition =
            floor.ClosestPointOnPlane(arCamera.transform.position);
    }

    private void CreatePlayerMarker()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
        {
            Debug.LogError("Could not find an Unlit shader.");
            return;
        }

        markerMaterial = new Material(shader);
        markerMaterial.color = markerColor;

        playerMarker = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        playerMarker.name = "Player Ground Marker";

        Destroy(playerMarker.GetComponent<Collider>());

        playerMarker.transform.localScale =
            Vector3.one * markerSize;

        playerMarker.GetComponent<MeshRenderer>().sharedMaterial =
            markerMaterial;
    }

    private void UpdatePlayerMarker()
    {
        if (playerMarker == null)
            return;

        if (!AreaReady || selectedPlane == null)
        {
            playerMarker.SetActive(false);
            return;
        }

        playerMarker.SetActive(true);

        Vector3 normal = selectedPlane.transform.up;

        playerMarker.transform.position =
            playerGroundPosition + normal * 0.08f;
    }

    public bool TryGetRandomSpawnPosition(out Vector3 spawnPosition) //used by EnemySpawner to validate if the randomly chosen spawn position fits within the set parameters
    {
        spawnPosition = Vector3.zero;

        if (!AreaReady || selectedPlane == null)
            return false;

        Vector3 localCenter =
            selectedPlane.transform.InverseTransformPoint(
                playerGroundPosition
            ); //player postion on the plane to use as the reference when spawning the enemies

        for (int i = 0; i < 40; i++) //checks maximum 40 times so that the game does not overload 
        {
            Vector2 offset =
                Random.insideUnitCircle * maximumSpawnDistance; //picksrandom location within the maximum spawn distance

            float distance = offset.magnitude; //sets the magnitude of the vector2 as the distance 

            if (distance < minimumSpawnDistance) //checks if the distance is not less than the minimum spawn distance.  
                continue; // If the distance is smaller, it means the random position picked is within the circle and hence an invalid position

            Vector3 localPosition = new Vector3(
                localCenter.x + offset.x,
                0f,
                localCenter.z + offset.y
            ); //sets the new location into the 3d space using the x and y values of the vector2

            if (!IsInsidePlaneBoundary(localPosition)) //checks if the new location is on the plane tracked
                continue;

            spawnPosition =
                selectedPlane.transform.TransformPoint(localPosition); //sets the spawn position to the vector3 if all checks are valid

            return true;
        }

        return false;
    }

    private bool IsInsidePlaneBoundary(Vector3 localPosition) //this checks if the point chosen is within the plane boundaries using its exact polygon outline.  
    { //This took me a while to understand as it is a new concept to me and was a bit complicated. 
      //Basically what it does is uses a raycast of sorts to check how many times the point hits a boundary. 
      //If it hits a boundary an odd number of times, it means that the point is within the boundary.
      //An example is crossing an enclosed fenced space. If you jump over 1 fence, it means that you were initially inside the fenced area.
      //If you jump over 2 fences instead, it means you entered the enclosed area and then left, suggesting that you were originally outside of the fenced area.
      //Hence if the number of hits is odd, the point is within boundaries. If the number of hits is even, the points is outside of boundaries. 
      //This method is used as a plane is not a uniform shape, and can be any shape possible. Hence, this measure has been taken by ChatGPT. 
      //I was intrigued when I first saw it and feel better now that I learnt how and why it worked.
        var boundary = selectedPlane.boundary;

        Vector2 point = new Vector2(
            localPosition.x,
            localPosition.z
        ); // creates the point in 2d dimension

        if (boundary.Length >= 3) //checks for a valid plane boundary with an inside area, which is a triangle having 3 sides, hence >= 3.
        {
            bool inside = false; //Initialy sets if the point is inside as false. 

            for (int i = 0, j = boundary.Length - 1;
                 i < boundary.Length;
                 j = i++) //checks on every boundary line that the plane has by using its corners.
            {
                Vector2 a = boundary[i]; //sets the boundary lines as a control and the variable 
                Vector2 b = boundary[j];

                if ((a.y > point.y) != (b.y > point.y) && //first one checks if the boundary line intersects with the "raycasted line" (point.y, by checking if 1 end is above the line and the other end is below it.  
                    point.x < (b.x - a.x) *
                    (point.y - a.y) / (b.y - a.y) + a.x) //checks if the boundary is on the right of the point. If it isnt, then the equation
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        Vector2 extents = selectedPlane.extents; //this is used when the plane does not have 3 corners/ 3 sides as a failsafe

        return Mathf.Abs(point.x) <= extents.x &&
               Mathf.Abs(point.y) <= extents.y; 
    }

    private void OnDestroy()
    {
        if (markerMaterial != null)
            Destroy(markerMaterial);
    }
}

