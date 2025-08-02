using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Enhanced Boss Skill System - Tích hợp thông minh với Enhanced Boss AI
/// Automatic skill selection, intelligent targeting, performance optimized
/// </summary>
public class BossSkillSystem : MonoBehaviour
{
    [Header("🎯 Core Settings")]
    [Tooltip("Tự động kích hoạt skill theo phase và tình huống")]
    public bool autoActivateSkills = true;
    [Tooltip("Thời gian cooldown tối thiểu giữa các skill")]
    [Range(0.5f, 5f)]
    public float globalCooldown = 2f;
    [Tooltip("Có thể sử dụng nhiều skill cùng lúc")]
    public bool canUseMultipleSkills = false;
    [Tooltip("Số lượng skill tối đa có thể dùng đồng thời")]
    [Range(1, 5)]
    public int maxConcurrentSkills = 2;
    
    [Header("🎯 Targeting & Range")]
    [Tooltip("Tự động tìm và target player tốt nhất")]
    public bool intelligentTargeting = true;
    [Tooltip("Khoảng cách tối đa để sử dụng skill")]
    [Range(5f, 30f)]
    public float maxSkillRange = 15f;
    [Tooltip("Ưu tiên target có máu thấp")]
    public bool prioritizeLowHealth = true;
    [Tooltip("Ưu tiên target gần nhất")]
    public bool prioritizeClosest = false;
    
    [Header("📊 Phase Skills Configuration")]
    [Tooltip("Skills cho Phase 0 (Bắt đầu)")]
    public List<BossSkillData> phase0Skills = new List<BossSkillData>();
    [Tooltip("Skills cho Phase 1")]
    public List<BossSkillData> phase1Skills = new List<BossSkillData>();
    [Tooltip("Skills cho Phase 2")]
    public List<BossSkillData> phase2Skills = new List<BossSkillData>();
    [Tooltip("Skills cho Phase 3")]
    public List<BossSkillData> phase3Skills = new List<BossSkillData>();
    [Tooltip("Skills cho Phase 4 (Ultimate)")]
    public List<BossSkillData> phase4Skills = new List<BossSkillData>();
    
    [Header("🤖 AI Integration")]
    [Tooltip("Tích hợp với Enhanced Boss AI")]
    public bool enhancedAIIntegration = true;
    [Tooltip("Thích ứng với Boss Type")]
    public bool adaptToBossType = true;
    [Tooltip("Skill selection algorithm")]
    public SkillSelectionMode selectionMode = SkillSelectionMode.Intelligent;
    
    // === PRIVATE VARIABLES ===
    private EnemyBoss enhancedBoss;
    private Transform currentTarget;
    private float lastSkillTime = -999f;
    private float nextTargetUpdateTime = 0f;
    private Dictionary<int, List<BossSkillData>> phaseSkillsMap;
    private List<BossSkillData> currentPhaseSkills = new List<BossSkillData>();
    private List<BossSkillData> activeSkills = new List<BossSkillData>();
    
    // Performance optimization
    private const float TARGET_UPDATE_INTERVAL = 0.3f;
    private const float SKILL_EVALUATION_INTERVAL = 0.2f;
    private float nextSkillEvaluationTime = 0f;
    
    // Skill usage patterns
    private Dictionary<string, float> skillUsageHistory = new Dictionary<string, float>();
    private List<Transform> cachedPlayers = new List<Transform>();
    
    public enum SkillSelectionMode
    {
        Random,        // Ngẫu nhiên từ skills khả dụng
        Sequential,    // Lần lượt theo thứ tự
        Intelligent,   // AI chọn skill phù hợp nhất
        Reactive      // Phản ứng theo tình huống
    }
    
    [System.Serializable]
    public class BossSkillData
    {
        [Header("📋 Skill Identity")]
        public string skillName = "New Skill";
        [Tooltip("Prefab của skill")]
        public GameObject skillPrefab;
        [Tooltip("Loại skill để AI có thể phân loại")]
        public SkillCategory category = SkillCategory.Offensive;
        [Tooltip("Kích hoạt skill")]
        public bool enabled = true;
        
