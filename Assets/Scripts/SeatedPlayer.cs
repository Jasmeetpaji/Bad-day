using UnityEngine;
public class SeatedPlayer : MonoBehaviour
{
    [Header("Seat")]
    public Transform seatPosition;
    void Start()
    {
        if (seatPosition == null)
        {
            Debug.LogError("Seat Position is not assigned!");
            return;
        }
        transform.SetParent(seatPosition);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        Rigidbody playerRb = GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            playerRb.isKinematic = true;
        }
        Collider playerCollider = GetComponent<Collider>();
        if (playerCollider != null)
        {
            playerCollider.enabled = false;
        }
    }
}