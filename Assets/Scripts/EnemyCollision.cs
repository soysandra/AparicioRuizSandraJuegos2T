using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    void Start()
    {
        int enemyLayer = LayerMask.NameToLayer("Enemy");

        // Evita que los enemigos choquen entre sí
        Physics2D.IgnoreLayerCollision(enemyLayer, enemyLayer, true);
    }
}
