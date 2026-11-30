using System.Diagnostics;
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
    protected float knockback;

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

    public virtual void TakeDamage(int dmg, Vector3 hitPos, int sign, bool isLight)
    {
        if (isLight)
        { // Knockback doesn't cancel enemy movement for light attacks
            rb.linearVelocity = new Vector3(0.5f*rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        else
        {
            rb.linearVelocity = new Vector3(sign * knockback, rb.linearVelocity.y, rb.linearVelocity.z);
        }
        
        health -= dmg;
        Scoreboard.gameSession.damageDealt += dmg;
        DamagePopup popup = Instantiate(damagePopupPrefab, hitPos + Vector3.up * 0.5f, Quaternion.identity);
        popup.SetDamage(dmg);
        if (health <= 0){
            ObliterateSelf();
        }
        else
        {
            EnemyHitSoundMgr.Instance.PlayHitSound();
        }
    }

    public virtual void ObliterateSelf()
    {
        Scoreboard.gameSession.enemyKills += 1;
        Scoreboard.gameSession.totalScore += 50;
        Scoreboard.gameSession.enemyCount -= 1;
        EnemyHitSoundMgr.Instance.PlayDeathSound();
        Destroy(gameObject);
    }

}
