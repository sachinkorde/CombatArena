using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float lastAttackTime = 0f;
    [SerializeField] private float nextattackTime = 0f;
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private LayerMask enemyLayer;
    private CharacterController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.currentState != GameStates.Playing) return;
        Move();

        if(Input.GetKeyDown(KeyCode.Space) && Time.time >= nextattackTime)
        {
            Attack();
            nextattackTime = Time.time + attackCooldown;
        }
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

    private void Attack()
    {
        nextattackTime = Time.time + attackCooldown;

        Vector3 center = transform.position + transform.forward * attackRange;
        Collider[] hitColliders = Physics.OverlapSphere(center, attackRadius, enemyLayer);

        foreach (Collider hitCollider in hitColliders)
        {
            Health enemyHealth = hitCollider.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + transform.forward * attackRange, attackRadius);
    }
}
