using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Animator))]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected DamagePopup damagePopupPrefab;
    protected float health;
    protected float horizontalMoveSpeed;
    protected float contactDamage;

    protected Transform player;
    protected Rigidbody rb;
    protected Collider collider;
    protected Animator anim;


    protected virtual void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
        anim = GetComponent<Animator>();
    }

    public virtual void TakeDamage(int dmg, Vector3 hitPos, int sign)
    {
        rb.linearVelocity = new Vector3(sign * 4f, rb.linearVelocity.y, rb.linearVelocity.z);
        health -= dmg;
        DamagePopup popup = Instantiate(damagePopupPrefab, hitPos + Vector3.up * 0.5f, Quaternion.identity);
        popup.SetDamage(dmg);
        if (health <= 0){
            ObliterateSelf();
        }
    }

    public virtual void ObliterateSelf()
    {
        Destroy(gameObject);
    }

}
