using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    private List<GameObject> lastSeenPoints;
    public void TeleportToTransform(Transform t)
    {
        GameObject.FindGameObjectsWithTag("LastSeen", lastSeenPoints);
        foreach (GameObject point in lastSeenPoints)
        {
            if ((point.transform.position - transform.position).magnitude < 0.5f)
            {
                point.transform.position = transform.position;
            }
        }
        transform.position = t.position;
    }
}
