using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float preferredDistance = 6f;
    [SerializeField] private float attackRange = 12f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private Transform firePoint;

    [Header("Bullets")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int bulletsPerBurst = 3;
    [SerializeField] private float bulletInterval = 0.2f;

    [Header("Laser")]
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private LayerMask laserHitMask;
    [SerializeField] private int laserDamage = 15;
    [SerializeField] private float laserChargeTime = 0.7f;
    [SerializeField] private float laserFireTime = 0.15f;
    [SerializeField] private float laserRange = 20f;

    private Health health;
    private float activateTime;
    private float nextAttackTime;
    private bool isAttacking;
    private bool useLaserNext;

    private BulletPool bulletPool;

    private void Awake()
    {
        health = GetComponent<Health>();
        bulletPool = GetComponent<BulletPool>();
    }

    private void Start()
    {
        activateTime = Time.time + startDelay;
        nextAttackTime = activateTime;
        laserLine.enabled = false;
    }

    public void Init(Transform target)
    {
        player = target;
    }

    private void Update()
    {
        if (GameManager.Instance.currentState != GameStates.Playing) return;
        if (Time.time < activateTime || isAttacking) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > 0.01f)
            transform.forward = toPlayer.normalized;

        if (distance > preferredDistance)
            transform.position += toPlayer.normalized * moveSpeed * Time.deltaTime;

        if (distance <= attackRange && Time.time >= nextAttackTime)
            StartCoroutine(useLaserNext ? LaserAttack() : BulletBurst());
    }

    private IEnumerator BulletBurst()
    {
        isAttacking = true;

        for (int i = 0; i < bulletsPerBurst; i++)
        {
            if (GameManager.Instance.currentState != GameStates.Playing) break;

            Vector3 dir = player.position - firePoint.position;
            dir.y = 0f;
            bulletPool.Spawn(firePoint.position, Quaternion.LookRotation(dir), health);
            //Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(dir));
            //bullet.Init(health);
            yield return new WaitForSeconds(bulletInterval);
        }

        EndAttack();
    }

    private IEnumerator LaserAttack()
    {
        isAttacking = true;

        Vector3 origin = firePoint.position;
        Vector3 dir = player.position - origin;
        dir.y = 0f;
        dir.Normalize();

        laserLine.enabled = true;
        laserLine.widthMultiplier = 0.05f;
        laserLine.SetPosition(0, origin);
        laserLine.SetPosition(1, GetLaserEnd(origin, dir));
        yield return new WaitForSeconds(laserChargeTime);

        if (GameManager.Instance.currentState == GameStates.Playing)
        {
            laserLine.widthMultiplier = 0.3f;
            laserLine.SetPosition(1, GetLaserEnd(origin, dir));

            if (Physics.Raycast(origin, dir, out RaycastHit hit, laserRange, laserHitMask))
            {
                Health target = hit.collider.GetComponentInParent<Health>();
                if (target != null)
                    target.TakeDamage(laserDamage);
            }

            yield return new WaitForSeconds(laserFireTime);
        }

        laserLine.enabled = false;
        EndAttack();
    }

    private Vector3 GetLaserEnd(Vector3 origin, Vector3 dir)
    {
        return Physics.Raycast(origin, dir, out RaycastHit hit, laserRange, laserHitMask)
            ? hit.point
            : origin + dir * laserRange;
    }

    private void EndAttack()
    {
        isAttacking = false;
        useLaserNext = !useLaserNext;
        nextAttackTime = Time.time + attackCooldown;
    }
}