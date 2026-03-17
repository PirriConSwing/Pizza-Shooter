using UnityEngine;

public class EnemyController : MonoBehaviour
{
    Rigidbody enemyRb;
    [SerializeField] GameObject player;

    [SerializeField] float speed = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
        FollowPlayer();
    }

    void FollowPlayer()
    {
        Vector3 followDir = (player.transform.position - transform.position).normalized;

        enemyRb.AddForce(followDir * speed * Time.deltaTime);


    }


}
