using UnityEngine;
using TMPro;

public class GPSUI : MonoBehaviour
{
    public GPSManager gps;

    public TextMeshProUGUI txtStatus;
    public TextMeshProUGUI txtCoords;
    public TextMeshProUGUI txtDistance;
    public TextMeshProUGUI txtSteps;
    public TextMeshProUGUI txtSpeed;
    public TextMeshProUGUI txtAccuracy;

    public float stepLength = 0.7f;

    void Update()
    {
        if (!gps.isReady)
        {
            txtStatus.text = "Iniciando GPS...";
            return;
        }

        txtCoords.text =
            "Lat: " + gps.latitude.ToString("F6") +
            "\nLon: " + gps.longitude.ToString("F6");

        txtDistance.text = "Distancia: " + gps.totalDistance.ToString("F2") + " m";

        int steps = (int)(gps.totalDistance / stepLength);
        txtSteps.text = "Pasos: " + steps;

        txtSpeed.text = "Velocidad: " + (gps.speed * 3.6f).ToString("F2") + " km/h";

        txtAccuracy.text = "Precisión: ±" + gps.accuracy.ToString("F1") + " m";

        txtStatus.text = gps.speed > 0.1f ? "Caminando" : "Detenido";
    }
}
