using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class pipe_projectile : MonoBehaviour
{
    public float speed;
    public float damage;
    public int amountOfBouncesLeft;
    public GameObject target;

    public PlayerController player;

    private Rigidbody rb;

    private float flyTime;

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

        Vector3.Max(velocity, new Vector3(80, 80, 80));

        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        EntityStates entity = other.GetComponent<EntityStates>();

        if (entity != null)
        {
            entity.Damage(false, damage, null);
        }

        if (other.gameObject == target)
        {
            if (amountOfBouncesLeft > 0)
            {
            }

            target = player.gameObject;
        }

        if (other.gameObject == player.gameObject && target == player.gameObject)
        {
            player.playerInventory.currentWeapon.gameObject.SetActive(true);
            Destroy(gameObject);
        }
    }
}