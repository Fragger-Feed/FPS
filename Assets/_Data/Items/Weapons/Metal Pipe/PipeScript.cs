using System.Data;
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
        weaponAnimator.SetTrigger("Throw");
    }

    public void ThrowThePipe()
    {
        GameObject projectile = Instantiate(projectilePrefab, transform.position + new Vector3(0, 0.7f, 0), cameraPos.rotation);

        Vector3 throwDirection = cameraPos.forward * 50;
        projectile.GetComponent<Rigidbody>().linearVelocity = throwDirection;

        pipe_projectile projectileScript = projectile.GetComponent<pipe_projectile>();
        projectileScript.damage = CalculateCritDamage(data.rangedDamage);
        projectileScript.player = player;
        /*projectileScript.amountOfBouncesLeft*/

        Collider[] targets = Physics.OverlapBox(cameraPos.position + cameraPos.rotation * new Vector3(0, 0, 25), new Vector3(3, 3, 50), cameraPos.rotation, LayerMask.GetMask("Enemy"));
        if (targets.Length > 0)
        {
            projectileScript.target = targets[0].gameObject;
        }
        else
        {
            GameObject emptyTargey = new GameObject("EmptyTarget");
            emptyTargey.transform.position = cameraPos.position + cameraPos.forward * 25;
            emptyTargey.AddComponent<BoxCollider>().isTrigger = true;

            projectileScript.target = emptyTargey;

            Destroy(emptyTargey, 10);
        }
        gameObject.SetActive(false);
    }
}