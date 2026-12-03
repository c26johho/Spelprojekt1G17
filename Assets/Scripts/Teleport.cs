using UnityEngine;

public class Teleport : MonoBehaviour
{
    public void TeleportToTransform(Transform t)
    {
        transform.position = t.position;
    }
}
