using System;
using System.Collections;
using UnityEngine;

public class EnemyAIController : MonoBehaviour, IDamagable
{
    [Header("Components")]
    [SerializeField] Rigidbody rb;
    [SerializeField] AttackController attackController;
    [SerializeField] Transform targetTransform;
    [SerializeField]Animator animator;
    [SerializeField]Renderer mesh;

    [Header("Movement")]
    [SerializeField] float moveForce = 10f;
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float rotationSpeed = 5f;

    [Header("Combat")]
    [SerializeField] int maxHealth = 100;
    [SerializeField] float stoppingDistance = 3f;
    [SerializeField] float chaseRange = 15f;
    [SerializeField] float attackCooldown = 2f;
    private bool canMove=true;

    private float currentHealth;
    private EnemyState currentState;
    private bool isDead = false;
    private Color originalColor;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody>();
        currentHealth = maxHealth;
        originalColor=mesh.material.color;
    }

    void Start()
    {
        if (!targetTransform)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) targetTransform = player.transform;
        }

        StartCoroutine(StateMachine());
        UIManager.instance.UpdateEnemyHealth(currentHealth,maxHealth);
    }

    void FixedUpdate()
    {

        if (!GameManager.instance.IsGamePlayAllowed() || isDead)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        if (currentState == EnemyState.Chase && !isDead && canMove )
        {
            MoveTowardsTarget();
        }
        if (DistanceToTarget() <= stoppingDistance)
        {
            animator.SetFloat("Speed", 0f);
        }
    }

   

    IEnumerator StateMachine()
    {   
        
        currentState = EnemyState.Idle;

        while (!isDead)
        {
            if (!GameManager.instance.IsGamePlayAllowed())
            {
                yield return null;
                continue;
            }

            switch (currentState)
            {
                case EnemyState.Idle:
                    yield return StartCoroutine(IdleState());
                    break;

                case EnemyState.Chase:
                    yield return StartCoroutine(ChaseState());
                    break;

                case EnemyState.Attack:
                    yield return StartCoroutine(AttackState());
                    break;

                case EnemyState.Cooldown:
                    yield return StartCoroutine(CooldownState());
                    break;
            }

            yield return null;
        }

        // Death handling
        yield return StartCoroutine(DieState());
    }

   

    IEnumerator IdleState()
    {
        Debug.Log($"{name}: IDLE");

        while (currentState == EnemyState.Idle)
        {
            float distance = DistanceToTarget();

            if (distance <= chaseRange)
            {
                currentState = EnemyState.Chase;
                yield break;
            }

            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator ChaseState()
    {
        Debug.Log($"{name}: CHASE");

        while (currentState == EnemyState.Chase)
        {
            float distance = DistanceToTarget();

            // Enter attack range
            if (distance <= stoppingDistance)
            {
                StopMovement();
                currentState = EnemyState.Attack;
                yield break;
            }

            // Lost target
            if (distance > chaseRange)
            {
                StopMovement();
                currentState = EnemyState.Idle;
                yield break;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator AttackState()
    {
        Debug.Log($"{name}: ATTACK");

        StopMovement();

        float distance = DistanceToTarget();
        AttackBase ability = attackController.GetBestAbility(distance);

        if (ability == null)
        {
            Debug.LogWarning($"{name}: No valid ability found");
            currentState = EnemyState.Cooldown;
            yield break;
        }

        // Lock rotation toward target
        LookAtTarget();

        // Execute the attack
        attackController.SetAttackingStatus(true);
        yield return StartCoroutine(attackController.ExecuteAbility(ability));
        attackController.SetAttackingStatus(false);

        Debug.Log($"{name}: Attack complete");

        // Go to cooldown
        currentState = EnemyState.Cooldown;
    }

    IEnumerator CooldownState()
    {
        Debug.Log($"{name}: COOLDOWN");

        yield return new WaitForSeconds(attackCooldown);

        // Check distance after cooldown
        float distance = DistanceToTarget();

        if (distance <= stoppingDistance)
        {
            currentState = EnemyState.Attack;
        }
        else if (distance <= chaseRange)
        {
            currentState = EnemyState.Chase;
        }
        else
        {
            currentState = EnemyState.Idle;
        }
    }

    IEnumerator DieState()
    {
        Debug.Log($"{name}: DEAD");

        StopMovement();
        enabled = false;

        animator.SetTrigger("Die");
        GameManager.instance.ChangeGameState(GameState.GameOver);
        GameManager.instance.OnCharecterDied(false);// true means player
        yield return new WaitForSeconds(3f);

        Destroy(gameObject);
    }

    //Move

    void MoveTowardsTarget()
    {
        if (!targetTransform) 
        {
            animator.SetFloat("Speed", 0f);
            return;
        }
        if (DistanceToTarget() <= stoppingDistance)
        {
            return;
        }
        // Direction (ignore Y)
        Vector3 direction = targetTransform.position - transform.position;
        
        direction.y = 0;

        if (direction.sqrMagnitude < 0.01f)
        {
            animator.SetFloat("Speed", 0f);
            return;
        }

        Vector3 moveDir = direction.normalized;

        // Apply movement force
        rb.AddForce(moveDir * moveForce, ForceMode.Acceleration);

        // Get horizontal velocity
        Vector3 flatVelocity = rb.linearVelocity;
        flatVelocity.y = 0;

        // Clamp speed
        if (flatVelocity.magnitude > maxSpeed)
        {
            Vector3 clampedVelocity = flatVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(clampedVelocity.x, rb.linearVelocity.y, clampedVelocity.z);
            flatVelocity = clampedVelocity;
        }

        
        float normalizedSpeed = flatVelocity.magnitude / maxSpeed;
        animator.SetFloat("Speed", normalizedSpeed);

        // Rotate toward movement direction
        if (flatVelocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatVelocity);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }


    void StopMovement()
    {
        animator.SetFloat("Speed", 0f);
        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); // Keep Y for gravity
        rb.angularVelocity = Vector3.zero;
    }

    void LookAtTarget()
    {
        if (!targetTransform) return;

        Vector3 direction = targetTransform.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = targetRotation;
        }
    }

    float DistanceToTarget()
    {
        if (!targetTransform) return Mathf.Infinity;
        return Vector3.Distance(transform.position, targetTransform.position);
    }

    //iDamagable

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        StartCoroutine(HitFlash());
        UIManager.instance.UpdateEnemyHealth(currentHealth,maxHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            isDead = true;
            currentState = EnemyState.Die;
            
        }
    }

    IEnumerator HitFlash()
    {
        mesh.material.color=Color.red;
        yield return new WaitForSeconds(0.15f);
        mesh.material.color=originalColor;
    }

   
    // Debug Visualization

    void OnDrawGizmosSelected()
    {
        // Chase range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);

        // Line to target
        if (targetTransform)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, targetTransform.position);
        }
    }
}

public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Cooldown,
    Die
}