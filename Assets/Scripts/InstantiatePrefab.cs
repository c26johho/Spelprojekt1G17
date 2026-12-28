using UnityEngine;

public class InstantiatePrefab : MonoBehaviour
{
    private GameObject instance;

    public void InstantiateFromPrefab(GameObject prefabToInstantiate, Vector3 position, Quaternion rotation)
    {
        if (GameObject.Find(prefabToInstantiate.name + $"_At_x{position.x}_y{position.y}")) return;
        instance = Instantiate(prefabToInstantiate, position, rotation);
        instance.name = prefabToInstantiate.name + $"_At_x{position.x}_y{position.y}";
    }
    public void InstantiateFromPrefab(GameObject prefabToInstantiate, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (GameObject.Find(prefabToInstantiate.name + $"_At_x{position.x}_y{position.y}")) return;
        instance = Instantiate(
            prefabToInstantiate, 
            new Vector3(
                position.x,
                position.y + 0.5f,
                position.z), 
            rotation);
        instance.name = prefabToInstantiate.name + $"_At_x{position.x}_y{position.y}";
        instance.transform.SetParent(parent);
    }
}
