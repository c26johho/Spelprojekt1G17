
using UnityEngine;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class UpdateSortingLayer : MonoBehaviour
{
    [SerializeField] private Light2D lightSource;
    

    private void Update()
    {
        if (transform.eulerAngles.z % 360f < 225f && transform.eulerAngles.z % 360f > 135f)
            lightSource.RemoveTargetSortingLayer("WalkInFront");
        else
        {
            lightSource.AddTargetSortingLayer("WalkInFront");
        }
    }
}
