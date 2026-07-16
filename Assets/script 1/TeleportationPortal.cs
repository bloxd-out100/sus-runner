using UnityEngine;

public class SimplePortal : MonoBehaviour
{
    public Transform destinationPortal; // assign PortalB here

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Teleportable"))
        {
            // Move object to destination
            other.transform.position = destinationPortal.position;

            // Optional: match rotation
            other.transform.rotation = destinationPortal.rotation;
        }
    }
}
