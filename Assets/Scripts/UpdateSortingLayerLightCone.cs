
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class UpdateSortingLayerLightCone : MonoBehaviour
{
    [SerializeField] private Light2D lightSource;
    [SerializeField, Range(0f,360f)] private float lowerLimitDeg = 135f;
    [SerializeField, Range(0f,360f)] private float upperLimitDeg = 225f;

    private void Update()
    {
        if (transform.eulerAngles.z % 360f < upperLimitDeg && transform.eulerAngles.z % 360f > lowerLimitDeg)
            lightSource.RemoveTargetSortingLayer("WalkInFrontWalls");
        else
        {
            lightSource.AddTargetSortingLayer("WalkInFrontWalls");
        }
    }
}
