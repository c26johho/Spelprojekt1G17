using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WalkInFrontShadows : MonoBehaviour
{
    public Tilemap tm;
    private TilemapRenderer tmRender;
    private List<Vector3Int> allTiles, leftCorners, rightCorners;
    public List<TileBase> wallpaperTiles;
    
    private void Start()
    {
        allTiles = new List<Vector3Int>();
        leftCorners = new List<Vector3Int>();
        rightCorners = new List<Vector3Int>();
        foreach (var pos in tm.cellBounds.allPositionsWithin)
        {
            if (tm.GetTile(pos) != null &&
                wallpaperTiles.Contains(tm.GetTile(pos)))
            {
                Debug.Log(tm.GetTile(pos));
                allTiles.Add(pos);
            }
        }
        GetCorners();
        foreach (var corner in leftCorners)
        {
            Debug.Log("Left corner at: " + corner);
        }

        foreach (var corner in rightCorners)
        {
            Debug.Log("Right corner at: " + corner);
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
            else if (!allTiles.Contains(
                         new Vector3Int(
                             pos.x + 1,
                             pos.y)))
            {
                rightCorners.Add(rightSide);
            }
        }
    }
    
}
