using UnityEngine;

public class DisappearingGround : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (EnemySpawner.spawnerCount < 4)
        {
            Debug.Log("destroying" + gameObject.name);
            Destroy(gameObject);
        }
    }
}
