using System;
using System.Collections.Generic;
using UnityEngine;

public class HideableObjectGraphicsUpdater : MonoBehaviour
{
    [SerializeField] private List<string> tags;
    [SerializeField] private EdgeCollider2D edgeCollider2D;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!tags.Contains(other.tag)) return;
        
        UpdateOrderInLayerPlayerHideableObject otherObject =
            other.gameObject.GetComponentInChildren<UpdateOrderInLayerPlayerHideableObject>();
        
        if (otherObject == null) return;
        
        Debug.Log(other.gameObject.name);
        
        otherObject.SetCurrentHideable(edgeCollider2D);
        otherObject.SetCheckForUpdate(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!tags.Contains(other.tag)) return;
        
        UpdateOrderInLayerPlayerHideableObject otherObject =             
            other.gameObject.GetComponentInChildren<UpdateOrderInLayerPlayerHideableObject>();
        
        if (otherObject == null) return;
        
        otherObject.SetCurrentHideable(null);
        otherObject.SetCheckForUpdate(false);
    }
}