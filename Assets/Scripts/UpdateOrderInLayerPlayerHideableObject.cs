using System;
using UnityEngine;

public class UpdateOrderInLayerPlayerHideableObject : MonoBehaviour
{
    [SerializeField] private SpriteRenderer gfx;
    private bool checkForUpdate;
    
    private void SetOrderToOne()
    {
        gfx.sortingOrder = 1;
    }

    private void SetOrderToZero()
    {
        gfx.sortingOrder = 0;
    }

    private void Update()
    {
        if (!checkForUpdate) return;
        
    }
}
