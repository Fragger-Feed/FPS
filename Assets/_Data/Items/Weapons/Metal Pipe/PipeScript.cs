using UnityEngine;

public class PipeScript : WeaponScript
{
    public GameObject projectilePrefab;

    private float cooldown;

    public override void PrimaryFire()
    {
        PerformMelee();
    }

    public override void PerformMelee()
    {
        base.PerformMelee();
    }

    public override void HitCheck()
    {
        if (didHit)
            return;

        Vector3 center = cameraPos.position + cameraPos.rotation * data.meleeHitPoint;
        Collider[] hit = Physics.OverlapBox(center, data.meleeHitArea / 2, cameraPos.rotation, mask);

        foreach (var item in hit)
        {
            Debug.Log("Hit " + item.transform.name);
            bool crit;
            EntityStates enemy = item.GetComponentInParent<EntityStates>();
            if (enemy != null)
            {
                enemy.Damage(true, CalculateCritDamage(data.meleeDamage, out crit), this); if (crit) print("CRITICAL!!");
                enemy.enemyScript.lastPlayerAttackTime = lastHitTime;
            }
        }
        didHit = true;
    }

    public override void SecondaryFire()
    {
        GameObject projectile = Instantiate(projectilePrefab);

        Vector3 throwDirection = cameraPos.forward * 100;
        projectile.GetComponent<Rigidbody>().linearVelocity = throwDirection;

        pipe_projectile projectileScript = projectile.GetComponent<pipe_projectile>();
        projectileScript.damage = data.rangedDamage;
        /*projectileScript.amountOfBounces*/
    }
}