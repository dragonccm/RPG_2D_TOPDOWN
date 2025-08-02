using UnityEngine;

/// <summary>
/// Skill dịch chuyển tức thời cho boss
/// </summary>
public partial class BossTeleportSkill : BossSkill
{
    [Header("Teleport Settings")]
    [Tooltip("Khoảng cách dịch chuyển tối đa")]
    public float teleportDistance = 10f;
    [Tooltip("Hiệu ứng trước khi dịch chuyển")]
    public GameObject beforeTeleportEffect;
    [Tooltip("Hiệu ứng sau khi dịch chuyển")]
    public GameObject afterTeleportEffect;
    
    protected override void Start()
    {
        base.Start();
        Teleport();
    }
    
    /// <summary>
    /// Thực hiện dịch chuyển
    /// </summary>
    private void Teleport()
    {
        Vector3 originalPosition = transform.position;
        Vector3 targetPosition;
        
        if (targetPlayer)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                // Tính toán vị trí dịch chuyển đến gần player
                Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
                targetPosition = player.transform.position - directionToPlayer * teleportDistance;
            }
            else
            {
                // Nếu không tìm thấy player, dịch chuyển ngẫu nhiên
                float angle = Random.Range(0f, 360f);
                targetPosition = originalPosition + Quaternion.Euler(0, 0, angle) * Vector3.right * teleportDistance;
            }
        }
        else
        {
            // Dịch chuyển ngẫu nhiên
            float angle = Random.Range(0f, 360f);
            targetPosition = originalPosition + Quaternion.Euler(0, 0, angle) * Vector3.right * teleportDistance;
        }
        
        // Hiệu ứng trước khi dịch chuyển
        if (beforeTeleportEffect != null)
        {
            Instantiate(beforeTeleportEffect, originalPosition, Quaternion.identity);
        }
        
        // Dịch chuyển
        transform.position = targetPosition;
        
        // Hiệu ứng sau khi dịch chuyển
        if (afterTeleportEffect != null)
        {
            Instantiate(afterTeleportEffect, targetPosition, Quaternion.identity);
        }
        
        OnSkillActivated();
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Teleport Skill {skillName} dịch chuyển đến {transform.position}");
    }
}