using UnityEngine;

/// <summary>
/// This script is used to determine if the player is currently grabbing an object. 
/// This is done in order to prevent them from grabbing two objects at once.
/// </summary>
public class TrackGrabbing : MonoBehaviour
{
    private bool currentlyGrabbingObject = false;
    
    public void UpdateObjectGrabbed(bool objectGrabbed)
    {
        currentlyGrabbingObject = objectGrabbed;
    }

    public bool isObjectGrabbed()
    {
        return currentlyGrabbingObject;
    }
}
