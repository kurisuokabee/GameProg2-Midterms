using UnityEngine;

public class Enemy : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;

    [SerializeField]float speed = 30;
    void Start()
    {   
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = Player.Instance.playerColors[Random.Range(0, Player.Instance.playerColors.Length)];
    }


    void FixedUpdate()
    {
        Vector2 direction = (Player.Instance.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
}
