using UnityEngine;

public class PlayerGameOver : MonoBehaviour
{
    [SerializeField] private string[] gameOverTags = { "Obstacle", "Enemy" };

    private bool isGameOver;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        if (!TryGetComponent<PolygonCollider2D>(out _)) return;

        for (int i = 0; i < gameOverTags.Length; i++)
        {
            if (other.CompareTag(gameOverTags[i]))
            {
                TriggerGameOver();
                return;
            }
        }
    }

  

    private void TriggerGameOver()
    {
        isGameOver = true;
        GameOverManager.Instance?.GameOver();
    }
}