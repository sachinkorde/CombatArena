using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private int health = 100;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attackCooldown = 1f;
    //[SerializeField] private LayerMask playerLayer;
    [SerializeField] private float nextAttackTime = 1.0f;

    private Health playerHealth;

    private void Awake()
    {
        playerHealth = player.GetComponent<Health>();
    }

    void Update()
    {
        if(GameManager.Instance.currentState != GameStates.Playing) return;

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        if (Vector3.Distance(transform.position, player.position) <= attackRange && Time.time >= nextAttackTime)
        {
            AttackPlayer();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void AttackPlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log($"Enemy attacked player for {attackDamage} damage.");
        }
    }
}
