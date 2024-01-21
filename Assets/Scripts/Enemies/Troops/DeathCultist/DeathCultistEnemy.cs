using System.Collections;
using UnityEngine;
using System;
using DG.Tweening;

public class DeathCultistEnemy : Enemy
{
    //protected override event Action<float, Vector3> OnChildEnemyHit;

    [Header("Death Cultist Properties")]
    [SerializeField] private float playerScannerGoBackRadius = 1f;
    [SerializeField] private float attackReloadTime = 1f;
    [SerializeField] private GameObject attackProjectilePrefab;

    private Coroutine attackCoroutine = null;
    private bool canAttack = true;

    // Update is called once per frame
    private void Update()
    {
        if(target && !enemyFazed && !SceneController.GamePaused)
        {
            float dist = Vector3.Distance(transform.position, target.position);
            if(dist <= playerScannerGoBackRadius)
            {
                // go back
                targetPosition = transform.position + (transform.position - target.position).normalized * dist * 5;
            }
            else
            {
                targetPosition = target.position;
            }
            if(canAttack)
            {
                // start attack
                attackCoroutine ??= StartCoroutine(AttackRoutine());
                canAttack = false;
            }

            canAttack = CanMove;
        }
    }

    private IEnumerator AttackRoutine()
    {
        // shoot knive
        EnemyProjectile kniveProjectile = Instantiate(attackProjectilePrefab, transform.position, Quaternion.identity).GetComponent<EnemyProjectile>();
        kniveProjectile.transform.DOLookAt(target.position, 0);
        kniveProjectile.OnPlayerHit += ProjectileHitPlayer;
        kniveProjectile.OnProjectileHit += DestroyProjectile;
        yield return new WaitForSeconds(attackReloadTime);
        attackCoroutine = null;
        canAttack = true;
    }

    private void ProjectileHitPlayer(Vector3 impactDirection)
    {
        EnemyHit hit = new(strengthStat.statValue, impactDirection * attackPushBackMulitplier);
        //OnChildEnemyHit?.Invoke(strengthStat.statValue, impactDirection * attackPushBackMulitplier);
    }
    private void DestroyProjectile(GameObject projectileObject)
    {
        EnemyProjectile kniveProjectile = projectileObject.GetComponent<EnemyProjectile>();
        kniveProjectile.OnPlayerHit -= ProjectileHitPlayer;
        kniveProjectile.OnProjectileHit -= DestroyProjectile;
        Destroy(projectileObject, 0.05f);
    }

}
