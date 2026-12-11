using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    
    public bool canLeave;
    public bool playerNear; 
    public void SetCanLeave(bool b)
    {
        canLeave = b;
    }

    public void SetPlayerNear(bool b)
    {
        playerNear = b;
    }
}
