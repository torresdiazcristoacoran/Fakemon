using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Fakemon/Ability")]
public class AbilityData : ScriptableObject
{
    [field: SerializeField] public string AbilityName { get; private set; }
    [field: SerializeField] public float Damage { get; private set; }
    [field: SerializeField] public float KnockbackForce { get; private set; }
    [field: SerializeField] public float HitDistance { get; private set; }
    [field: SerializeField] public float HitRadius { get; private set; }
    [field: SerializeField] public float Range { get; private set; }
    [field: SerializeField] public float AnticipationTime { get; private set; }
    [field: SerializeField] public float Cooldown { get; private set; }
    [field: SerializeField] public float DashDistance { get; private set; }
    [field: SerializeField] public float DashDuration { get; private set; }
    [field: SerializeField] public GameObject HitEffectPrefab { get; private set; }
}
