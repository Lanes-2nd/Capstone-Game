
using UnityEngine;
using System;

public class Starbullet : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float destroyTime = 5f;

    private Transform target;

    public event Action OnProjectileDestroyed;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target == null)
            return;

        Vector2 direction = (
            (Vector2)target.position -
            (Vector2)transform.position
        ).normalized;

        transform.position +=
            (Vector3)(direction * moveSpeed * Time.deltaTime);
    }

    void OnDestroy()
    {
        OnProjectileDestroyed?.Invoke();
    }
}
