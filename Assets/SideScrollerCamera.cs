using System;
using UnityEngine;

public class SideScrollerCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float minX;
    [SerializeField] private float maxX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void LateUpdate()
    {
        if (Scoreboard.gameSession.endScreen == true)
        {
            transform.position = new Vector3(0f, 0f, -10f);
            return;
        }

        if (target == null)
        {
            return;
        }

        float targetX = target.position.x;
        float cameraX = Mathf.Clamp(targetX, minX, maxX);

        Vector3 targetPosition = new Vector3(cameraX, transform.position.y, transform.position.z);
        transform.position = targetPosition;
        
    }
}
