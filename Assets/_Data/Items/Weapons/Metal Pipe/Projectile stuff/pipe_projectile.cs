using System.Collections.Generic;
using UnityEngine;

public class pipe_projectile : MonoBehaviour
{
    public float speed;
    public float damage;
    public int amountOfBouncesLeft;
    public GameObject target;

    public PlayerController player;

    private Rigidbody rb;

    private float flyTime;

    private List<Collider> alreadyHit = new List<Collider>();

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        flyTime += Time.deltaTime;

        if (flyTime > 30)
        {
            Destroy(gameObject);
        }
        /*        if (flyTime > 1 && target == null)
                {
                    target = player.gameObject;
                }*/

        Vector3 direction = Vector3.zero;
        if (target != null)
            direction = (target.transform.position - transform.position).normalized;

        Vector3 velocity = rb.linearVelocity;
        Vector3 targetVelocity = direction * 50;
        Vector3 newVelocity = Vector3.MoveTowards(new Vector3(velocity.x, velocity.y, velocity.z), new Vector3(targetVelocity.x, targetVelocity.y, targetVelocity.z), speed * Time.deltaTime);

        velocity.x = newVelocity.x;
        velocity.y = newVelocity.y;
        velocity.z = newVelocity.z;
        /*
                Vector3.Max(velocity, new Vector3(80, 80, 80));*/

        rb.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player.gameObject && target == player.gameObject)
        {
            player.playerInventory.currentWeapon.gameObject.SetActive(true);
            Destroy(gameObject);
        }

        if (other.gameObject.name == "EmptyTarget") target = player.gameObject;

        EntityStates entity = other.GetComponentInParent<EntityStates>();

        if (entity == null) return;

        if (!alreadyHit.Contains(other))
        {
            entity.Damage(false, damage, null);
        }

        if (other.gameObject == target)
        {
            alreadyHit.Add(other);

            Collider next = amountOfBouncesLeft > 0 ? FindClosest() : null;

            if (next != null)
            {
                target = next.gameObject;
                amountOfBouncesLeft--;
            }
            else
            {
                target = player.gameObject;
            }
        }
    }

    private Collider FindClosest()
    {
        Collider[] hits = new Collider[20];

        int count = Physics.OverlapSphereNonAlloc(transform.position, 50, hits, LayerMask.GetMask("Enemy"));

        Collider closest = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            if (alreadyHit.Contains(hits[i])) ;

            float distance = Vector3.Distance(transform.position, hits[i].transform.position);
            if (distance < closestDistance && !alreadyHit.Contains(hits[i]))
            {
                closestDistance = distance;
                closest = hits[i];
            }
        }
        return closest;
    }
}