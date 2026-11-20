using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Animator))]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected LayerMask groundLayer;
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

    public virtual void TakeDamage(float dmg)
    {
        health -= dmg;
        Debug.Log(health);
        if (health <= 0){
            ObliterateSelf();
        }
    }

    public virtual void ObliterateSelf()
    {
        Destroy(gameObject);
    }

}
