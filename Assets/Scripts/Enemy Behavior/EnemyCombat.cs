using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    private float lastAttackTime = -Mathf.Infinity;
    public CharacterStats stats;
    protected Health health;

    protected bool isDead = false;
    public bool isStunned = false;

    protected Transform player;


    protected virtual void Start()
    {
        health = GetComponent<Health>();
        health.onDeath += onDeath;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void onDeath()
    {
        if (isDead) return;
        isDead = true;

        Currency playerCurrency = player.GetComponent<Currency>();
        if (playerCurrency != null)
        {
            playerCurrency.AddMoney(stats.money);
        }

        GetComponent<EnemyMovement>().MovementDeath();
    }

    protected bool CanAttack(float distanceToPlayer)
    {
        return distanceToPlayer <= stats.attackRange && Time.time >= lastAttackTime + stats.attackCooldown && !isDead && !isStunned;
    }

    protected void TriggerAttack(){

        lastAttackTime = Time.time; 
    }

}
