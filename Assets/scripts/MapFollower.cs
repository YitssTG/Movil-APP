using UnityEngine;

public class MapFollower : MonoBehaviour
{
    public Transform player;

    public float followHeight = 0f;  // Altura opcional

    void Update()
    {
        if (player == null) return;

        // El mapa siempre debajo del player (Pokémon GO)
        transform.position = new Vector3(
            player.position.x,
            followHeight,
            player.position.z
        );
    }
}
