using UnityEngine;

/// <summary>
/// Di chuyển đặc biệt dành riêng cho Boss: Teleport với hiệu ứng mạnh mẽ
/// </summary>
public class BossTeleportMovement : SpecialMovementBase
{
    [Header("Boss Teleport Settings")]
    [Tooltip("Khoảng cách tối đa Boss có thể teleport")]
    public float maxBossTeleportDistance = 15f;
    
    [Tooltip("Có thể teleport qua vật cản không")]
    public bool canTeleportThroughObstacles = true;
    
    [Tooltip("Layer mask cho vật cản khi teleport")]
    public LayerMask obstacleLayerMask = -1;
    
    [Tooltip("Hiệu ứng teleport của Boss")]
    public GameObject bossTeleportEffect;
    
    [Tooltip("Gây sát thương khi xuất hiện")]
    public float teleportDamage = 20f;
    
    [Tooltip("Bán kính gây sát thương khi xuất hiện")]
    public float teleportDamageRadius = 3f;
    
    [Tooltip("Tạo shockwave khi teleport")]
    public bool createShockwave = true;
    
    [Tooltip("Bán kính shockwave")]
    public float shockwaveRadius = 5f;
    
    [Tooltip("Lực đẩy của shockwave")]
    public float shockwaveForce = 10f;
    
    private Vector3 teleportTarget;
    private bool isTeleporting = false;
    
    protected override void OnAwake()
    {
        movementName = "Boss Teleport";
    }
    
    protected override bool OnCanActivate()
    {
        Vector2 teleportDirection = GetBossTeleportDirection();
        if (teleportDirection.sqrMagnitude < 0.1f) return false;
        
        teleportTarget = transform.position + (Vector3)(teleportDirection.normalized * maxBossTeleportDistance);
        
        if (!canTeleportThroughObstacles)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, teleportDirection.normalized, maxBossTeleportDistance, obstacleLayerMask);
            if (hit.collider != null)
            {
                teleportTarget = hit.point - (Vector2)(teleportDirection.normalized * 0.5f);
            }
        }
        
        if (!IsValidTeleportPosition(teleportTarget)) return false;
        
        return true;
    }
    
    protected override void OnActivate()
    {
        isTeleporting = true;
        
        // Tạo hiệu ứng teleport tại vị trí hiện tại
        if (bossTeleportEffect != null)
        {
            Instantiate(bossTeleportEffect, transform.position, Quaternion.identity);
        }
        
        StartCoroutine(BossTeleportCoroutine());
    }
    
    protected override void OnDeactivate()
    {
        isTeleporting = false;
    }
    
    private System.Collections.IEnumerator BossTeleportCoroutine()
    {
        // Hiệu ứng fade out mạnh mẽ
        yield return StartCoroutine(BossFadeOut());
        
        // Teleport đến vị trí đích
        transform.position = teleportTarget;
        
        // Gây sát thương và tạo shockwave
        DealTeleportDamage();
        if (createShockwave)
        {
            CreateShockwave();
        }
        
        // Hiệu ứng fade in mạnh mẽ
        yield return StartCoroutine(BossFadeIn());
        
        // Tạo hiệu ứng teleport tại vị trí đích
        if (bossTeleportEffect != null)
        {
            Instantiate(bossTeleportEffect, transform.position, Quaternion.identity);
        }
        
        isTeleporting = false;
    }
    
    private System.Collections.IEnumerator BossFadeOut()
    {
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        float fadeTime = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            
            foreach (var renderer in spriteRenderers)
            {
                Color color = renderer.color;
                color.a = alpha;
                renderer.color = color;
            }
            
            yield return null;
        }
    }
    
    private System.Collections.IEnumerator BossFadeIn()
    {
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        float fadeTime = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeTime);
            
            foreach (var renderer in spriteRenderers)
            {
                Color color = renderer.color;
                color.a = alpha;
                renderer.color = color;
            }
            
            yield return null;
        }
    }
    
    private Vector2 GetBossTeleportDirection()
    {
        // Lấy boss component để truy cập minimumDistance
        var boss = GetComponent<EnemyBoss>();
        float minDistance = boss != null ? boss.minimumDistance : 3f;
        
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
            
            // Nếu player quá gần, teleport ra xa
            if (nearestDistance < minDistance && farthestPlayer != null)
            {
                return (farthestPlayer.position - transform.position).normalized;
            }
            // Ngược lại, teleport đến gần player
            else if (nearestPlayer != null)
            {
                return (nearestPlayer.position - transform.position).normalized;
            }
        }
        
        // Fallback: teleport theo hướng ngẫu nhiên
        return Random.insideUnitCircle.normalized;
    }
    
    private bool IsValidTeleportPosition(Vector3 position)
    {
        // Lấy boss component để truy cập minimumDistance
        var boss = GetComponent<EnemyBoss>();
        float minDistance = boss != null ? boss.minimumDistance : 3f;
        
        // Kiểm tra vị trí có nằm trong NavMesh không
        UnityEngine.AI.NavMeshHit hit;
        if (!UnityEngine.AI.NavMesh.SamplePosition(position, out hit, 1f, UnityEngine.AI.NavMesh.AllAreas))
        {
            return false;
        }
        
        // Kiểm tra va chạm với các collider
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 0.5f);
        foreach (var collider in colliders)
        {
            // Bỏ qua trigger và object của boss
            if (collider.gameObject != gameObject && !collider.isTrigger)
            {
                // Kiểm tra layer của collider
                if (((1 << collider.gameObject.layer) & obstacleLayerMask) != 0)
                {
                    return false;
                }
            }
        }
        
        // Kiểm tra khoảng cách với player
        var players = GameObject.FindGameObjectsWithTag("Player");
        foreach (var player in players)
        {
            float distance = Vector2.Distance(position, player.transform.position);
            if (distance < minDistance)
            {
                return false; // Vị trí quá gần player
            }
        }
        
        return true;
    }
    
    private void DealTeleportDamage()
    {
        if (teleportDamage <= 0 || teleportDamageRadius <= 0) return;
        
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, teleportDamageRadius);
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
                        float damageMagnitude = Mathf.Lerp(teleportDamage, teleportDamage * 0.5f, distance / teleportDamageRadius);
                        character.TakeDamage(damageMagnitude);
                        
                        // Áp dụng knockback nhẹ
                        var rb = hitCollider.GetComponent<Rigidbody2D>();
                        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                        {
                            Vector2 direction = (hitCollider.transform.position - transform.position).normalized;
                            float knockbackForce = 5f * (1f - distance / teleportDamageRadius);
                            rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
                        }
                    }
                }
            }
        }
    }
    
    private void CreateShockwave()
    {
        if (shockwaveRadius <= 0 || shockwaveForce <= 0) return;
        
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, shockwaveRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject != gameObject)
            {
                // Áp dụng lực đẩy cho mọi đối tượng có Rigidbody2D
                var rb = hitCollider.GetComponent<Rigidbody2D>();
                if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                {
                    Vector2 direction = (hitCollider.transform.position - transform.position).normalized;
                    float distance = Vector2.Distance(hitCollider.transform.position, transform.position);
                    float forceMagnitude = Mathf.Lerp(shockwaveForce, shockwaveForce * 0.5f, distance / shockwaveRadius);
                    rb.AddForce(direction * forceMagnitude, ForceMode2D.Impulse);
                }
            }
        }
    }
}