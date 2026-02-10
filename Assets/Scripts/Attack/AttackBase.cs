using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public abstract class AttackBase : MonoBehaviour
{
    [Header("Audio Source Sfx")]
    [SerializeField]public AudioSource sfxSource;
    
    public AttackSO abilitiesData;
    public LayerMask hitMask;
    [HideInInspector]public bool isCoolDown;
    [SerializeField]Image coolDownImage;
    public Animator anim;

    public void TryAttack()
    {
        if(isCoolDown)return;

        Attack();
        StartCoroutine(HandleCoolDown());

    }
    public abstract void Attack();
    
    IEnumerator HandleCoolDown()
    {
       
        isCoolDown = true;

        float timer = abilitiesData.coolDownTime;
        float max = timer;

        if (coolDownImage)
        {
            coolDownImage.fillAmount = 1f;
            coolDownImage.enabled = true;
        }

        while (timer > 0f)
        {
            timer -= Time.deltaTime;

            if (coolDownImage)
                coolDownImage.fillAmount = timer / max;

            yield return null;
        }

        if (coolDownImage)
        {
            coolDownImage.fillAmount = 0f;
            coolDownImage.enabled = false;
        }

        isCoolDown = false;
    }
}

