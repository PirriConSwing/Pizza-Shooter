using UnityEngine;

public class EnemyController : MonoBehaviour
{
    Rigidbody enemyRb;
    GameObject player;

    [SerializeField] float speed = 2.0f;
    [SerializeField] float rotSpeed = 6f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.FindWithTag("Player");
        
    }

    // Update is called once per frame
    void Update()
    {
        FollowPlayer();
    }

    void FollowPlayer()
    {
        Vector3 followDir = (player.transform.position - transform.position).normalized;

        enemyRb.linearVelocity = followDir * speed;
        transform.rotation = Quaternion.LookRotation(followDir * rotSpeed);


    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }


}
