using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody playerRb;

    [SerializeField] float movSpeed = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0 , Input.GetAxis("Vertical"));

        playerRb.linearVelocity = (input * movSpeed);
    }
}
