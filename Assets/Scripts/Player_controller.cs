using UnityEngine;

public class Player_controller : MonoBehaviour
{
    public Rigidbody2D rb;
    private float Speed = 4.0f;
    public GameObject Bullet;
    public float Bullet_speed = 1.0f;
    public AudioClip Bullet_shoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.rotation = Quaternion.identity;
        transform.position = new Vector2(0f, -4f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.identity;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            if (transform.position.x <= -8f)
                transform.position = new Vector2(8f, -4f);

            rb.linearVelocity = new Vector2(-Speed, rb.linearVelocityY);
        }
            
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            if (transform.position.x >= 8f)
                transform.position = new Vector2(-8f, -4f);

            rb.linearVelocity = new Vector2(Speed, rb.linearVelocityY);
        }

        else
            rb.linearVelocity = Vector2.zero;


        if (Input.GetKeyDown(KeyCode.Space))
        {
            AudioSource.PlayClipAtPoint(Bullet_shoot, transform.position);
            Instantiate(Bullet, transform.position, Quaternion.identity);
        }

        if (FindFirstObjectByType<Game_manager>().score >= 10)
            Speed = 8f;
    }
}