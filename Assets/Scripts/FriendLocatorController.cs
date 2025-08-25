using UnityEngine;
using UnityEngine.Android;
using TMPro;
using System.Collections;
using System.Collections.Generic; // Required for using a List

public class FriendLocatorController : MonoBehaviour
{
    public TMP_Text statusText;
    public GameObject friendMarkerPrefab;

    private bool servicesReady = false;
    private GameObject spawnedMarker;

    // --- NEW SIMULATION CODE ---

    // A list of pre-defined RELATIVE offsets in meters.
    // Vector3(X, Y, Z) where X is East/West and Z is North/South.
    private List<Vector3> demoFriendOffsets = new List<Vector3>() {
        new Vector3(10, 0, 0),  // Position 1: 10m East, 15m North
        new Vector3(-10, 0, 0), // Position 2: 10m West, 15m North
        new Vector3(0, 0, 10),  // Position 3: 25m directly North
        new Vector3(0, 0, -10)  // Position 4: 10m South
    };
    private int currentOffsetIndex = 0;


    /// This is a PUBLIC function that a UI button can call.
    /// It cycles to the next location in the demo list and moves the marker.
    public void CycleFriendLocation()
    {
        // Don't do anything if the GPS/Compass services aren't ready yet.
        if (!servicesReady) return;

        // Move to the next offset in the list, looping back to the start if at the end.
        currentOffsetIndex = (currentOffsetIndex + 1) % demoFriendOffsets.Count;

        // Re-run the placement logic to move the marker to the new position.
        PlaceOrUpdateMarker();
    }

    // --- END OF SIMULATION CODE ---

    void Start()
    {
        statusText.text = "Initializing AR Location...";
        StartCoroutine(InitializeServices());
    }

    void Update()
    {
        // The Update loop is no longer needed for placing the marker.
        // It's all handled by PlaceOrUpdateMarker() now.
        // You could use this to make the marker always face the camera, for example.
        if (spawnedMarker != null)
        {
            spawnedMarker.transform.LookAt(Camera.main.transform);
        }
    }

    /// This function contains all the logic to place the AR marker.
    /// It's called once initially, and then every time the button is pressed.
    private void PlaceOrUpdateMarker()
    {
        // 1. Get the current relative offset from our list.
        Vector3 offset = demoFriendOffsets[currentOffsetIndex];

        // 2. Get the phone's compass heading to determine where North is.
        float heading = Input.compass.trueHeading;

        // 3. Create a rotation that aligns our offset vector with the real world.
        Quaternion rotation = Quaternion.Euler(0, -heading, 0);

        // 4. Apply this rotation to our offset to get the final position in the AR world.
        // The marker is placed relative to you (your phone is at position 0,0,0).
        Vector3 worldPosition = rotation * offset;

        // 5. If the marker hasn't been created yet, create it (Instantiate).
        // If it already exists, just update its position.
        if (spawnedMarker == null)
        {
            spawnedMarker = Instantiate(friendMarkerPrefab, worldPosition, Quaternion.identity);
        }
        else
        {
            spawnedMarker.transform.position = worldPosition;
        }

        // 6. Update the UI text to show the current status.
        float distance = offset.magnitude;
        statusText.text = $"Location #{currentOffsetIndex + 1}\nDistance: {distance:F1}m";
    }

    private IEnumerator InitializeServices()
    {
        // --- Permissions (Android) ---
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            statusText.text = "Requesting location permission...";
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1);
        }
#endif

        // --- Location Service (Still needed for your position) ---
        if (!Input.location.isEnabledByUser)
        {
            statusText.text = "Error: Location not enabled by user.";
            yield break;
        }

        statusText.text = "Starting Location Service...";
        Input.location.Start();

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (maxWait < 1 || Input.location.status == LocationServiceStatus.Failed)
        {
            statusText.text = "Error: Unable to determine device location.";
            yield break;
        }

        // --- Compass Service ---
        statusText.text = "Starting Compass...";
        Input.compass.enabled = true;
        yield return new WaitForSeconds(1);

        servicesReady = true; // All services are now ready to use

        // --- INITIAL MARKER PLACEMENT ---
        PlaceOrUpdateMarker();
    }

    // The GPSOffsetInMeters function is no longer needed with this method,
    // so it has been removed to keep the code clean.
}