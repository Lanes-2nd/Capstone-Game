
using UnityEngine;
using System.Collections;

public class BurnEffect : MonoBehaviour
{
    private Coroutine burnCoroutine;

    public void ApplyBurn(float damagePerSecond, float duration)
    {
        if (burnCoroutine != null)
            StopCoroutine(burnCoroutine);

        burnCoroutine = StartCoroutine(
            Burn(damagePerSecond, duration)
        );
    }

    IEnumerator Burn(float damagePerSecond, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            EnemyHealth enemy = GetComponent<EnemyHealth>();

            if (enemy == null)
                yield break;

            enemy.TakeDamage(
                damagePerSecond * 0.5f,
                DamageType.Fire
            );

            yield return new WaitForSeconds(0.5f);

            elapsed += 0.5f;
        }

        burnCoroutine = null;
    }
}
