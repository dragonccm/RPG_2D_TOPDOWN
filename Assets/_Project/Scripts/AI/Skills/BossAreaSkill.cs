using UnityEngine;

/// <summary>
/// Skill vùng ảnh hưởng cho boss
/// </summary>
public partial class BossAreaSkill : BossSkill
{
    [Header("Area Settings")]
    [Tooltip("Bán kính vùng ảnh hưởng")]
    public float radius = 3f;
    [Tooltip("Có gây damage liên tục không")]
    public bool continuousDamage = false;
    [Tooltip("Thời gian giữa các lần damage")]
    public float damageInterval = 0.5f;
    [Tooltip("Hiệu ứng vùng")]
    public GameObject areaEffect;
    
    private float lastDamageTime;
    private bool hasDealtInitialDamage = false;
    
    protected override void Start()
    {
        base.Start();
        SetupAreaEffect();
        
        if (!continuousDamage)
        {
            DealAreaDamage();
        }
    }
    
    protected override void Update()
    {
        base.Update();
        
        if (continuousDamage && Time.time >= lastDamageTime + damageInterval)
        {
            DealAreaDamage();
            lastDamageTime = Time.time;
        }
    }
    
    /// <summary>
    /// Setup hiệu ứng vùng
    /// </summary>
    private void SetupAreaEffect()
    {
        if (areaEffect != null)
        {
            var effect = Instantiate(areaEffect, transform.position, Quaternion.identity);
            effect.transform.localScale = Vector3.one * radius;
            Destroy(effect, lifetime);
        }
        
        // Tạo visual indicator cho vùng
        CreateAreaIndicator();
    }
    
    /// <summary>
    /// Tạo indicator cho vùng
    /// </summary>
    private void CreateAreaIndicator()
    {
        var indicator = new GameObject("AreaIndicator");
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.zero;
        
        var indicatorRenderer = indicator.AddComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            indicatorRenderer.sprite = spriteRenderer.sprite;
        }
        
        indicatorRenderer.color = new Color(skillColor.r, skillColor.g, skillColor.b, 0.3f);
        indicatorRenderer.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 0;
        indicator.transform.localScale = Vector3.one * radius;
        
        Destroy(indicator, lifetime);
    }
    
    /// <summary>
    /// Gây damage trong vùng
    /// </summary>
    private void DealAreaDamage()
    {
        if (targetPlayer)
        {
            var players = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Player"));
            foreach (var player in players)
            {
                DealDamage(player.gameObject);
            }
        }
        
        // Gây damage cho enemy khác nếu cần
        var enemies = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Enemy"));
        foreach (var enemy in enemies)
        {
            if (enemy.gameObject != gameObject) // Không damage chính mình
            {
                var enemyComponent = enemy.GetComponent<Enemy>();
                if (enemyComponent != null)
                {
                    enemyComponent.TakeDamage(damage);
                }
            }
        }
        
        if (!hasDealtInitialDamage)
        {
            hasDealtInitialDamage = true;
            OnSkillActivated();
        }
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Area Skill {skillName} kích hoạt tại {transform.position} với bán kính {radius}");
    }
    
    private void OnDrawGizmosSelected()
    {
        // Vẽ gizmo cho vùng ảnh hưởng
        Gizmos.color = new Color(skillColor.r, skillColor.g, skillColor.b, 0.3f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}