using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float lastAttackTime = 0f;
    [SerializeField] private float nextattackTime = 1.0f;
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private LayerMask enemyLayer;
    private CharacterController controller;

    [Header("Shooting")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootCooldown = 0.25f;

    private Health health;
    private float nextShootTime;
    private BulletPool bulletPool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        bulletPool = GetComponent<BulletPool>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.currentState != GameStates.Playing) return;
        Move();

        /*if(Input.GetKeyDown(KeyCode.Space) && Time.time >= nextattackTime)
        {
            Attack();
            //nextattackTime = Time.time + attackCooldown;
        }*/

        if (Input.GetMouseButton(0) && Time.time >= nextShootTime)
            Shoot();
    }

    private void Move()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        controller.Move(input * moveSpeed * Time.deltaTime);

        if (input != Vector3.zero)
        {
            transform.forward = input;
        }
    }

    private void Shoot()
    {
        nextShootTime = Time.time + shootCooldown;

        Vector3 dir = GetAimDirection();
        transform.forward = dir;
        bulletPool.Spawn(firePoint.position, Quaternion.LookRotation(dir), health);
    }

    private Vector3 GetAimDirection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane aimPlane = new Plane(Vector3.up, firePoint.position);

        if (aimPlane.Raycast(ray, out float enter))
        {
            Vector3 dir = ray.GetPoint(enter) - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                return dir.normalized;
        }

        return transform.forward;
    }

    private readonly HashSet<Collider> damagedEnemies = new HashSet<Collider>();

    private void Attack()
    {
        Debug.Log("Player attacked!");

        nextattackTime = Time.time + attackCooldown;

        Vector3 center = transform.position + transform.forward * attackRange;
        Collider[] hitColliders = Physics.OverlapSphere(center, attackRadius, enemyLayer);

        Debug.Log($"Number of enemies hit: {hitColliders.Length}");

        damagedEnemies.Clear();

        Debug.Log($"Damaged enemies cleared. Count: {damagedEnemies.Count}");

        foreach (Collider hitCollider in hitColliders)
        {
            Debug.Log($"Processing hit on {hitCollider.name}. Damaged enemies count: {damagedEnemies.Count}");

            //damagedEnemies.Add(hitCollider);
            Health enemyHealth = hitCollider.GetComponent<Health>();
            Debug.Log(enemyHealth.name);
            Debug.Log($"Hit {hitCollider.name} with attack. Enemy Health: {(enemyHealth != null ? enemyHealth.health.ToString() : "No Health Component")}");

            if (enemyHealth != null && damagedEnemies.Add(hitCollider))
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log($"Attacked {hitCollider.name} for {attackDamage} damage.");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + transform.forward * attackRange, attackRadius);
    }

    public void Respawn(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
    }
}
