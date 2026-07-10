using UnityEngine;
using System;
using System.Collections;

public class UniversalProjectile : MonoBehaviour
{
    private Vector3 targetPosition;
    private Action impactPayload;
    private GameObject impactVFX;
    private float speed;

    // Initializes the projectile's flight towards the target position, setting its speed, impact effects, and payload to execute upon impact.
    public void Fire(Vector3 startPos, Vector3 target, float travelSpeed, GameObject vfxOnHit, Action payload)
    {
        transform.position = startPos;
        targetPosition = target + new Vector3(0, 0.5f, 0); 
        speed = travelSpeed;
        impactVFX = vfxOnHit;
        impactPayload = payload;
        StartCoroutine(FlightRoutine());
    }

    // Coroutine that moves the projectile towards the target position and handles impact effects and payload execution.
    private IEnumerator FlightRoutine()
    {
        while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            if (targetPosition - transform.position != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(targetPosition - transform.position);
            }
            yield return null;
        }
        if (impactVFX != null)
        {
            Instantiate(impactVFX, targetPosition, Quaternion.identity);
        }
        impactPayload?.Invoke();
        Destroy(gameObject);
    }
}
