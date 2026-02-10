using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour,IDamagable
{
    [Header("Componenent")]
    [SerializeField]Rigidbody rb;
    [SerializeField]AttackController controller;
    [SerializeField]Animator animator;
    [SerializeField]Renderer mesh;
    [Header("Variable")]
    [SerializeField]float moveForce;
    [SerializeField]float maxSpeed;
    [SerializeField]float rotationSpeed;
    private float horizontal;
    private float vertical;
    private Vector3 moveDir;
    [Header("Health")]
    [SerializeField]int maxHealth=100;
    [SerializeField]float currentHealth;

    private bool isDead=false;
    private Color originalColor;


    void Start()
    {   
        originalColor=mesh.material.color;
        currentHealth=maxHealth;
        UIManager.instance.UpdatePlayerHealth(currentHealth,maxHealth);
    }
    void Update()
    {
        if(!GameManager.instance.IsGamePlayAllowed()||isDead)return;

        if(InputManager.isFireAttackPressed)
            controller.Fire();
        if(InputManager.isTailAttackPressed)
           controller.Tail();
        if(InputManager.isFlyAttackPreesed)
            controller.Fly();
    }


    void Move()
    {
        horizontal=InputManager.moveInput.x;
        vertical=InputManager.moveInput.y;

        moveDir=new Vector3(horizontal,0f,vertical);
        rb.AddForce(moveDir * moveForce, ForceMode.Acceleration);

        // Clamp max speed
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            rb.linearVelocity = flatVel.normalized * maxSpeed;
        }

         if (flatVel.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatVel);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }

    public void TakeDamage(float amount)
    {
        if(isDead)return;
        
        currentHealth-=amount;
        StartCoroutine(HitFlash());
        UIManager.instance.UpdatePlayerHealth(currentHealth,maxHealth);

        if (currentHealth <= 0)
        {   
            currentHealth=0;
            isDead=true;
            animator.SetTrigger("Die");
            GameManager.instance.ChangeGameState(GameState.GameOver);
            GameManager.instance.OnCharecterDied(true);// true means player
        }
    }
    IEnumerator HitFlash()
    {
        mesh.material.color=Color.red;
        yield return new WaitForSeconds(0.15f);
        mesh.material.color=originalColor;
    }

  
}
