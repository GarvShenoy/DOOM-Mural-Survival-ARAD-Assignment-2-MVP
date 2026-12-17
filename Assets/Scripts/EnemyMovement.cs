//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private EnvironmentManager environmentManager;
    private PlayerHealth playerHealth;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float attackDistance = 0.8f;

    [Header("Attack Settings")]
    [SerializeField] private float attackInterval = 1.5f;

    [Header("Visual References")]
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private EnemyBillboard enemyBillboard;

    private Vector3 floorNormal;
    private float nextAttackTime;

    public void Initialize(
        EnvironmentManager manager,
        PlayerHealth health,
        Camera arCamera)
    {
        environmentManager = manager;
        playerHealth = health;

        if (environmentManager != null &&
            environmentManager.SelectedPlane != null)
        {
            floorNormal =
                environmentManager.SelectedPlane.transform.up;
        }

        if (enemyBillboard != null)
        {
            enemyBillboard.Initialize(
                arCamera,
                environmentManager.SelectedPlane.transform);
        }
    }

    private void Update()
    {
        if (environmentManager == null ||
            playerHealth == null ||
            !environmentManager.AreaReady ||
            playerHealth.IsGameOver)
        {
            SetMoving(false);
            return;
        }

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector3 targetPosition =
            environmentManager.PlayerGroundPosition;

        Vector3 direction =
            targetPosition - transform.position;

        direction =
            Vector3.ProjectOnPlane(direction, floorNormal);

        float distance = direction.magnitude;

        if (distance <= attackDistance)
        {
            SetMoving(false);
            AttackPlayer();
            return;
        }

        SetMoving(true);

        direction.Normalize();

        transform.position +=
            direction * moveSpeed * Time.deltaTime;

        transform.rotation =
            Quaternion.LookRotation(direction, floorNormal);
    }

    private void SetMoving(bool moving)
    {
        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", moving);
    }

    private void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackInterval;

        playerHealth.TakeDamage();

        Debug.Log("Enemy attacked the player!");
    }
}
