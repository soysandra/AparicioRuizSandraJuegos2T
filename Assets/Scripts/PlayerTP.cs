using UnityEngine;
using System.Collections;

public class PlayerTP : MonoBehaviour
{
    public bool CanTeleport { get; private set; } = true;

    public void StartCooldown(float time)
    {
        StartCoroutine(Cooldown(time));
    }

    IEnumerator Cooldown(float time)
    {
        CanTeleport = false;
        yield return new WaitForSeconds(time);
        CanTeleport = true;
    }
}

