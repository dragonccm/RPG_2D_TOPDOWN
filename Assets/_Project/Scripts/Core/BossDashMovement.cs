using UnityEngine;

/// <summary>
/// Di chuyển đặc biệt dành riêng cho Boss: Dash với hiệu ứng mạnh mẽ
/// </summary>
public class BossDashMovement : SpecialMovementBase
{
    [Header("Boss Dash Settings")]
    [Tooltip("Tốc độ dash của Boss (đơn vị/giây)")]
    public float bossDashSpeed = 20f;
    
    [Tooltip("Khoảng cách tối đa Boss có thể dash")]
    public float maxBossDashDistance = 12f;
    
    [Tooltip("Có thể dash qua vật cản không")]
    public bool canDashThroughObstacles = true;
    
    [Tooltip("Layer mask cho vật cản khi dash")]
    public LayerMask obstacleLayerMask = -1;
    
    [Tooltip("Hiệu ứng dash của Boss")]
    public GameObject bossDashEffect;
    
    [Tooltip("Gây sát thương khi dash")]
    public float dashDamage = 15f;
    
    [Tooltip("Bán kính gây sát thương khi dash")]
    public float dashDamageRadius = 2f;
    
    private Rigidbody2D rb;
    private Vector2 dashDirection;
    private Vector3 originalPosition;
    private bool isDashing = false;
    
    protected override void OnAwake()
    {
        rb = GetComponent<Rigidbody2D>();
        movementName = "Boss Dash";
    }
    
