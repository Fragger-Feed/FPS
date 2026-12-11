using System;
using UnityEngine;
using UnityEngine.Events;
using static Enemy_Script;

public class EntityStates : MonoBehaviour
{
    private int maxHealth;
    [SerializeField] private float currentHealth;

    public bool IsDead => currentHealth <= 0;

    public Enemy_Script enemyScript;
    private Enemy_DataScript enemyData;

    public WeaponScript lastHitBy;

    private UnityEvent<float> tookDamage;

    private void Awake()
    {
        enemyScript = GetComponent<Enemy_Script>();
        enemyData = enemyScript.data;

        maxHealth = enemyData.Health;
        currentHealth = maxHealth;
    }

    public void Heal(int heal)
    { currentHealth = Mathf.Min(currentHealth + heal, maxHealth); }

    public void Damage(bool melee, float damage, WeaponScript weapon)
    {
        tookDamage.Invoke(currentHealth);
        print($"took {damage} damage");
        if (weapon != null)
            lastHitBy = weapon;
        if (enemyScript != null && melee && enemyScript.canBeParried)
        {
            enemyScript.GetParried();
            print(weapon);
            if (weapon != null)
            {
                weapon.didParry = true;
                weapon.weaponAnimator.SetTrigger("Parry");
            }
        }
        if (damage == 0)
        {
            print("BUG");
        }
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            enemyScript.currentState = EnemyState.Dead;
            Die();
        }
    }

    public void Die()
    {
        Animator anim = GetComponent<Animator>();
        anim.StopPlayback();
        print($"I'm object {gameObject} and I'm dead");
        if (enemyScript.nav != null)
            enemyScript.nav.enabled = false;
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        if (rb != null)
            rb.mass = 112;
        transform.Rotate(90, 90, 90);
    }
}