using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float followX = 1f;
    [SerializeField] private float followY = 1f;

    private Vector3 startingOffset;

    private void Start()
    {
        startingOffset = transform.position - player.position;
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = transform.position;

        targetPosition.x = player.position.x * followX + startingOffset.x;

        targetPosition.y = player.position.y * followY + startingOffset.y;

        transform.position = targetPosition;
    }
}