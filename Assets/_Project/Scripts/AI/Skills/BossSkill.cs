using UnityEngine;

/// <summary>
/// Script cơ bản cho tất cả boss skills
/// </summary>
public class BossSkill : MonoBehaviour
{
    [Header("Skill Base Settings")]
    [Tooltip("Tên skill")]
    public string skillName = "BossSkill";
    [Tooltip("Damage của skill")]
    public float damage = 20f;
    [Tooltip("Thời gian tồn tại")]
    public float lifetime = 5f;
    [Tooltip("Có target player không")]
    public bool targetPlayer = true;
    
    [Header("Visual Effects")]
    [Tooltip("Màu sắc skill")]
    public Color skillColor = Color.red;
    [Tooltip("Kích thước skill")]
    public Vector3 skillScale = Vector3.one;
    
    [Header("Audio")]
    [Tooltip("Âm thanh khi kích hoạt")]
    public AudioClip activationSound;
    [Tooltip("Âm thanh khi hit")]
    public AudioClip hitSound;
    [Tooltip("Volume")]
    [Range(0f, 1f)]
    public float volume = 0.5f;
    
    protected float startTime;
    protected AudioSource audioSource;
    protected SpriteRenderer spriteRenderer;
    
    protected virtual void Start()
    {
        startTime = Time.time;
        SetupComponents();
        PlayActivationSound();
        OnSkillActivated();
    }
    
    protected virtual void Update()
    {
        if (Time.time - startTime > lifetime)
        {
            OnSkillExpired();
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Setup các component cần thiết
    /// </summary>
    protected virtual void SetupComponents()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = skillColor;
        }
        
        transform.localScale = skillScale;
    }
    
    /// <summary>
    /// Phát âm thanh kích hoạt
    /// </summary>
    protected virtual void PlayActivationSound()
    {
        if (audioSource != null && activationSound != null)
        {
            audioSource.PlayOneShot(activationSound, volume);
        }
    }
    
    /// <summary>
    /// Phát âm thanh hit
    /// </summary>
    protected virtual void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound, volume);
        }
    }
    
    /// <summary>
    /// Được gọi khi skill được kích hoạt
    /// </summary>
    protected virtual void OnSkillActivated()
    {
        Debug.Log($"Skill {skillName} được kích hoạt");
    }
    
    /// <summary>
    /// Được gọi khi skill hết hạn
    /// </summary>
    protected virtual void OnSkillExpired()
    {
        Debug.Log($"Skill {skillName} hết hạn");
    }
    
    /// <summary>
    /// Được gọi khi skill hit target
    /// </summary>
    protected virtual void OnSkillHit(GameObject target)
    {
        PlayHitSound();
        Debug.Log($"Skill {skillName} hit {target.name}");
    }
    
    /// <summary>
    /// Gây damage cho target
    /// </summary>
    protected virtual void DealDamage(GameObject target)
    {
        var character = target.GetComponent<Character>();
        if (character != null)
        {
            character.TakeDamage(damage);
            OnSkillHit(target);
        }
    }
} 