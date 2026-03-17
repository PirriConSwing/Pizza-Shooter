using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody playerRb;
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] GameObject weaponPrefab;

    [SerializeField] float movSpeed = 3f;
    [SerializeField] float rotSpeed = 5f;
    [SerializeField] float cooldown = 0.5f;
    float timer = 0;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        ShootProjectile();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        playerRb.linearVelocity = (input * movSpeed);

        if (input != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(input * rotSpeed);
        }
    }

    void ShootProjectile()
    {
        timer += Time.deltaTime;
        

        if (Input.GetKey(KeyCode.Space) && timer >= cooldown)
        {
            Instantiate(projectilePrefab, weaponPrefab.transform.position, weaponPrefab.transform.rotation);
            timer = 0;
        }

    }

}
