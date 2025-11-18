using UnityEngine;
using UnityEngine.Android;
using System.Collections;

public class GPSManager : MonoBehaviour
{
    public bool isReady;

    public double latitude;
    public double longitude;

    public float accuracy;
    public float speed;
    public float totalDistance;

    public float updateRate = 1f;

    public MapTileLoader mapTileLoader;

    int lastX, lastY;

    IEnumerator Start()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1f);
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("GPS DESACTIVADO");
            yield break;
        }

        Input.location.Start(1f, 0.5f);

        int wait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && wait > 0)
        {
            wait--;
            yield return new WaitForSeconds(1f);
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("GPS no inició.");
            yield break;
        }

        isReady = true;
        UpdateGPSData();

        // Cargar primer tile
        UpdateMapTile();

        StartCoroutine(GPSLoop());
    }

    IEnumerator GPSLoop()
    {
        while (true)
        {
            UpdateGPSData();
            UpdateMapTile();
            yield return new WaitForSeconds(updateRate);
        }
    }

    void UpdateGPSData()
    {
        LocationInfo data = Input.location.lastData;

        latitude = data.latitude;
        longitude = data.longitude;
        accuracy = data.horizontalAccuracy;
    }

    void UpdateMapTile()
    {
        int x = mapTileLoader.LonToTileX(longitude, mapTileLoader.zoom);
        int y = mapTileLoader.LatToTileY(latitude, mapTileLoader.zoom);

        if (x != lastX || y != lastY)
        {
            lastX = x;
            lastY = y;

            mapTileLoader.LoadTile(latitude, longitude);
        }
    }
}
