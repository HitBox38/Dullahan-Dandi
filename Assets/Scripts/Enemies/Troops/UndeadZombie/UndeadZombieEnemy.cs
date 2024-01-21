using System.Collections;
using UnityEngine;
using System;

public class UndeadZombieEnemy : Enemy
{
    //protected override event Action<float, Vector3> OnChildEnemyHit;

    [Header("Undead Zombie Properties")]
    [SerializeField] private float playerScannerStopRadius = 1f;
    [SerializeField] private float attackReloadTime = 1f;
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private Vector3 attackColliderOffset = Vector3.zero;

    private Coroutine attackCoroutine = null;
    private bool canAttack = true;

    // Update is called once per frame
    private void Update()
    {
        if(target && !enemyFazed && !SceneController.GamePaused)
        {
            if(Vector3.Distance(transform.position, target.position) <= playerScannerStopRadius && canAttack)
            {
                // start attack
                CanMove = false;
                attackCoroutine ??= StartCoroutine(AttackRoutine());
                canAttack = false;
            }
            else
            {
                CanMove = true;
                targetPosition = target.position;
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        Collider[] attackScanner = Physics.OverlapSphere(transform.position + attackColliderOffset, attackRadius, playerLayer);
        if(attackScanner.Length > 0)
        {
            Vector3 impact = attackScanner[0].transform.position - transform.position;
            //OnChildEnemyHit?.Invoke(strengthStat.statValue, impact.normalized * attackPushBackMulitplier);
            EnemyHit hit = new(strengthStat.statValue, impact.normalized * attackPushBackMulitplier);
        }
        yield return new WaitForSeconds(attackReloadTime);
        attackCoroutine = null;
        canAttack = true;
    }

#if UNITY_EDITOR

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + attackColliderOffset, attackRadius);
    }

#endif

}
