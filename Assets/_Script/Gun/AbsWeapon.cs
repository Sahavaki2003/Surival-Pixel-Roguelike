using UnityEngine;

public abstract class AbsWeapon : MonoBehaviour
{
    protected float Damage;

    [SerializeField] protected TeamType ownerTeam;
    [SerializeField] protected WeaponData data;

    protected virtual void Awake()
    {
        Damage = data.Damage;
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        ITeamMember targetTeam = other.GetComponentInParent<ITeamMember>();

        if (targetTeam == null) return;

        // Không gây sát thương lên cùng phe
        if (targetTeam.Team == ownerTeam) return;

        IDamageable damageable = other.GetComponentInParent<IDamageable>();

        if (damageable == null) return;

        damageable.TakeDamage(Damage);

        gameObject.SetActive(false);
    }
}