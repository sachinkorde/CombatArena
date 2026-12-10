using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 5;
    [SerializeField] private float lifetime = 3f;

    private Health owner;
    private IObjectPool<Bullet> pool;
    private float despawnTime;
    private bool isActive;

    public void Init(Health shooter, IObjectPool<Bullet> ownerPool)
    {
        owner = shooter;
        pool = ownerPool;
        despawnTime = Time.time + lifetime;
        isActive = true;
    }

    private void Update()
    {
        if (!isActive) return;

        if (GameManager.Instance.currentState != GameStates.Playing || Time.time >= despawnTime)
        {
            Despawn();
            return;
        }

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive || other.GetComponent<Bullet>() != null) return;

        Health target = other.GetComponentInParent<Health>();
        if (target != null && target == owner) return;

        if (target != null)
            target.TakeDamage(damage);

        Despawn();
    }

    private void Despawn()
    {
        isActive = false;
        pool.Release(this);
    }
}