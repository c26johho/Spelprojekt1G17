using System;
using Unity.VectorGraphics;
using UnityEngine;
[CreateAssetMenu]
public class LastScene: ScriptableObject
{
    public string lastScene;
    public string currentScene;

    private void Awake()
    {
        currentScene = "";
    }
}
