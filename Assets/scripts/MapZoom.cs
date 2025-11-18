using UnityEngine;

public class MapZoom : MonoBehaviour
{
    public Camera cam;          // Cámara que mira el mapa
    public float zoomSpeed = 0.5f;
    public float minZoom = 5f;   // más cerca
    public float maxZoom = 50f;  // más lejos

    private float currentZoom;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        currentZoom = cam.orthographicSize;
    }

    void Update()
    {
#if UNITY_EDITOR
        // Zoom con scroll en PC
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed * 20f;
        }
#endif

        // -----------------------------
        // 📱 ZOOM CON PINZA (Android/iOS)
        // -----------------------------
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 t0Prev = t0.position - t0.deltaPosition;
            Vector2 t1Prev = t1.position - t1.deltaPosition;

            float prevDistance = (t0Prev - t1Prev).magnitude;
            float currentDistance = (t0.position - t1.position).magnitude;

            float difference = currentDistance - prevDistance;

            currentZoom -= difference * zoomSpeed * Time.deltaTime;
        }

        // Aplicar límites
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

        // Aplicar a la cámara
        cam.orthographicSize = currentZoom;
    }
}
