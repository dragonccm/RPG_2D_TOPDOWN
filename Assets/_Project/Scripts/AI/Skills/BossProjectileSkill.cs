using UnityEngine;

/// <summary>
/// Skill đạn bắn cho boss
/// </summary>
public partial class BossProjectileSkill : BossSkill
{
    [Header("Projectile Settings")]
    [Tooltip("Tốc độ đạn")]
    public float speed = 10f;
    [Tooltip("Có theo dõi player không")]
    public bool homing = false;
    [Tooltip("Tốc độ xoay để theo dõi")]
    public float rotationSpeed = 180f;
    
    private Rigidbody2D rb;
    private Transform playerTarget;
    
    protected override void Start()
    {
        base.Start();
        SetupProjectile();
    }
    
    protected override void Update()
    {
        base.Update();
        
        if (homing && playerTarget != null)
        {
            UpdateHoming();
        }
    }
    
    /// <summary>
    /// Setup projectile
    /// </summary>
    private void SetupProjectile()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        
        // Tìm player target
        if (targetPlayer)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTarget = player.transform;
                Vector3 direction = (playerTarget.position - transform.position).normalized;
                rb.linearVelocity = direction * speed;
                
                // Xoay projectile theo hướng di chuyển
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }
    
    /// <summary>
    /// Cập nhật homing
    /// </summary>
    private void UpdateHoming()
    {
        if (playerTarget == null) return;
        
        Vector3 direction = (playerTarget.position - transform.position).normalized;
        Vector3 currentVelocity = rb.linearVelocity;
        
        // Tính toán hướng mới
        Vector3 newDirection = Vector3.Lerp(currentVelocity.normalized, direction, rotationSpeed * Time.deltaTime);
        rb.linearVelocity = newDirection * speed;
        
        // Xoay projectile
        float angle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (targetPlayer && other.CompareTag("Player"))
        {
            DealDamage(other.gameObject);
            Destroy(gameObject);
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (targetPlayer && collision.gameObject.CompareTag("Player"))
        {
            DealDamage(collision.gameObject);
            Destroy(gameObject);
        }
    }
}