using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Tool để tạo skill prefab mẫu cho boss
/// </summary>
public class BossSkillCreator : MonoBehaviour
{
    [Header("Skill Creation")]
    [Tooltip("Tên skill")]
    public string skillName = "BossSkill";
    [Tooltip("Loại skill")]
    public SkillType skillType = SkillType.Projectile;
    [Tooltip("Damage của skill")]
    public float skillDamage = 20f;
    [Tooltip("Tốc độ skill")]
    public float skillSpeed = 10f;
    [Tooltip("Thời gian tồn tại")]
    public float skillLifetime = 5f;
    
    public enum SkillType
    {
        Projectile,    // Đạn bắn
        Area,          // Vùng ảnh hưởng
        Beam,          // Tia laser
        Summon,        // Triệu hồi
        Teleport,      // Dịch chuyển
        Shield,        // Lá chắn
        Buff,          // Tăng sức mạnh
        Debuff         // Giảm sức mạnh
    }
    
    [Header("Visual Effects")]
    [Tooltip("Sprite cho skill")]
    public Sprite skillSprite;
    [Tooltip("Màu sắc skill")]
    public Color skillColor = Color.red;
    [Tooltip("Kích thước skill")]
    public Vector3 skillScale = Vector3.one;
    [Tooltip("Particle effect")]
    public GameObject particleEffect;
    
    [Header("Audio")]
    [Tooltip("Âm thanh khi kích hoạt")]
    public AudioClip activationSound;
    [Tooltip("Âm thanh khi hit")]
    public AudioClip hitSound;
    [Tooltip("Volume")]
    [Range(0f, 1f)]
    public float volume = 0.5f;
    
    /// <summary>
    /// Tạo skill prefab
    /// </summary>
    [ContextMenu("Create Skill Prefab")]
    public void CreateSkillPrefab()
    {
        GameObject skillObject = new GameObject(skillName);
        
        // Thêm các component cơ bản
        skillObject.AddComponent<SpriteRenderer>();
        skillObject.AddComponent<Rigidbody2D>();
        skillObject.AddComponent<Collider2D>();
        
        // Thêm script tương ứng với loại skill
        switch (skillType)
        {
            case SkillType.Projectile:
                AddProjectileSkill(skillObject);
                break;
            case SkillType.Area:
                AddAreaSkill(skillObject);
                break;
            case SkillType.Beam:
                AddBeamSkill(skillObject);
                break;
            case SkillType.Summon:
                AddSummonSkill(skillObject);
                break;
            case SkillType.Teleport:
                AddTeleportSkill(skillObject);
                break;
            case SkillType.Shield:
                AddShieldSkill(skillObject);
                break;
            case SkillType.Buff:
                AddBuffSkill(skillObject);
                break;
            case SkillType.Debuff:
                AddDebuffSkill(skillObject);
                break;
        }
        
        // Setup visual
        SetupSkillVisual(skillObject);
        
        // Setup audio
        SetupSkillAudio(skillObject);
        
        // Tạo prefab
        CreatePrefab(skillObject);
        
        Debug.Log($"Đã tạo skill prefab: {skillName}");
    }
    
    private void AddProjectileSkill(GameObject skillObject)
    {
        var projectile = skillObject.AddComponent<BossProjectileSkill>();
        projectile.damage = skillDamage;
        projectile.speed = skillSpeed;
        projectile.lifetime = skillLifetime;
        projectile.targetPlayer = true;
        projectile.skillName = skillName;
    }
    
    private void AddAreaSkill(GameObject skillObject)
    {
        var area = skillObject.AddComponent<BossAreaSkill>();
        area.damage = skillDamage;
        area.radius = 3f;
        area.lifetime = skillLifetime;
        area.targetPlayer = true;
        area.skillName = skillName;
    }
    
    private void AddBeamSkill(GameObject skillObject)
    {
        var beam = skillObject.AddComponent<BossBeamSkill>();
        beam.damage = skillDamage;
        beam.range = 10f;
        beam.lifetime = skillLifetime;
        beam.targetPlayer = true;
        beam.skillName = skillName;
    }
    
    private void AddSummonSkill(GameObject skillObject)
    {
        var summon = skillObject.AddComponent<BossSummonSkill>();
        summon.summonCount = 3;
        summon.summonRadius = 5f;
        summon.summonLifetime = skillLifetime;
    }
    
    private void AddTeleportSkill(GameObject skillObject)
    {
        var teleport = skillObject.AddComponent<BossTeleportSkill>();
        teleport.teleportDistance = 5f;
        teleport.targetPlayer = true;
    }
    
    private void AddShieldSkill(GameObject skillObject)
    {
        var shield = skillObject.AddComponent<BossShieldSkill>();
        shield.shieldAmount = 50f;
        shield.shieldDuration = skillLifetime; // Sửa từ duration thành shieldDuration
    }
    
    private void AddBuffSkill(GameObject skillObject)
    {
        var buff = skillObject.AddComponent<BossBuffSkill>();
        buff.damageMultiplier = 1.5f;
        buff.speedMultiplier = 1.3f;
        buff.buffDuration = skillLifetime; // Sửa từ duration thành buffDuration
    }
    
    private void AddDebuffSkill(GameObject skillObject)
    {
        var debuff = skillObject.AddComponent<BossDebuffSkill>();
        debuff.damageReduction = 0.5f;
        debuff.speedReduction = 0.7f;
        debuff.debuffDuration = skillLifetime; // Sửa từ duration thành debuffDuration
        debuff.targetPlayer = true;
    }
    
    private void SetupSkillVisual(GameObject skillObject)
    {
        var spriteRenderer = skillObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && skillSprite != null)
        {
            spriteRenderer.sprite = skillSprite;
            spriteRenderer.color = skillColor;
        }
        
        skillObject.transform.localScale = skillScale;
        
        if (particleEffect != null)
        {
            var particle = Instantiate(particleEffect, skillObject.transform);
            particle.transform.localPosition = Vector3.zero;
        }
    }
    
    private void SetupSkillAudio(GameObject skillObject)
    {
        var audioSource = skillObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
        
        if (activationSound != null)
        {
            audioSource.clip = activationSound;
        }
    }
    
    private void CreatePrefab(GameObject skillObject)
    {
        // Tạo prefab trong thư mục Prefabs
        string prefabPath = $"Assets/_Project/Prefabs/Skills/{skillName}.prefab";
        
        // Đảm bảo thư mục tồn tại
        System.IO.Directory.CreateDirectory("Assets/_Project/Prefabs/Skills");
        
        // Tạo prefab
        #if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(skillObject, prefabPath);
        #endif
        
        // Hủy object trong scene
        DestroyImmediate(skillObject);
    }
}

// Các script skill đã được tạo thành file riêng trong Assets/_Project/Scripts/AI/Skills/ 