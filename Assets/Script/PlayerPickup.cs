using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public Transform carryPoint;

    private GameObject heldObject;
    private GameObject nearbyObject;

    public bool hasRelic { get; private set; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null && nearbyObject != null)
            {
                PickUpObject(nearbyObject);
            }
            else if (heldObject != null)
            {
                DropObject();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup") || other.CompareTag("Relic"))
            nearbyObject = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == nearbyObject)
            nearbyObject = null;
    }

    void PickUpObject(GameObject obj)
    {
        heldObject = obj;

        // Only set relic flag here. No UI, no timeScale.
        if (obj.CompareTag("Relic"))
            hasRelic = true;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Collider col = obj.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        obj.transform.SetParent(carryPoint);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
    }

    void DropObject()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        Collider col = heldObject.GetComponent<Collider>();
        if (col != null) col.enabled = true;

        heldObject.transform.SetParent(null);
        heldObject = null;
    }
}