    protected override bool OnCanActivate()
    {
        if (rb == null) return false;
        
        dashDirection = GetBossDashDirection();
        if (dashDirection.sqrMagnitude < 0.1f) return false;
        
        Vector3 targetPosition = transform.position + (Vector3)(dashDirection.normalized * maxBossDashDistance);
        
        if (!canDashThroughObstacles)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dashDirection.normalized, maxBossDashDistance, obstacleLayerMask);
            if (hit.collider != null)
            {
                targetPosition = hit.point - (Vector2)(dashDirection.normalized * 0.5f);
            }
        }
        
        return true;
    }
    
    protected override void OnActivate()
    {
        originalPosition = transform.position;
        isDashing = true;
        
        // Tạo hiệu ứng dash
        if (bossDashEffect != null)
        {
            Instantiate(bossDashEffect, transform.position, Quaternion.identity);
        }
        
        // Tắt collision tạm thời
        if (canDashThroughObstacles)
        {
            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }
        }
        
        StartCoroutine(BossDashCoroutine());
    }
    
    protected override void OnDeactivate()
    {
        isDashing = false;
        
        // Khôi phục collision
        if (canDashThroughObstacles)
        {
            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.isTrigger = false;
            }
        }
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    private System.Collections.IEnumerator BossDashCoroutine()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = transform.position + (Vector3)(dashDirection.normalized * maxBossDashDistance);
        
        // Kiểm tra và điều chỉnh target position
        if (!canDashThroughObstacles)
        {
            RaycastHit2D hit = Physics2D.Raycast(startPos, dashDirection.normalized, maxBossDashDistance, obstacleLayerMask);
            if (hit.collider != null)
            {
                targetPos = hit.point - (Vector2)(dashDirection.normalized * 0.5f);
            }
        }
        
        float dashTime = Vector3.Distance(startPos, targetPos) / bossDashSpeed;
        float elapsed = 0f;
        
        // Hiệu ứng chuẩn bị dash
        float chargeTime = 0.2f;
        Vector3 originalScale = transform.localScale;
        while (elapsed < chargeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / chargeTime;
            
            // Hiệu ứng co giãn
            float scaleX = Mathf.Lerp(1f, 0.8f, t);
            float scaleY = Mathf.Lerp(1f, 1.2f, t);
            transform.localScale = new Vector3(originalScale.x * scaleX, originalScale.y * scaleY, originalScale.z);
            
            yield return null;
        }
        
        // Reset scale
        transform.localScale = originalScale;
        
        // Thực hiện dash
        elapsed = 0f;
        float dashEffectInterval = 0.05f;
        float lastEffectTime = -dashEffectInterval;
        
        while (elapsed < dashTime && isDashing)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dashTime;
            
            // Hiệu ứng dash mạnh mẽ với easing
            float curveT = 1f - Mathf.Pow(1f - t, 3f); // Cubic easing
            transform.position = Vector3.Lerp(startPos, targetPos, curveT);
            
            // Tạo hiệu ứng afterimage
            if (Time.time >= lastEffectTime + dashEffectInterval && bossDashEffect != null)
            {
                var effect = Instantiate(bossDashEffect, transform.position, transform.rotation);
                var spriteRenderer = effect.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
                    Destroy(effect, 0.2f);
                }
                lastEffectTime = Time.time;
            }
            
            // Gây sát thương trong quá trình dash
            DealDashDamage();
            
            yield return null;
        }
        
        // Kết thúc dash
        if (isDashing)
        {
            transform.position = targetPos;
            
            // Hiệu ứng kết thúc dash
            if (bossDashEffect != null)
            {
                var finalEffect = Instantiate(bossDashEffect, transform.position, transform.rotation);
                var spriteRenderer = finalEffect.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
                    Destroy(finalEffect, 0.3f);
                }
            }
        }
    }
    
    private Vector2 GetBossDashDirection()
    {
        // Tìm tất cả player trong scene
        var players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length > 0)
        {
            // Tìm player gần nhất và player xa nhất
            Transform nearestPlayer = null;
            Transform farthestPlayer = null;
            float nearestDistance = float.MaxValue;
            float farthestDistance = float.MinValue;
            
            foreach (var playerObj in players)
            {
                float distance = Vector2.Distance(transform.position, playerObj.transform.position);
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestPlayer = playerObj.transform;
                }
                
                if (distance > farthestDistance)
                {
                    farthestDistance = distance;
                    farthestPlayer = playerObj.transform;
                }
            }
            
            // Chọn hướng dash dựa trên khoảng cách và góc
            if (nearestPlayer != null)
            {
                Vector2 toPlayer = (nearestPlayer.position - transform.position).normalized;
                
                // Nếu player quá gần, dash theo hướng vuông góc
                if (nearestDistance < dashDamageRadius * 1.5f)
                {
                    Vector2 perpendicularDir = new Vector2(-toPlayer.y, toPlayer.x);
                    return Random.value > 0.5f ? perpendicularDir : -perpendicularDir;
                }
                // Nếu player trong tầm dash, dash trực tiếp
                else if (nearestDistance <= maxBossDashDistance)
                {
                    return toPlayer;
                }
                // Nếu player quá xa, dash đến gần player
                else
                {
                    return toPlayer + (Random.value > 0.5f ? Vector2.left : Vector2.right) * 0.5f;
                }
            }
        }
        
        // Fallback: dash theo hướng ngẫu nhiên
        return Random.insideUnitCircle.normalized;
    }
    
    private void DealDashDamage()
    {
        if (dashDamage <= 0 || dashDamageRadius <= 0) return;
        
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, dashDamageRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject != gameObject)
            {
                // Gây sát thương cho player với damage falloff theo khoảng cách
                if (hitCollider.CompareTag("Player"))
                {
                    var character = hitCollider.GetComponent<Character>();
                    if (character != null)
                    {
                        float distance = Vector2.Distance(hitCollider.transform.position, transform.position);
                        float damageMagnitude = Mathf.Lerp(dashDamage, dashDamage * 0.5f, distance / dashDamageRadius);
                        character.TakeDamage(damageMagnitude);
                        
                        // Áp dụng knockback mạnh theo hướng dash
                        var rb = hitCollider.GetComponent<Rigidbody2D>();
                        if (rb != null && !rb.isKinematic)
                        {
                            float knockbackForce = bossDashSpeed * (1f - distance / dashDamageRadius);
                            rb.AddForce(dashDirection.normalized * knockbackForce, ForceMode2D.Impulse);
                        }
                    }
                }
                
                // Đẩy các đối tượng khác có Rigidbody2D
                else
                {
                    var rb = hitCollider.GetComponent<Rigidbody2D>();
                    if (rb != null && !rb.isKinematic)
                    {
                        float distance = Vector2.Distance(hitCollider.transform.position, transform.position);
                        float pushForce = bossDashSpeed * 0.5f * (1f - distance / dashDamageRadius);
                        rb.AddForce(dashDirection.normalized * pushForce, ForceMode2D.Impulse);
                    }
                }
            }
        }
    }
}