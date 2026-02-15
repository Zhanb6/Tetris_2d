using UnityEngine;

public class ParticleBlock : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float lifetime = 2f;
    private float fadeSpeed = 1f;

    private void Awake()
    {
        rb = gameObject.AddComponent<Rigidbody2D>();
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        // Настройка физики
        rb.gravityScale = 2f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        
        // Добавляем случайную силу
        float randomX = Random.Range(-3f, 3f);
        float randomY = Random.Range(3f, 8f);
        rb.AddForce(new Vector2(randomX, randomY), ForceMode2D.Impulse);
        
        // Добавляем вращение
        rb.angularVelocity = Random.Range(-360f, 360f);
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Постепенное исчезновение
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a -= fadeSpeed * Time.deltaTime;
            spriteRenderer.color = color;
        }
    }

    public void SetSprite(Sprite sprite, Color color)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
        }
    }
}
