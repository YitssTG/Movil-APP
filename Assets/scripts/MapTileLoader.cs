using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class MapTileLoader : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public int zoom = 18;

    string tileURL = "https://tile.openstreetmap.org/{0}/{1}/{2}.png";

    public int currentX, currentY;

    public void LoadTile(double lat, double lon)
    {
        currentX = LonToTileX(lon, zoom);
        currentY = LatToTileY(lat, zoom);

        string url = string.Format(tileURL, zoom, currentX, currentY);
        StartCoroutine(DownloadTile(url));
    }

    IEnumerator DownloadTile(string url)
    {
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Texture2D tex = DownloadHandlerTexture.GetContent(www);
            meshRenderer.material.mainTexture = tex;
        }
        else
        {
            Debug.LogError("Error cargando tile: " + www.error);
        }
    }

    public int LonToTileX(double lon, int zoom)
    {
        return (int)((lon + 180.0) / 360.0 * (1 << zoom));
    }

    public int LatToTileY(double lat, int zoom)
    {
        float rad = (float)(lat * Mathf.Deg2Rad);

        return (int)(
            (1.0 - Mathf.Log(Mathf.Tan(rad) + 1f / Mathf.Cos(rad)) / Mathf.PI)
            / 2.0 * (1 << zoom)
        );
    }
}
