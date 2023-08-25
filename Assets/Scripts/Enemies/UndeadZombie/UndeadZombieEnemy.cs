using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UndeadZombieEnemy : Enemy
{
    protected override event Action<float, Vector3> OnChildEnemyHit;

    [Header("Undead Zombie Properties")]
    [SerializeField] private float playerScannerStopRadius = 1f;
    [SerializeField] private float attackReloadTime = 1f;
    [SerializeField] private float attackRadius = 1f;

    private Coroutine attackCoroutine = null;
    private bool canAttack = true;

    // Update is called once per frame
    private void Update()
    {
        if(target && !enemyFazed)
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
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        Collider[] attackScanner = Physics.OverlapSphere(transform.position, attackRadius, playerLayer);
        if(attackScanner.Length > 0)
        {
            Vector3 impact = attackScanner[0].transform.position - transform.position;
            OnChildEnemyHit?.Invoke(strengthStat.statValue, impact.normalized * attackPushBackMulitplier);
        }
        yield return new WaitForSeconds(attackReloadTime);
        attackCoroutine = null;
        canAttack = true;
    }
}
