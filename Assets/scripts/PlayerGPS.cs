using UnityEngine;

public class PlayerGPS : MonoBehaviour
{
    public GPSManager gps;

    void Update()
    {
        if (!gps.isReady) return;

        // EL PLAYER SIEMPRE AL CENTRO (Pokémon GO)
        transform.position = Vector3.zero;
    }
}
