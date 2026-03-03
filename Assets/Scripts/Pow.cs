using UnityEngine;
using System.Collections;

public class Pow : MonoBehaviour
{
    public float stunTime = 1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        StartCoroutine(ActivatePOW());
    }

    IEnumerator ActivatePOW()
    {
        // Nuevo método recomendado por Unity
        EnemyMove[] enemies = Object.FindObjectsByType<EnemyMove>(FindObjectsSortMode.None);

        foreach (EnemyMove enemy in enemies)
            enemy.Stun(true);

        yield return new WaitForSeconds(stunTime);

        foreach (EnemyMove enemy in enemies)
        {
            enemy.Stun(false);
            enemy.ChangeDirection();
        }
    }
}

