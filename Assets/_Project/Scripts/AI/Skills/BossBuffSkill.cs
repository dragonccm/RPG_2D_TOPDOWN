using UnityEngine;

/// <summary>
/// Skill tăng sức mạnh cho boss
/// </summary>
public partial class BossBuffSkill : BossSkill
{
    [Header("Buff Settings")]
    [Tooltip("Hệ số tăng sát thương")]
    public float damageMultiplier = 1.5f;
    [Tooltip("Hệ số tăng tốc độ")]
    public float speedMultiplier = 1.3f;
    [Tooltip("Thời gian duy trì buff")]
    public float buffDuration = 15f;
    [Tooltip("Hiệu ứng buff")]
    public GameObject buffEffect;
    
    private float remainingDuration;
    private GameObject activeBuffEffect;
    private float originalDamage;
    private float originalSpeed;
    private Enemy targetEnemy;
    
    protected override void Start()
    {
        base.Start();
        SetupBuff();
    }
    
    protected override void Update()
    {
        base.Update();
        UpdateBuff();
    }
    
    /// <summary>
    /// Setup buff
    /// </summary>
    private void SetupBuff()
    {
        // Lưu giá trị gốc và áp dụng buff
        targetEnemy = GetComponent<Enemy>();
        if (targetEnemy != null)
        {
            originalDamage = targetEnemy.baseDamage;
            originalSpeed = targetEnemy.SpeedMultiplier;
            
            targetEnemy.baseDamage *= damageMultiplier;
            targetEnemy.SpeedMultiplier *= speedMultiplier;
        }
        
        remainingDuration = buffDuration;
        
        // Tạo hiệu ứng buff
        if (buffEffect != null)
        {
            activeBuffEffect = Instantiate(buffEffect, transform.position, Quaternion.identity, transform);
        }
        
        OnSkillActivated();
    }
    
    /// <summary>
    /// Cập nhật buff
    /// </summary>
    private void UpdateBuff()
    {
        if (remainingDuration > 0)
        {
            remainingDuration -= Time.deltaTime;
            
            if (remainingDuration <= 0)
            {
                RemoveBuff();
            }
        }
    }
    
    /// <summary>
    /// Hủy buff
    /// </summary>
    private void RemoveBuff()
    {
        if (targetEnemy != null)
        {
            // Khôi phục giá trị gốc
            targetEnemy.baseDamage = originalDamage;
            targetEnemy.SpeedMultiplier = originalSpeed;
        }
        
        if (activeBuffEffect != null)
        {
            Destroy(activeBuffEffect);
            activeBuffEffect = null;
        }
        
        OnSkillExpired();
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Buff Skill {skillName} kích hoạt với damage x{damageMultiplier}, speed x{speedMultiplier}");
    }
    
    protected override void OnSkillExpired()
    {
        base.OnSkillExpired();
        Debug.Log($"Buff Skill {skillName} hết hạn");
    }
    
    private void OnDestroy()
    {
        // Đảm bảo khôi phục giá trị gốc khi skill bị hủy
        if (targetEnemy != null)
        {
            targetEnemy.baseDamage = originalDamage;
            targetEnemy.SpeedMultiplier = originalSpeed;
        }
    }
}