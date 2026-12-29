using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UpdateOrderInLayerPlayerHideableObject : MonoBehaviour
{
    [SerializeField] private SpriteRenderer gfx;
    [SerializeField] private BoxCollider2D feetCollider;
    public bool checkForUpdate;
    public EdgeCollider2D currentHideable;
    public float hideableY, feetPosition;

    private void SetOrderToOne()
    {
        gfx.sortingOrder = 1;
    }
    private void SetOrderToZero()
    {
        gfx.sortingOrder = 0;
    }
    public void SetCheckForUpdate(bool b)
    {
        checkForUpdate = b;
    }

    public void SetCurrentHideable(EdgeCollider2D edgeCollider2D)
    {
        currentHideable = edgeCollider2D;
        if (currentHideable == null) return;
        List<float> yValues = new List<float>();
        foreach (Vector2 point in currentHideable.points)
        {
            yValues.Add(point.y + currentHideable.transform.position.y);
        }

        hideableY = yValues.Max();
    }

    private void Update()
    {
        feetPosition = feetCollider.transform.position.y;
        if (!checkForUpdate) return;
        if (feetCollider.transform.position.y < hideableY)
            SetOrderToOne();
        else
            SetOrderToZero();
        
    }
}
