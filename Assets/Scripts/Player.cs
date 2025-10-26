using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;

    [SerializeField] SpriteRenderer[] spriteRenderer;
    public Color[] playerColors = {Color.red, Color.yellow, Color.blue};
    int index = 0;

    [SerializeField] GameObject bulletPrefab; 
    [SerializeField] Transform firePoint;     
    [SerializeField] float shootInterval = 1f; 
    [SerializeField] float bulletSpeed = 5f;
    [SerializeField] Transform bulletContainer;

    public List<GameObject> enemies = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        InvokeRepeating(nameof(Shoot), 0f, shootInterval); 
    }

    void Update()
    {
        ChangePlayerColor();
        RotateTowardsEnemy();
    }

    void Shoot()
    {
        GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = bulletGO.GetComponent<Rigidbody2D>();
        SpriteRenderer sr = bulletGO.GetComponent<SpriteRenderer>();

        bulletGO.transform.SetParent(bulletContainer);

        if (rb != null && sr != null)
        {
            rb.linearVelocity = firePoint.right * bulletSpeed;
            sr.color = spriteRenderer[0].color;
        }

        Destroy(bulletGO, 5f);
    }

    void ChangePlayerColor()
    {
        if (Input.GetMouseButtonDown(0))
        {
            for (int i = 0; i < spriteRenderer.Length; i++)
            {
                spriteRenderer[i].color = playerColors[index];
            }

            index++;

            if (index >= playerColors.Length)
            {
                index = 0;
            }
        }
    }

    void RotateTowardsEnemy()
    {
        if (enemies.Count > 0 && enemies[0] != null)
        {
            Transform enemyTransform = enemies[0].GetComponent<Transform>();
        
            Vector2 direction = enemyTransform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }      
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
           enemies.Add(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameManager.Instance.GameOver();
            Debug.Log("gameover");
        }
    }
}