        [Header("⚙️ Basic Settings")]
        [Tooltip("Thời gian cooldown riêng của skill")]
        [Range(1f, 30f)]
        public float cooldown = 5f;
        [Tooltip("Xác suất kích hoạt skill khi đủ điều kiện")]
        [Range(0f, 1f)]
        public float activationChance = 0.5f;
        [Tooltip("Mức độ ưu tiên (cao hơn = được chọn nhiều hơn)")]
        [Range(1, 10)]
        public int priority = 5;
        
        [Header("📏 Range & Positioning")]
        [Tooltip("Khoảng cách tối thiểu để sử dụng")]
        [Range(0f, 20f)]
        public float minRange = 0f;
        [Tooltip("Khoảng cách tối đa để sử dụng")]
        [Range(1f, 30f)]
        public float maxRange = 10f;
        [Tooltip("Skill cần line of sight")]
        public bool requiresLineOfSight = true;
        [Tooltip("Có thể sử dụng khi di chuyển")]
        public bool canUseWhileMoving = true;
        
        [Header("🎯 Smart Conditions")]
        [Tooltip("Chỉ dùng khi boss máu thấp")]
        public bool useOnLowHealth = false;
        [Tooltip("Ngưỡng máu để kích hoạt")]
        [Range(0f, 1f)]
        public float lowHealthThreshold = 0.3f;
        [Tooltip("Chỉ dùng khi bị bao vây")]
        public bool useWhenSurrounded = false;
        [Tooltip("Số lượng player gần để kích hoạt")]
        [Range(1, 5)]
        public int surroundedThreshold = 2;
        [Tooltip("Chỉ dùng khi target ở xa")]
        public bool useOnDistantTarget = false;
        [Tooltip("Khoảng cách để coi là xa")]
        [Range(5f, 25f)]
        public float distantThreshold = 12f;
        
        [Header("🎨 Visual & Audio")]
        [Tooltip("Hiệu ứng khi kích hoạt")]
        public GameObject skillEffect;
        [Tooltip("Âm thanh khi kích hoạt")]
        public AudioClip skillSound;
        [Tooltip("Volume âm thanh")]
        [Range(0f, 1f)]
        public float soundVolume = 0.5f;
        [Tooltip("Màu sắc skill indicator")]
        public Color skillColor = Color.red;
        
        [Header("⏱️ Timing & Combo")]
        [Tooltip("Thời gian cast skill")]
        [Range(0f, 3f)]
        public float castTime = 0f;
        [Tooltip("Skills có thể combo sau skill này")]
        public List<string> comboSkills = new List<string>();
        [Tooltip("Skill không thể dùng cùng lúc")]
        public List<string> conflictingSkills = new List<string>();
        
        // Runtime data
        [HideInInspector] public float lastUseTime = -999f;
        [HideInInspector] public bool isActive = false;
        [HideInInspector] public bool isCasting = false;
        [HideInInspector] public float usageCount = 0f;
        [HideInInspector] public float successRate = 1f;
    }
    
