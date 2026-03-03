using UnityEngine;

public class Passage : MonoBehaviour
{
    public Transform connection;
    public float cooldownTime = 0.2f; // Tiempo para evitar teletransporte doble

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerTP cooldown = other.GetComponent<PlayerTP>();
        if (cooldown == null) return;

        // Si el jugador aún está en cooldown, no teletransportar
        if (cooldown.CanTeleport == false) return;

        // Teletransportar
        Vector3 position = other.transform.position;
        position.x = connection.position.x;
        position.y = connection.position.y;
        other.transform.position = position;

        // Activar cooldown
        cooldown.StartCooldown(cooldownTime);
    }
}
