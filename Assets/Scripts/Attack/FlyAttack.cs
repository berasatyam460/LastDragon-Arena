using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FlyAttack : AttackBase
{
    [Header("Wind Splash")]
    public float splashRadius = 4f;
    
    public GameObject windVFX;

    [SerializeField] protected Rigidbody rb;

    [SerializeField] bool isDebugActive;
    private bool lastHitDetected;
    private Vector3 splashCenter;
    [SerializeField] Transform windStartPos;

    [SerializeField] private float splashInterval = 1f;

    [Header("Splash Forward Movement")]
    [SerializeField] private float splashForwardSpeed = 6f;
    [SerializeField] private float maxSplashForwardDistance = 5f;
    private float currentForwardOffset;
    private HashSet<IDamagable> damagedTargets = new HashSet<IDamagable>();
    
    public bool isFlying { get; private set; }

    public override void Attack()
    {
        if (isFlying) return; // Prevent spam during flight
        
        anim.SetTrigger("Fly");
        StartCoroutine(FlyRoutine());

    }

    IEnumerator FlyRoutine()
    {
        isFlying = true;
        yield return new WaitForSeconds(0.5f);

        // Lift dragon into air
        rb.linearVelocity = transform.up * 10;

        yield return new WaitForSeconds(abilitiesData.duration * 0.5f);

        float elapsedAirTime = 0f;
        float splashTimer = 0f;

        // --- AIRBORNE LOOP ---
        while (elapsedAirTime < abilitiesData.duration)
        {
            elapsedAirTime += Time.deltaTime;
            splashTimer += Time.deltaTime;

            if (splashTimer >= splashInterval)
            {
                splashTimer = 0f;
                currentForwardOffset = 0f;
                
                SoundManager.instance.PlayOneShot(sfxSource,abilitiesData.attackSFX);
                damagedTargets.Clear();
                // Activate VFX
                if (windVFX)
                {
                    windVFX.transform.position = windStartPos.position;
                    windVFX.SetActive(true);

                    ParticleSystem ps = windVFX.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        ps.Clear();
                        ps.Play();
                    }
                }

                
                lastHitDetected = false;

                float slashDuration = 1f;
                float slashElapsed = 0f;

                while (slashElapsed < slashDuration)
                {
                    slashElapsed += Time.deltaTime;

                    currentForwardOffset += splashForwardSpeed * Time.deltaTime;
                    currentForwardOffset = Mathf.Min(currentForwardOffset, maxSplashForwardDistance);

                    if (windVFX)
                    {
                        windVFX.transform.position = windStartPos.position + transform.forward * currentForwardOffset;
                    }

                    splashCenter = transform.position + transform.forward * currentForwardOffset;
                    DealSplashDamage();

                    yield return null;
                }

                if (windVFX)
                {
                    windVFX.SetActive(false);
                }

                
                lastHitDetected = false;
            }

            yield return null;
        }

        // Cleanup
        if (windVFX)
        {
            windVFX.SetActive(false);
        }

        anim.SetTrigger("Land");
        rb.linearVelocity = -transform.up * 10f;
        
        // Wait for landing animation before allowing new attacks
        yield return new WaitForSeconds(0.5f);
        
        isFlying = false;
    }

   void DealSplashDamage()
{
    Collider[] hits = Physics.OverlapSphere(splashCenter, splashRadius, hitMask);

    foreach (Collider hit in hits)
    {
        IDamagable damagable = hit.GetComponent<IDamagable>();
        if (damagable == null) continue;

        if (damagedTargets.Contains(damagable))
            continue;
        

        damagable.TakeDamage(abilitiesData.damage);
        damagedTargets.Add(damagable);
        lastHitDetected = true;
    }
}


    void OnDrawGizmos()
    {
        if (!isDebugActive) return;

        Gizmos.color = lastHitDetected ? Color.green : Color.red;
        Gizmos.DrawWireSphere(splashCenter, splashRadius);
    }
}