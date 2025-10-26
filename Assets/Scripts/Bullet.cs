using UnityEngine;

public class Bullet : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            SpriteRenderer enemySR = collision.GetComponent<SpriteRenderer>();
            if( enemySR != null )
            {
                if (enemySR.color == spriteRenderer.color)
                {
                    GameManager.Instance.UpdateScore(1);
                    Player.Instance.enemies.Remove(collision.gameObject);
                    Destroy(collision.gameObject);
                }

                Destroy(gameObject);
            }
        }
    }
}
