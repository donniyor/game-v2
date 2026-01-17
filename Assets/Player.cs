using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb2d;
    private float horizontalMovement;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        horizontalMovement = Input.GetAxisRaw("Horizontal");
        Debug.Log(horizontalMovement);

        if (horizontalMovement < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (horizontalMovement > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    void FixedUpdate()
    {

        rb2d.linearVelocityX = horizontalMovement * moveSpeed;
    }
}
