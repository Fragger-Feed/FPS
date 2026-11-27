using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class pipe_projectile : MonoBehaviour
{
    public float speed;
    public float damage;
    public int amountOfBounces;
    public GameObject target;

    public PlayerController player;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Vector3 direction = Vector3.zero;
        if (target != null)
            direction = (target.transform.position - transform.position).normalized;

        Vector3 velocity = rb.linearVelocity;
        Vector3 targetVelocity = direction * 80;
        Vector3 newVelocity = Vector3.MoveTowards(new Vector3(velocity.x, velocity.y, velocity.z), new Vector3(targetVelocity.x, targetVelocity.y, targetVelocity.z), speed * Time.deltaTime);

        velocity.x = newVelocity.x;
        velocity.y = newVelocity.y;
        velocity.z = newVelocity.z;

        Vector3.Max(velocity, new Vector3(100, 100, 100));

        print(velocity);

        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == target)
        {
            target = player.gameObject;
        }

        if (other == player.gameObject && target == player.gameObject)
        {
            Destroy(gameObject);
        }
    }
}