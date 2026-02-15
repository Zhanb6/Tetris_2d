using UnityEngine;
using UnityEngine.Tilemaps;

public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance { get; private set; }

    public GameObject particleBlockPrefab;
    public Animator lineClearAnimator;
    public Animator gameOverAnimator;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Создаёт физические частицы при очистке линии
    public void SpawnLineClearParticles(Vector3Int position, Tile tile)
    {
        if (particleBlockPrefab == null || tile == null) return;

        GameObject particle = Instantiate(particleBlockPrefab, (Vector3)position, Quaternion.identity);
        ParticleBlock particleScript = particle.GetComponent<ParticleBlock>();
        
        if (particleScript != null && tile.sprite != null)
        {
            particleScript.SetSprite(tile.sprite, tile.color);
        }
    }

    // Анимация очистки линии
    public void PlayLineClearAnimation()
    {
        if (lineClearAnimator != null)
        {
            lineClearAnimator.SetTrigger("LineClear");
        }
    }

    // Анимация Game Over
    public void PlayGameOverAnimation()
    {
        if (gameOverAnimator != null)
        {
            gameOverAnimator.SetTrigger("GameOver");
        }
    }
}
