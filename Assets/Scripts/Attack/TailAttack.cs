using UnityEngine;
using System.Collections;

public class TailAttack : AttackBase
{
    [Header("References")]
    public Transform tailRoot;          // base of tail / hips


    [Header("Shape")]
    public float width = 3f;
    public float height = 2f;

    [Header("Timing")]
    public float activeTime = 0.2f;     // how long tail hit is active


    [SerializeField] bool isDebugActive;
    private bool lastHitDetected;

    public override void Attack()
    {
        anim.SetTrigger("Tail");
        StartCoroutine(TailRoutine());
        SoundManager.instance.PlayOneShot(sfxSource,abilitiesData.attackSFX);
    }

    IEnumerator TailRoutine()
    {
        
        lastHitDetected = false;

        yield return new WaitForSeconds(0.8f); // sync with animation
       
        DealDamage();

        yield return new WaitForSeconds(activeTime);

       
        lastHitDetected = false;
    }

    public void DealDamage()
    {
        //isDebugActive=true;
        lastHitDetected = false;

        // Tail usually hits slightly behind the dragon
        Vector3 center =
            tailRoot.position - tailRoot.forward * (abilitiesData.range * 0.5f);

        Vector3 halfExtents = new Vector3(
            width * 0.5f,
            height * 0.5f,
            abilitiesData.range * 0.5f
        );

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            tailRoot.rotation,
            hitMask
        );

        foreach (Collider hit in hits)
        {
            Debug.Log("Tail hit "+hit);
            IDamagable damagable=hit.GetComponent<IDamagable>();
           
           
            damagable.TakeDamage((int)abilitiesData.damage);
            lastHitDetected = true;
         
        }

       
    }

    void OnDrawGizmos()
    {
        if (!isDebugActive || !tailRoot || abilitiesData == null) return;

        Vector3 center =
            tailRoot.position - tailRoot.forward * (abilitiesData.range * 0.5f);

        Vector3 size = new Vector3(width, height, abilitiesData.range);

        Gizmos.color = lastHitDetected ? Color.green : Color.red;
        Gizmos.matrix = Matrix4x4.TRS(center, tailRoot.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, size);
    }
}
