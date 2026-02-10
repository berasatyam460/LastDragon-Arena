using UnityEngine;
using System.Collections;

public class FireAbility : AttackBase
{
    [Header("References")]
    public Transform mouth;        // dragon mouth position
    [SerializeField]bool isDebugActive;
    bool lastHitDetected;
    public GameObject fireVFX;

    [Header("Fire Shape")]
    public float width = 2f;       // fire width
    public float height = 2f;      // fire height
    public float tickRate = 0.25f;

    public override void Attack()
    {
        anim.SetTrigger("Fire");
        StartCoroutine(FireRoutine());
        SoundManager.instance.PlayOneShot(sfxSource,abilitiesData.attackSFX);
    }

    IEnumerator FireRoutine()
    {
       
        fireVFX.SetActive(true);

        float elapsed = 0f;
        while (elapsed < abilitiesData.duration)
        {

            DealDamage();
            elapsed += tickRate;
            yield return new WaitForSeconds(tickRate);
        }
        lastHitDetected = false;
        fireVFX.SetActive(false);
        
    }

    void DealDamage()
    {
        // Box center is HALF WAY in front of mouth
        Vector3 center =
            mouth.position + mouth.forward * (abilitiesData.range * 0.5f);

        Vector3 halfExtents = new Vector3(
            width * 0.5f,
            height * 0.5f,
            abilitiesData.range * 0.5f
        );

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            mouth.rotation,
            hitMask
        );

        foreach (Collider hit in hits)
        {
            Debug.Log("hit item name"+hit);
           

            IDamagable damagable=hit.GetComponent<IDamagable>();
            //damagable.TakeKnockback(transform);
                if(damagable!=null)
                    damagable.TakeDamage(abilitiesData.damage);
                    
                lastHitDetected = true;
        }
    }

    private void OnDrawGizmos() 
    {
       if (!isDebugActive || !mouth || abilitiesData == null) return;

        Vector3 center =
            mouth.position + mouth.forward * (abilitiesData.range * 0.5f);

        Vector3 size = new Vector3(width, height, abilitiesData.range);

        Gizmos.color = lastHitDetected ? Color.green : Color.red;
        Gizmos.matrix = Matrix4x4.TRS(center, mouth.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, size);
    }
}

