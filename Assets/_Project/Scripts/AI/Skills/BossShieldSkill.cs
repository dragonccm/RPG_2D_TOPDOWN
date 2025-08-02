using UnityEngine;

/// <summary>
/// Skill tạo lá chắn cho boss
/// </summary>
public partial class BossShieldSkill : BossSkill
{
    [Header("Shield Settings")]
    [Tooltip("Lượng shield")]
    public float shieldAmount = 100f;
    [Tooltip("Thời gian tồn tại của shield")]
    public float shieldDuration = 10f;
    [Tooltip("Hiệu ứng shield")]
    public GameObject shieldEffect;
    
    private float remainingShieldAmount;
    private float remainingDuration;
    private GameObject activeShieldEffect;
    
    protected override void Start()
    {
        base.Start();
        ActivateShield();
    }
    
    protected override void Update()
    {
        base.Update();
        UpdateShield();
    }
    
    /// <summary>
    /// Kích hoạt shield
    /// </summary>
    private void ActivateShield()
    {
        remainingShieldAmount = shieldAmount;
        remainingDuration = shieldDuration;
        
        // Tạo hiệu ứng shield
        if (shieldEffect != null)
        {
            activeShieldEffect = Instantiate(shieldEffect, transform.position, Quaternion.identity, transform);
            // Scale hiệu ứng theo lượng shield
            UpdateShieldVisual();
        }
        
        OnSkillActivated();
    }
    
    /// <summary>
    /// Cập nhật shield
    /// </summary>
    private void UpdateShield()
    {
        if (remainingDuration > 0)
        {
            remainingDuration -= Time.deltaTime;
            
            if (remainingDuration <= 0)
            {
                DeactivateShield();
            }
            else
            {
                // Cập nhật vị trí và scale của hiệu ứng
                UpdateShieldVisual();
            }
        }
    }
    
    /// <summary>
    /// Cập nhật hiệu ứng shield
    /// </summary>
    private void UpdateShieldVisual()
    {
        if (activeShieldEffect != null)
        {
            // Scale hiệu ứng theo lượng shield còn lại
            float scaleRatio = remainingShieldAmount / shieldAmount;
            activeShieldEffect.transform.localScale = Vector3.one * scaleRatio;
        }
    }
    
    /// <summary>
    /// Hủy shield
    /// </summary>
    private void DeactivateShield()
    {
        remainingShieldAmount = 0;
        remainingDuration = 0;
        
        if (activeShieldEffect != null)
        {
            Destroy(activeShieldEffect);
            activeShieldEffect = null;
        }
        
        OnSkillExpired();
    }
    
    /// <summary>
    /// Xử lý khi shield bị damage
    /// </summary>
    public void TakeShieldDamage(float damage)
    {
        if (remainingShieldAmount > 0)
        {
            remainingShieldAmount -= damage;
            
            if (remainingShieldAmount <= 0)
            {
                DeactivateShield();
            }
            else
            {
                UpdateShieldVisual();
            }
        }
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Shield Skill {skillName} kích hoạt với {shieldAmount} shield points");
    }
    
    protected override void OnSkillExpired()
    {
        base.OnSkillExpired();
        Debug.Log($"Shield Skill {skillName} hết hạn");
    }
}