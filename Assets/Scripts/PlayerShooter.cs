using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float cooldown = 0.3f;
    [SerializeField] private float xOffset = 0.1f;
    [SerializeField] private float yOffset = 0f;

    private float cooldownTimer;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr == null)
            Debug.LogError("PlayerShooter: No SpriteRenderer found on this object.");

        if (projectilePrefab == null)
            Debug.LogError("PlayerShooter: projectilePrefab is not assigned (drag the prefab from Project).");
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }

    public void Shoot()
    {
        if (projectilePrefab == null) return;
        if (sr == null) return;

        if (cooldownTimer > 0f) return;
        cooldownTimer = cooldown;

        Bounds b = sr.bounds;
        Vector3 spawnPos = new Vector3(b.max.x + xOffset, b.center.y + yOffset, 0f);

        Projectile p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        p.Init(Vector2.right);
    }
}