using UnityEngine;

public class ContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageCooldown = 1f;

    private float nextDamageTime;

    private void OnTriggerStay(Collider other)
    {
        if (Time.time < nextDamageTime)
            return;

        Player player = other.GetComponentInParent<Player>();

        // Don't register damage to the player if the enemy touches the player's sword
        if (player == null || other.gameObject.layer == 9)
            return;

        player.TakeDamage(damage, player.transform.position);
        nextDamageTime = Time.time + damageCooldown;
    }
}