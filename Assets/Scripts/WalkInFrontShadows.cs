using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WalkInFrontShadows : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private InstantiatePrefab instantiatePrefab;
    [SerializeField] private Transform cornersFolder;
    [SerializeField] private List<TileBase> wallpaperTiles;
    [SerializeField] private GameObject leftCornerPrefab;
    [SerializeField] private GameObject rightCornerPrefab;
    private List<Vector3Int> allTiles, leftCorners, rightCorners;
    private void Start()
    { 
        allTiles = new List<Vector3Int>();
        leftCorners = new List<Vector3Int>();
        rightCorners = new List<Vector3Int>();
        int totalTiles = 0;
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            totalTiles++;
            if (tilemap.GetTile(pos) != null &&
                wallpaperTiles.Contains(tilemap.GetTile(pos)))
            {
                allTiles.Add(pos);
            }
        }
        GetCorners();
        Debug.Log(allTiles.Count);
        foreach (var corner in leftCorners)
        {
            
            instantiatePrefab.InstantiateFromPrefab(leftCornerPrefab, corner, Quaternion.identity, transform);
        }

        foreach (var corner in rightCorners)
        {
            instantiatePrefab.InstantiateFromPrefab(rightCornerPrefab, corner, Quaternion.identity, transform);
        }
        
    }

    private void GetCorners()
    {
        foreach (var pos in allTiles)
        {
            Vector3Int rightSide = new Vector3Int(pos.x + 1, pos.y);
            if (!allTiles.Contains(
                    new Vector3Int(
                        pos.x - 1,
                        pos.y
                    )))
            {
                leftCorners.Add(pos);
            }
            if (!allTiles.Contains(
                         new Vector3Int(
                             pos.x + 1,
                             pos.y)))
            {
                rightCorners.Add(rightSide);
            }
        }
    }
    
}
