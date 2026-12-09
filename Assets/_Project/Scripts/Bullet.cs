using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 5;
    [SerializeField] private float lifetime = 3f;

    private Health owner;
    private bool hasHit;

    public void Init(Health shooter)
    {
        owner = shooter;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (GameManager.Instance.currentState != GameStates.Playing)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || other.GetComponent<Bullet>() != null) return;

        Health target = other.GetComponentInParent<Health>();
        if (target != null && target == owner) return;

        hasHit = true;
        if (target != null)
            target.TakeDamage(damage);

        Destroy(gameObject);
    }
}