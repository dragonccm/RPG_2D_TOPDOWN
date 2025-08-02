using UnityEngine;

/// <summary>
/// Di chuyển đặc biệt: Teleport - dịch chuyển tức thời đến vị trí khác
/// </summary>
public class TeleportMovement : SpecialMovementBase
{
    [Header("Teleport Settings")]
    [Tooltip("Khoảng cách tối đa có thể teleport")]
    public float maxTeleportDistance = 10f;
    
    [Tooltip("Có thể teleport qua vật cản không")]
    public bool canTeleportThroughObstacles = false;
    
    [Tooltip("Layer mask cho vật cản khi teleport")]
    public LayerMask obstacleLayerMask = -1;
    
    [Tooltip("Hiệu ứng teleport (particle effect)")]
    public GameObject teleportEffect;
    
    private Vector3 teleportTarget;
    private bool isTeleporting = false;
    
    protected override void OnAwake()
    {
        movementName = "Teleport";
    }
    
    protected override bool OnCanActivate()
    {
        // Lấy hướng teleport từ input hoặc hướng nhìn
        Vector2 teleportDirection = GetTeleportDirection();
        if (teleportDirection.sqrMagnitude < 0.1f) return false;
        
        // Tính toán vị trí đích
        teleportTarget = transform.position + (Vector3)(teleportDirection.normalized * maxTeleportDistance);
        
        // Kiểm tra có thể teleport đến vị trí đích không
        if (!canTeleportThroughObstacles)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, teleportDirection.normalized, maxTeleportDistance, obstacleLayerMask);
            if (hit.collider != null)
            {
                teleportTarget = hit.point - (Vector2)(teleportDirection.normalized * 0.5f);
            }
        }
        
        // Kiểm tra vị trí đích có hợp lệ không (trên NavMesh nếu cần)
        if (!IsValidTeleportPosition(teleportTarget)) return false;
        
        return true;
    }
    
    protected override void OnActivate()
    {
        isTeleporting = true;
        
        // Tạo hiệu ứng teleport tại vị trí hiện tại
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, transform.position, Quaternion.identity);
        }
        
        // Thực hiện teleport
        StartCoroutine(TeleportCoroutine());
    }
    
    protected override void OnDeactivate()
    {
        isTeleporting = false;
    }
    
    private System.Collections.IEnumerator TeleportCoroutine()
    {
        // Hiệu ứng fade out
        yield return StartCoroutine(FadeOut());
        
        // Teleport đến vị trí đích
        transform.position = teleportTarget;
        
        // Hiệu ứng fade in
        yield return StartCoroutine(FadeIn());
        
        // Tạo hiệu ứng teleport tại vị trí đích
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, transform.position, Quaternion.identity);
        }
        
        isTeleporting = false;
    }
    
    private System.Collections.IEnumerator FadeOut()
    {
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        float fadeTime = 0.2f;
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
    
    private System.Collections.IEnumerator FadeIn()
    {
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        float fadeTime = 0.2f;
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
    
    private Vector2 GetTeleportDirection()
    {
        // Ưu tiên input từ player
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            return new Vector2(horizontal, vertical).normalized;
        }
        
        // Nếu không có input, teleport theo hướng nhìn
        var playerController = GetComponent<PlayerController>();
        if (playerController != null && playerController.movement.sqrMagnitude > 0.1f)
        {
            return playerController.movement.normalized;
        }
        
        // Fallback: teleport về phía trước (theo scale.x)
        return transform.localScale.x > 0 ? Vector2.right : Vector2.left;
    }
    
    private bool IsValidTeleportPosition(Vector3 position)
    {
        // Kiểm tra có thể đứng tại vị trí đó không
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 0.5f);
        foreach (var collider in colliders)
        {
            if (collider.gameObject != gameObject && collider.isTrigger == false)
            {
                return false;
            }
        }
        
        return true;
    }
} 