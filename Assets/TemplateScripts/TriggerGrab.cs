using UnityEngine;

/// <summary>
/// This script allows for objects to be grabbable using the trigger press and released when the trigger press is pressed again.
/// </summary>
public class TriggerGrab : MonoBehaviour
{
    private bool grabbing; // if the player is grabbing this object
    private bool canGrab; // if the player can grab this object
    public Rigidbody rb;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grabbing = false;
        canGrab = true;
    }

    // Update is called once per frame
    void Update()
    {
        // if the player is grabbing this object, it should follow where they are looking with a bit of an offset
        if (grabbing)
        {
            Vector3 grabOffset = Camera.main.transform.forward * 3;
            this.transform.position = grabOffset;
        }
    }

    /// <summary>
    /// Allows the player to grab the object this script is attached to if they are not already grabbing another object. Otherwise, if they look at another object and attempt to pick that
    /// one up, this one will be dropped.
    /// </summary>
    public void GrabObject()
    {
        if (canGrab && !player.GetComponent<TrackGrabbing>().isObjectGrabbed())
        {
            Debug.Log("Grabbing Object");
            grabbing = true;
            rb.isKinematic = true;
            canGrab = false;
            player.GetComponent<TrackGrabbing>().UpdateObjectGrabbed(true);
        } else
        {
            ReleaseObject();
        }
    }

    /// <summary>
    /// Allows the player to release an object.
    /// </summary>
    public void ReleaseObject()
    {
        Debug.Log("Releasing Object");
        grabbing = false;
        rb.isKinematic = false;
        player.GetComponent<TrackGrabbing>().UpdateObjectGrabbed(false);
        canGrab = true;
    }
}
