using UnityEngine;

[CreateAssetMenu(fileName ="Ability",menuName ="New Ability")]
public class AttackSO : ScriptableObject
{
    public string attackName;
    public float coolDownTime;
    public float damage;

    [Header("Optional")]
    public float range;
    public float duration;

    public AudioClip attackSFX;

}
