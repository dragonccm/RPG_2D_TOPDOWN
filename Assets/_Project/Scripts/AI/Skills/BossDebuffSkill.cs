using UnityEngine;

/// <summary>
/// Skill gây suy yếu cho kẻ địch
/// </summary>
public partial class BossDebuffSkill : BossSkill
{
    [Header("Debuff Settings")]
    [Tooltip("Phần trăm giảm sát thương")]
    [Range(0f, 1f)]
    public float damageReduction = 0.3f;
    [Tooltip("Phần trăm giảm tốc độ")]
    [Range(0f, 1f)]
    public float speedReduction = 0.4f;
    [Tooltip("Thời gian duy trì debuff")]
    public float debuffDuration = 10f;
    [Tooltip("Bán kính ảnh hưởng")]
    public float debuffRadius = 5f;
    [Tooltip("Hiệu ứng debuff")]
    public GameObject debuffEffect;
    
    private float remainingDuration;
    
    protected override void Start()
    {
        base.Start();
        ApplyDebuff();
    }
    
    protected override void Update()
    {
        base.Update();
        UpdateDebuff();
    }
    
    /// <summary>
    /// Áp dụng debuff
    /// </summary>
    private void ApplyDebuff()
    {
        if (targetPlayer)
        {
            // Tìm player trong vùng ảnh hưởng
            var players = Physics2D.OverlapCircleAll(transform.position, debuffRadius, LayerMask.GetMask("Player"));
            foreach (var player in players)
            {
                var character = player.GetComponent<Character>();
                if (character != null)
                {
                    // Áp dụng debuff
                    ApplyDebuffToCharacter(character);
                    
                    // Tạo hiệu ứng debuff
                    if (debuffEffect != null)
                    {
                        var effect = Instantiate(debuffEffect, player.transform.position, Quaternion.identity, player.transform);
                        Destroy(effect, debuffDuration);
                    }
                }
            }
        }
        
        remainingDuration = debuffDuration;
        OnSkillActivated();
    }
    
    /// <summary>
    /// Áp dụng debuff cho một character
    /// </summary>
    private void ApplyDebuffToCharacter(Character character)
    {
        // Character class không có DamageMultiplier/SpeedMultiplier
        // Thay vào đó, ta sẽ áp dụng debuff thông qua các effect khác
        
        // Áp dụng poison effect để giảm damage theo thời gian
        float poisonDPS = character.CurrentHealth * damageReduction * 0.1f; // 10% per second of reduced damage as poison
        character.ApplyPoison(poisonDPS, debuffDuration);
        
        // Áp dụng stun để giảm tốc độ di chuyển
        float stunDuration = debuffDuration * speedReduction; // Thời gian stun tỷ lệ với speed reduction
        character.ApplyStun(stunDuration);
        
        Debug.Log($"Applied debuff to {character.name}: Poison DPS={poisonDPS}, Stun Duration={stunDuration}");
    }
    
    /// <summary>
    /// Khôi phục chỉ số cho character sau khi hết debuff
    /// </summary>
    private System.Collections.IEnumerator RestoreCharacterStats(Character character, float originalDamage, float originalSpeed)
    {
        yield return new WaitForSeconds(debuffDuration);
        
        // Character class sẽ tự động hết poison và stun effect
        // Không cần restore thủ công
        if (character != null)
        {
            Debug.Log($"Debuff effects naturally expired for {character.name}");
        }
    }
    
    /// <summary>
    /// Cập nhật debuff
    /// </summary>
    private void UpdateDebuff()
    {
        if (remainingDuration > 0)
        {
            remainingDuration -= Time.deltaTime;
            
            if (remainingDuration <= 0)
            {
                OnSkillExpired();
            }
        }
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Debuff Skill {skillName} kích hoạt với damage -{damageReduction * 100}%, speed -{speedReduction * 100}%");
    }
    
    protected override void OnSkillExpired()
    {
        base.OnSkillExpired();
        Debug.Log($"Debuff Skill {skillName} hết hạn");
    }
    
    private void OnDrawGizmosSelected()
    {
        // Vẽ gizmo cho vùng ảnh hưởng
        Gizmos.color = new Color(skillColor.r, skillColor.g, skillColor.b, 0.3f);
        Gizmos.DrawWireSphere(transform.position, debuffRadius);
    }
}