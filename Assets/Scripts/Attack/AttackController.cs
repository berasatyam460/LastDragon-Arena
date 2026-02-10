using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackController : MonoBehaviour
{
    public AttackBase fire;
    public AttackBase tail;
    public AttackBase fly;

    private bool isAttacking;

    public bool IsAttacking => isAttacking;
    
    public void TryUse(AttackBase ability)
    {
        if (ability == null) return;
        if (isAttacking) return;
        if (ability.isCoolDown) return;

        if (fly != null && fly is FlyAttack flyAbility && flyAbility.isFlying)
            return;

        StartCoroutine(ExecuteAbility(ability));
    }

    public IEnumerator ExecuteAbility(AttackBase ability)
    {
        isAttacking = true;

        ability.TryAttack();

        //  wait for ability duration 
        yield return new WaitForSeconds(ability.abilitiesData.duration);

        isAttacking = false;
    }


    public AttackBase GetBestAbility(float distance)
    {   
        if(isAttacking)return null;

        if (fly != null && fly is FlyAttack flyAbility && flyAbility.isFlying)
        return null;
        
        List<AttackBase>validAttack=new List<AttackBase>();
        if (tail && distance <= tail.abilitiesData.range && !tail.isCoolDown)
            validAttack.Add(tail);

        if (fly && distance <= fly.abilitiesData.range && !fly.isCoolDown)
            validAttack.Add(fly);

        if (fire && distance <= fire.abilitiesData.range && !fire.isCoolDown)
            validAttack.Add(fire);


        if(validAttack.Count==0)
            return null;
       int randomAttackIndex=Random.Range(0,validAttack.Count);
       return validAttack[randomAttackIndex];
    }
    public void SetAttackingStatus(bool isAttacking)
    {
        this.isAttacking=isAttacking;
    }

    // Convenience wrappers
    public void Fire() => TryUse(fire);
    public void Tail() => TryUse(tail);
    public void Fly()  => TryUse(fly);
}