    public enum SkillCategory
    {
        Offensive,     // Tấn công trực tiếp
        Defensive,     // Phòng thủ, shield, heal
        Mobility,      // Di chuyển, teleport, dash
        Control,       // Stun, slow, debuff
        Utility,       // Buff, summon, support
        Ultimate       // Skill mạnh nhất
    }
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        InitializeSkillSystem();
    }
    
    private void Start()
    {
        SetupEnhancedIntegration();
        CacheInitialData();
    }
    
    private void Update()
    {
        if (!autoActivateSkills) return;
        
        UpdateTargeting();
        EvaluateSkillUsage();
        UpdateActiveSkills();
    }
    
    #endregion
    
    #region Initialization
    
    private void InitializeSkillSystem()
    {
        enhancedBoss = GetComponent<EnemyBoss>();
        if (enhancedBoss == null)
        {
            Debug.LogError($"[Enhanced Skill System] {gameObject.name} requires EnemyBoss component!");
            enabled = false;
            return;
        }
        
        BuildPhaseSkillsMap();
        InitializeSkillData();
        
        Debug.Log($"[Enhanced Skill System] Initialized for {enhancedBoss.bossName}");
    }
    
    private void BuildPhaseSkillsMap()
    {
        phaseSkillsMap = new Dictionary<int, List<BossSkillData>>
        {
            [0] = phase0Skills,
            [1] = phase1Skills,
            [2] = phase2Skills,
            [3] = phase3Skills,
            [4] = phase4Skills
        };
    }
    
    private void InitializeSkillData()
    {
        var allSkills = GetAllSkills();
        foreach (var skill in allSkills)
        {
            // Initialize usage tracking
            skillUsageHistory[skill.skillName] = 0f;
            
            // Validate skill settings
            ValidateSkillSettings(skill);
        }
    }
    
    private void SetupEnhancedIntegration()
    {
        if (enhancedAIIntegration && enhancedBoss != null)
        {
            // Subscribe to boss events
            enhancedBoss.OnHealthChanged -= OnHealthChanged;
            enhancedBoss.OnHealthChanged += OnHealthChanged;
            
            // Adapt to boss type
            if (adaptToBossType)
            {
                AdaptToBossType(enhancedBoss.GetBossType());
            }
            
            // Update skills for current phase
            UpdateSkillsForPhase(enhancedBoss.GetCurrentPhase());
        }
    }
    
    private void CacheInitialData()
    {
        // Cache players for performance
        RefreshPlayerCache();
    }
    
    #endregion
    
    #region Boss Type Adaptation
    
    private void AdaptToBossType(EnemyBoss.BossType bossType)
    {
        switch (bossType)
        {
            case EnemyBoss.BossType.Aggressive:
                globalCooldown *= 0.7f;
                canUseMultipleSkills = true;
                maxConcurrentSkills = 3;
                selectionMode = SkillSelectionMode.Reactive;
                break;
                
            case EnemyBoss.BossType.Defensive:
                globalCooldown *= 1.3f;
                canUseMultipleSkills = false;
                maxConcurrentSkills = 1;
                prioritizeLowHealth = false;
                break;
                
            case EnemyBoss.BossType.Tactical:
                selectionMode = SkillSelectionMode.Intelligent;
                intelligentTargeting = true;
                canUseMultipleSkills = true;
                break;
                
            case EnemyBoss.BossType.Berserker:
                // Skills become more frequent as health decreases
                prioritizeLowHealth = true;
                break;
                
            case EnemyBoss.BossType.Balanced:
                // Keep default settings
                break;
        }
        
        Debug.Log($"[Skill System] Adapted to {bossType} boss type");
    }
    
    #endregion
    
    #region Targeting System
    
    private void UpdateTargeting()
    {
        if (Time.time < nextTargetUpdateTime) return;
        
        if (intelligentTargeting)
        {
            RefreshPlayerCache();
            currentTarget = SelectOptimalTarget();
        }
        else
        {
            currentTarget = FindNearestPlayer();
        }
        
        nextTargetUpdateTime = Time.time + TARGET_UPDATE_INTERVAL;
    }
    
    private void RefreshPlayerCache()
    {
        cachedPlayers.Clear();
        var players = FindObjectsOfType<Character>()
            .Where(c => c.CompareTag("Player") && 
                       c.gameObject.activeInHierarchy &&
                       Vector3.Distance(transform.position, c.transform.position) <= maxSkillRange * 1.2f)
            .Select(c => c.transform);
        
        cachedPlayers.AddRange(players);
    }
    
    private Transform SelectOptimalTarget()
    {
        if (cachedPlayers.Count == 0) return null;
        
        Transform bestTarget = null;
        float bestScore = float.MinValue;
        
        foreach (var player in cachedPlayers)
        {
            float score = CalculateTargetScore(player);
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = player;
            }
        }
        
        return bestTarget;
    }
    
    private float CalculateTargetScore(Transform player)
    {
        if (player == null) return float.MinValue;
        
        float distance = Vector3.Distance(transform.position, player.position);
        var character = player.GetComponent<Character>();
        
        float score = 100f;
        
        // Distance factor
        if (prioritizeClosest)
            score += Mathf.Max(0, maxSkillRange - distance) * 2f;
        else
            score += Mathf.Min(distance * 0.5f, 10f); // Slight preference for medium distance
        
        // Health factor
        if (prioritizeLowHealth && character != null)
        {
            float healthPercent = character.CurrentHealth / character.MaxHealth;
            score += (1f - healthPercent) * 25f;
        }
        
        // Line of sight bonus
        if (HasLineOfSight(player))
            score += 15f;
        
        // Current target continuity bonus
        if (player == currentTarget)
            score += 10f;
        
        // Boss type specific scoring
        score += GetBossTypeTargetBonus(player);
        
        return score;
    }
    
    private float GetBossTypeTargetBonus(Transform player)
    {
        if (enhancedBoss == null) return 0f;
        
        return enhancedBoss.GetBossType() switch
        {
            EnemyBoss.BossType.Aggressive => Vector3.Distance(transform.position, player.position) < 8f ? 10f : 0f,
            EnemyBoss.BossType.Tactical => Random.Range(-5f, 15f), // Unpredictable
            EnemyBoss.BossType.Defensive => Vector3.Distance(transform.position, player.position) > 10f ? 10f : 0f,
            _ => 0f
        };
    }
    
    private Transform FindNearestPlayer()
    {
        if (cachedPlayers.Count == 0) return null;
        
        return cachedPlayers.OrderBy(p => Vector3.Distance(transform.position, p.position)).First();
    }
    
    private bool HasLineOfSight(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        return !Physics2D.Raycast(transform.position, direction.normalized, direction.magnitude,
            LayerMask.GetMask("Walls", "Obstacles"));
    }
    
    #endregion
    
    #region Skill Evaluation & Selection
    
    private void EvaluateSkillUsage()
    {
        if (Time.time < nextSkillEvaluationTime) return;
        if (currentTarget == null) return;
        if (Time.time < lastSkillTime + globalCooldown) return;
        if (enhancedBoss != null && enhancedBoss.IsPhaseTransitioning()) return;
        
        var availableSkills = GetAvailableSkills();
        if (availableSkills.Count == 0) return;
        
        var selectedSkills = SelectSkillsToUse(availableSkills);
        
        foreach (var skill in selectedSkills)
        {
            if (CanActivateSkill(skill))
            {
                StartCoroutine(ActivateSkillCoroutine(skill));
            }
        }
        
        nextSkillEvaluationTime = Time.time + SKILL_EVALUATION_INTERVAL;
    }
    
    private List<BossSkillData> GetAvailableSkills()
    {
        var available = new List<BossSkillData>();
        
        foreach (var skill in currentPhaseSkills)
        {
            if (IsSkillAvailable(skill))
            {
                available.Add(skill);
            }
        }
        
        return available;
    }
    
    private bool IsSkillAvailable(BossSkillData skill)
    {
        if (!skill.enabled || skill.isCasting) return false;
        if (Time.time < skill.lastUseTime + skill.cooldown) return false;
        
        float distance = Vector3.Distance(transform.position, currentTarget.position);
        if (distance < skill.minRange || distance > skill.maxRange) return false;
        
        // Check specific conditions
        if (skill.useOnLowHealth && enhancedBoss.GetHealthPercent() > skill.lowHealthThreshold) return false;
        if (skill.useWhenSurrounded && GetNearbyPlayerCount() < skill.surroundedThreshold) return false;
        if (skill.useOnDistantTarget && distance < skill.distantThreshold) return false;
        if (skill.requiresLineOfSight && !HasLineOfSight(currentTarget)) return false;
        
        // Check movement restrictions
        if (!skill.canUseWhileMoving && IsMoving()) return false;
        
        // Check conflicting skills
        if (HasConflictingActiveSkills(skill)) return false;
        
        return true;
    }
    
    private List<BossSkillData> SelectSkillsToUse(List<BossSkillData> availableSkills)
    {
        var selected = new List<BossSkillData>();
        
        switch (selectionMode)
        {
            case SkillSelectionMode.Random:
                selected.Add(availableSkills[Random.Range(0, availableSkills.Count)]);
                break;
                
            case SkillSelectionMode.Sequential:
                selected.Add(GetNextSequentialSkill(availableSkills));
                break;
                
            case SkillSelectionMode.Intelligent:
                selected.AddRange(SelectIntelligentSkills(availableSkills));
                break;
                
            case SkillSelectionMode.Reactive:
                selected.AddRange(SelectReactiveSkills(availableSkills));
                break;
        }
        
        // Limit concurrent skills
        if (!canUseMultipleSkills && selected.Count > 1)
        {
            selected = new List<BossSkillData> { selected.First() };
        }
        else if (selected.Count > maxConcurrentSkills)
        {
            selected = selected.Take(maxConcurrentSkills).ToList();
        }
        
        return selected;
    }
    
    private List<BossSkillData> SelectIntelligentSkills(List<BossSkillData> availableSkills)
    {
        var selected = new List<BossSkillData>();
        
        // Score each skill based on current situation
        var scoredSkills = availableSkills.Select(skill => new
        {
            Skill = skill,
            Score = CalculateSkillScore(skill)
        }).OrderByDescending(x => x.Score).ToList();
        
        // Select best skill(s)
        var bestSkill = scoredSkills.First().Skill;
        selected.Add(bestSkill);
        
        // Look for combo opportunities
        if (canUseMultipleSkills && bestSkill.comboSkills.Count > 0)
        {
            var comboSkill = availableSkills.FirstOrDefault(s => bestSkill.comboSkills.Contains(s.skillName));
            if (comboSkill != null && !selected.Contains(comboSkill))
            {
                selected.Add(comboSkill);
            }
        }
        
        return selected;
    }
    
    private float CalculateSkillScore(BossSkillData skill)
    {
        float score = skill.priority * 10f;
        
        // Distance optimization
        float distance = Vector3.Distance(transform.position, currentTarget.position);
        float optimalRange = (skill.minRange + skill.maxRange) / 2f;
        float rangeScore = 1f - Mathf.Abs(distance - optimalRange) / optimalRange;
        score += rangeScore * 20f;
        
        // Usage frequency (prevent overuse)
        float usageFrequency = skillUsageHistory.GetValueOrDefault(skill.skillName, 0f);
        score -= usageFrequency * 5f;
        
        // Success rate
        score += skill.successRate * 10f;
        
        // Situational bonuses
        if (skill.category == SkillCategory.Defensive && enhancedBoss.GetHealthPercent() < 0.5f)
            score += 15f;
        
        if (skill.category == SkillCategory.Ultimate && enhancedBoss.GetHealthPercent() < 0.3f)
            score += 25f;
        
        // Boss type preferences
        score += GetBossTypeSkillBonus(skill);
        
        return score;
    }
    
    private float GetBossTypeSkillBonus(BossSkillData skill)
    {
        if (enhancedBoss == null) return 0f;
        
        return enhancedBoss.GetBossType() switch
        {
            EnemyBoss.BossType.Aggressive when skill.category == SkillCategory.Offensive => 10f,
            EnemyBoss.BossType.Defensive when skill.category == SkillCategory.Defensive => 10f,
            EnemyBoss.BossType.Tactical when skill.category == SkillCategory.Control => 10f,
            EnemyBoss.BossType.Berserker when skill.category == SkillCategory.Ultimate => 10f,
            _ => 0f
        };
    }
    
    private List<BossSkillData> SelectReactiveSkills(List<BossSkillData> availableSkills)
    {
        var selected = new List<BossSkillData>();
        
        // React to current situation
        float healthPercent = enhancedBoss.GetHealthPercent();
        float distance = Vector3.Distance(transform.position, currentTarget.position);
        int nearbyPlayers = GetNearbyPlayerCount();
        
        // Emergency skills when low health
        if (healthPercent < 0.3f)
        {
            var emergencySkills = availableSkills.Where(s => 
                s.category == SkillCategory.Defensive || 
                s.category == SkillCategory.Ultimate).ToList();
            
            if (emergencySkills.Count > 0)
                selected.Add(emergencySkills.OrderByDescending(s => s.priority).First());
        }
        
        // Range-based selection
        if (distance > 12f)
        {
            var rangedSkills = availableSkills.Where(s => s.category == SkillCategory.Mobility).ToList();
            if (rangedSkills.Count > 0)
                selected.Add(rangedSkills.First());
        }
        
        // Multi-target when surrounded
        if (nearbyPlayers >= 2)
        {
            var aoeSkills = availableSkills.Where(s => s.useWhenSurrounded).ToList();
            if (aoeSkills.Count > 0)
                selected.Add(aoeSkills.First());
        }
        
        // Default to highest priority if no reactive skill selected
        if (selected.Count == 0 && availableSkills.Count > 0)
        {
            selected.Add(availableSkills.OrderByDescending(s => s.priority).First());
        }
        
        return selected;
    }
    
    private BossSkillData GetNextSequentialSkill(List<BossSkillData> availableSkills)
    {
        // Simple sequential selection
        return availableSkills.OrderBy(s => s.lastUseTime).First();
    }
    
    #endregion
    
    #region Skill Activation
    
    private bool CanActivateSkill(BossSkillData skill)
    {
        if (activeSkills.Count >= maxConcurrentSkills) return false;
        
        // Final validation before activation
        return Random.Range(0f, 1f) <= skill.activationChance;
    }
    
    private IEnumerator ActivateSkillCoroutine(BossSkillData skill)
    {
        skill.isCasting = true;
        activeSkills.Add(skill);
        
        // Cast time
        if (skill.castTime > 0f)
        {
            yield return new WaitForSeconds(skill.castTime);
        }
        
        // Activate the skill
        bool success = ActivateSkill(skill);
        
        // Update usage statistics
        UpdateSkillStatistics(skill, success);
        
        skill.isCasting = false;
        skill.lastUseTime = Time.time;
        lastSkillTime = Time.time;
        
        // Remove from active skills after a delay
        yield return new WaitForSeconds(1f);
        activeSkills.Remove(skill);
    }
    
    private bool ActivateSkill(BossSkillData skill)
    {
        if (skill.skillPrefab == null) return false;
        
        try
        {
            Vector3 skillPosition = CalculateSkillPosition(skill);
            Quaternion skillRotation = CalculateSkillRotation(skill);
            
            // Instantiate skill
            GameObject skillInstance = Instantiate(skill.skillPrefab, skillPosition, skillRotation);
            
            // Apply skill color if possible
            ApplySkillVisuals(skillInstance, skill);
            
            // Create visual effects
            if (skill.skillEffect != null)
            {
                Instantiate(skill.skillEffect, skillPosition, skillRotation);
            }
            
            // Play sound
            if (skill.skillSound != null)
            {
                AudioSource.PlayClipAtPoint(skill.skillSound, skillPosition, skill.soundVolume);
            }
            
            Debug.Log($"[Enhanced Skill] {enhancedBoss.bossName} used {skill.skillName}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Enhanced Skill] Failed to activate {skill.skillName}: {e.Message}");
            return false;
        }
    }
    
    private Vector3 CalculateSkillPosition(BossSkillData skill)
    {
        switch (skill.category)
        {
            case SkillCategory.Offensive:
                // Aim at target
                return currentTarget != null ? 
                    Vector3.Lerp(transform.position, currentTarget.position, 0.3f) : 
                    transform.position;
                    
            case SkillCategory.Defensive:
                // At boss position
                return transform.position;
                
            case SkillCategory.Mobility:
                // Behind or around target
                if (currentTarget != null)
                {
                    Vector3 direction = (currentTarget.position - transform.position).normalized;
                    return currentTarget.position + direction * 3f;
                }
                return transform.position;
                
            default:
                return transform.position;
        }
    }
    
    private Quaternion CalculateSkillRotation(BossSkillData skill)
    {
        if (currentTarget != null)
        {
            Vector3 direction = (currentTarget.position - transform.position).normalized;
            return Quaternion.LookRotation(Vector3.forward, direction);
        }
        return Quaternion.identity;
    }
    
    private void ApplySkillVisuals(GameObject skillInstance, BossSkillData skill)
    {
        var renderer = skillInstance.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = skill.skillColor;
        }
    }
    
    #endregion
    
    #region Phase Management
    
    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        if (enhancedBoss != null)
        {
            UpdateSkillsForPhase(enhancedBoss.GetCurrentPhase());
        }
    }
    
    private void UpdateSkillsForPhase(int phase)
    {
        currentPhaseSkills.Clear();
        
        // Add skills from current phase
        if (phaseSkillsMap.ContainsKey(phase))
        {
            currentPhaseSkills.AddRange(phaseSkillsMap[phase].Where(s => s.enabled));
        }
        
        // Add carry-over skills from previous phases (for continuity)
        for (int i = 0; i < phase; i++)
        {
            if (phaseSkillsMap.ContainsKey(i))
            {
                var carryOverSkills = phaseSkillsMap[i].Where(s => 
                    s.enabled && 
                    s.category == SkillCategory.Ultimate).ToList();
                
                currentPhaseSkills.AddRange(carryOverSkills);
            }
        }
        
        Debug.Log($"[Enhanced Skill] Phase {phase}: {currentPhaseSkills.Count} skills available");
    }
    
    #endregion
    
    #region Utility Methods
    
    private void UpdateActiveSkills()
    {
        // Clean up finished active skills
        activeSkills.RemoveAll(s => !s.isCasting && Time.time > s.lastUseTime + 2f);
    }
    
    private int GetNearbyPlayerCount()
    {
        return cachedPlayers.Count(p => Vector3.Distance(transform.position, p.position) <= 5f);
    }
    
    private bool IsMoving()
    {
        var navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        return navAgent != null && navAgent.velocity.magnitude > 0.1f;
    }
    
    private bool HasConflictingActiveSkills(BossSkillData skill)
    {
        return activeSkills.Any(active => skill.conflictingSkills.Contains(active.skillName));
    }
    
    private void UpdateSkillStatistics(BossSkillData skill, bool success)
    {
        skill.usageCount++;
        skillUsageHistory[skill.skillName] = skill.usageCount;
        
        // Update success rate with moving average
        skill.successRate = (skill.successRate * 0.8f) + (success ? 0.2f : 0f);
    }
    
    private void ValidateSkillSettings(BossSkillData skill)
    {
        if (skill.maxRange < skill.minRange)
        {
            Debug.LogWarning($"[Skill System] {skill.skillName}: maxRange < minRange, auto-correcting");
            skill.maxRange = skill.minRange + 1f;
        }
        
        if (skill.cooldown < 0.5f)
        {
            Debug.LogWarning($"[Skill System] {skill.skillName}: cooldown too low, setting to 0.5f");
            skill.cooldown = 0.5f;
        }
    }
    
    private List<BossSkillData> GetAllSkills()
    {
        var allSkills = new List<BossSkillData>();
        foreach (var skillList in phaseSkillsMap.Values)
        {
            allSkills.AddRange(skillList);
        }
        return allSkills;
    }
    
    #endregion
    
    #region Public API
    
    public List<BossSkillData> GetCurrentSkills() => new List<BossSkillData>(currentPhaseSkills);
    
    public List<BossSkillData> GetActiveSkills() => new List<BossSkillData>(activeSkills);
    
    public bool IsSkillOnCooldown(string skillName)
    {
        var skill = currentPhaseSkills.FirstOrDefault(s => s.skillName == skillName);
        return skill != null && Time.time < skill.lastUseTime + skill.cooldown;
    }
    
    public void ForceActivateSkill(string skillName)
    {
        var skill = currentPhaseSkills.FirstOrDefault(s => s.skillName == skillName && s.enabled);
        if (skill != null)
        {
            StartCoroutine(ActivateSkillCoroutine(skill));
        }
    }
    
    [ContextMenu("Test Activate Random Skill")]
    public void TestActivateRandomSkill()
    {
        if (currentPhaseSkills.Count > 0)
        {
            var randomSkill = currentPhaseSkills[Random.Range(0, currentPhaseSkills.Count)];
            ForceActivateSkill(randomSkill.skillName);
        }
    }
    
    public void SetTarget(Transform target) => currentTarget = target;
    
    public Transform GetCurrentTarget() => currentTarget;
    
    #endregion
    
    #region Cleanup
    
    private void OnDestroy()
    {
        if (enhancedBoss != null)
        {
            enhancedBoss.OnHealthChanged -= OnHealthChanged;
        }
    }
    
    private void OnDisable()
    {
        if (enhancedBoss != null)
        {
            enhancedBoss.OnHealthChanged -= OnHealthChanged;
        }
    }
    
    #endregion
} 