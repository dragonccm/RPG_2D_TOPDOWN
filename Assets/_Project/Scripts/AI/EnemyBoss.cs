using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

/// <summary>
/// Enhanced Boss AI System với tích hợp thông minh, dễ setup và linh hoạt
/// Tận dụng hệ thống EnemyAIController, BossSkillSystem và phase system có sẵn
/// </summary>
public class EnemyBoss : Enemy
{
    [Header("🎯 Boss Core Settings")]
    [Tooltip("Tên Boss để hiển thị")]
    public string bossName = "Boss";
    [Tooltip("Level của Boss")]
    public int bossLevel = 1;
    [Tooltip("Loại Boss (ảnh hưởng đến AI behavior)")]
    public BossType bossType = BossType.Balanced;
    
    [Header("📊 Phase System")]
    [Tooltip("Số lượng phase của Boss")]
    [Range(1, 5)]
    public int totalPhases = 3;
    [Tooltip("Phần trăm máu để chuyển phase (từ cao xuống thấp)")]
    public float[] phaseHealthThresholds = { 0.7f, 0.4f, 0.15f };
    [Tooltip("Tự động chuyển phase khi đạt ngưỡng máu")]
    public bool autoPhaseTransition = true;
    [Tooltip("Thời gian chuyển phase (hiệu ứng)")]
    [Range(0.5f, 3f)]
    public float phaseTransitionDuration = 1.5f;
    
    [Header("🎯 Combat Ranges")]
    [Tooltip("Khoảng cách lý tưởng để Boss hoạt động")]
    [Range(5f, 20f)]
    public float optimalCombatRange = 10f;
    [Tooltip("Khoảng cách tối thiểu (Boss sẽ lùi lại)")]
    [Range(1f, 10f)]
    public float minimumDistance = 3f;
    [Tooltip("Khoảng cách tối đa trước khi Boss tiến lại gần")]
    [Range(10f, 30f)]
    public float maximumDistance = 15f;
    
    [Header("⚡ Movement & Speed")]
    [Tooltip("Tốc độ di chuyển cơ bản")]
    [Range(1f, 10f)]
    public float baseMovementSpeed = 4f;
    [Tooltip("Tốc độ xoay (độ/giây)")]
    [Range(90f, 360f)]
    public float rotationSpeed = 180f;
    [Tooltip("Tăng tốc độ theo phase (% mỗi phase)")]
    [Range(0f, 0.5f)]
    public float speedIncreasePerPhase = 0.15f;
    
    [Header("🔥 Skill Integration")]
    [Tooltip("Sử dụng BossSkillSystem tích hợp")]
    public bool useSkillSystem = true;
    [Tooltip("Aggressive Level - càng cao càng hay dùng skill")]
    [Range(0f, 2f)]
    public float aggressiveLevel = 1f;
    [Tooltip("Kích hoạt skill khi chuyển phase")]
    public bool skillOnPhaseChange = true;
    [Tooltip("Kích hoạt skill khi máu thấp")]
    public bool skillOnLowHealth = true;
    [Tooltip("Ngưỡng máu thấp để kích hoạt skill đặc biệt (Boss specific)")]
    [Range(0.1f, 0.5f)]
    public new float lowHealthThreshold = 0.25f; // Sử dụng 'new' để hide inherited field
    
    [Header("🎨 Visual & Effects")]
    [Tooltip("Hiệu ứng chuyển phase")]
    public GameObject phaseTransitionEffect;
    [Tooltip("Màu sắc từng phase")]
    public Color[] phaseColors = { Color.white, Color.yellow, Color.orange, Color.red, Color.purple };
    [Tooltip("Scale size từng phase")]
    public float[] phaseSizeMultipliers = { 1f, 1.1f, 1.25f, 1.4f, 1.6f };
    
    [Header("🧠 AI Behavior")]
    [Tooltip("Boss có thể teleport khi kẹt")]
    public bool canTeleportWhenStuck = true;
    [Tooltip("Boss có thể gọi minions")]
    public bool canSummonMinions = false;
    [Tooltip("Boss có thể tự heal")]
    public bool canSelfHeal = false;
    [Tooltip("Boss có thể tạo clone")]
    public bool canCreateClones = false;
    [Tooltip("Độ thông minh AI (0-2: Basic, Intermediate, Advanced)")]
    [Range(0, 2)]
    public int aiIntelligenceLevel = 1;
    
    // === PRIVATE VARIABLES ===
    private int currentPhase = 0;
    private bool isPhaseTransitioning = false;
    private float lastPhaseChangeTime = 0f;
    private BossSkillSystem skillSystem;
    private EnemyAIController aiController;
    
    // Performance optimization
    private float nextAIUpdateTime = 0f;
    private float nextMovementUpdateTime = 0f;
    private float AI_UPDATE_INTERVAL = 0.1f; // Thay từ const thành field thường
    private const float MOVEMENT_UPDATE_INTERVAL = 0.05f;
    
    // Visual components cache
    private SpriteRenderer[] spriteRenderers;
    private Vector3 originalScale;
    private Color originalColor;
    
    // AI State tracking
    private BossAIState currentAIState = BossAIState.Idle;
    private float lastAttackTime = 0f;
    private float lastSkillTime = 0f;
    private Vector3 lastValidPosition;
    private int stuckCounter = 0;
    
    // Enhanced targeting
    private List<Transform> detectedPlayers = new List<Transform>();
    private Transform priorityTarget;
    private float lastTargetEvaluation = 0f;
    
    public enum BossType
    {
        Aggressive,    // Hay tấn công, ít phòng thủ
        Defensive,     // Thích phòng thủ, dùng shield
        Balanced,      // Cân bằng giữa tấn công và phòng thủ
        Tactical,      // Thông minh, dùng skill phức tạp
        Berserker      // Càng ít máu càng mạnh
    }
    
    public enum BossAIState
    {
        Idle,          // Đứng yên, tìm target
        Pursuing,      // Đuổi theo target
        Combat,        // Đang chiến đấu
        Retreating,    // Lùi lại để tạo khoảng cách
        Casting,       // Đang cast skill
        Stunned,       // Bị choáng
        Transitioning  // Đang chuyển phase
    }
    
    #region Unity Lifecycle
    
    protected override void Start()
    {
        base.Start();
        InitializeEnhancedBoss();
    }
    
    protected override void Update()
    {
        if (!isActiveAndEnabled) return;
        
        try
        {
            base.Update(); // Gọi Enemy base logic
            
            // Enhanced AI updates với throttling
            if (Time.time >= nextAIUpdateTime)
            {
                UpdateEnhancedAI();
                nextAIUpdateTime = Time.time + AI_UPDATE_INTERVAL;
            }
            
            // Movement updates
            if (Time.time >= nextMovementUpdateTime && !isPhaseTransitioning)
            {
                UpdateEnhancedMovement();
                nextMovementUpdateTime = Time.time + MOVEMENT_UPDATE_INTERVAL;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Enhanced Boss AI] Error in {bossName}: {e.Message}");
            enabled = false;
        }
    }
    
    #endregion
    
    #region Initialization
    
    /// <summary>
    /// Khởi tạo Enhanced Boss với tích hợp thông minh
    /// </summary>
    private void InitializeEnhancedBoss()
    {
        // Cache components
        CacheComponents();
        
        // Setup skill system integration
        SetupSkillSystemIntegration();
        
        // Setup AI controller integration
        SetupAIControllerIntegration();
        
        // Optimize for performance
        OptimizeComponents();
        
        // Initialize phase system
        InitializePhaseSystem();
        
        // Setup event subscriptions
        SetupEventSubscriptions();
        
        Debug.Log($"[Enhanced Boss] {bossName} initialized successfully");
    }
    
    private void CacheComponents()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        originalScale = transform.localScale;
        if (spriteRenderers.Length > 0)
            originalColor = spriteRenderers[0].color;
        
        aiController = GetComponent<EnemyAIController>();
        lastValidPosition = transform.position;
    }
    
    private void SetupSkillSystemIntegration()
    {
        if (useSkillSystem)
        {
            skillSystem = GetComponent<BossSkillSystem>();
            if (skillSystem == null)
            {
                skillSystem = gameObject.AddComponent<BossSkillSystem>();
            }
            
            // Intelligent skill system setup based on boss type
            ConfigureSkillSystemByType();
        }
    }
    
    private void SetupAIControllerIntegration()
    {
        if (aiController != null)
        {
            // Configure AI based on intelligence level
            ConfigureAIByIntelligenceLevel();
        }
    }
    
    private void OptimizeComponents()
    {
        var navAgent = GetComponent<NavMeshAgent>();
        if (navAgent != null)
        {
            // Optimize for 2D and performance
            navAgent.updateRotation = false;
            navAgent.updateUpAxis = false;
            navAgent.radius = 0.5f;
            navAgent.height = 1f;
            navAgent.speed = baseMovementSpeed;
            navAgent.acceleration = 15f;
            navAgent.angularSpeed = rotationSpeed;
        }
        
        // Optimize colliders
        var colliders = GetComponents<Collider2D>();
        foreach (var collider in colliders)
        {
            if (collider is CircleCollider2D)
                collider.isTrigger = true; // For detection
            else
                collider.isTrigger = false; // For physics
        }
    }
    
    private void InitializePhaseSystem()
    {
        // Validate phase arrays
        if (phaseHealthThresholds.Length != totalPhases - 1)
        {
            Debug.LogWarning($"[{bossName}] Phase thresholds count mismatch. Auto-generating...");
            GeneratePhaseThresholds();
        }
        
        // Apply initial phase settings
        ApplyPhaseSettings(0);
    }
    
    private void SetupEventSubscriptions()
    {
        // Unsubscribe first to prevent duplicates
        OnHealthChanged -= HandleHealthChanged;
        OnHealthChanged += HandleHealthChanged;
        
        OnDeath -= HandleBossDeath;
        OnDeath += HandleBossDeath;
    }
    
    #endregion
    
    #region Enhanced AI System
    
    /// <summary>
    /// Enhanced AI update với decision making thông minh
    /// </summary>
    private void UpdateEnhancedAI()
    {
        // Update target evaluation
        UpdateTargetEvaluation();
        
        // State machine logic
        UpdateAIStateMachine();
        
        // Skill usage decision
        EvaluateSkillUsage();
        
        // Special abilities based on boss type
        HandleBossTypeSpecialBehavior();
    }
    
    private void UpdateTargetEvaluation()
    {
        if (Time.time - lastTargetEvaluation < 0.5f) return;
        
        detectedPlayers.Clear();
        var players = FindObjectsOfType<Character>()
            .Where(c => c.CompareTag("Player") && Vector3.Distance(transform.position, c.transform.position) <= chaseRange)
            .Select(c => c.transform);
        
        detectedPlayers.AddRange(players);
        
        // Intelligent target prioritization
        priorityTarget = EvaluatePriorityTarget();
        
        lastTargetEvaluation = Time.time;
    }
    
    private Transform EvaluatePriorityTarget()
    {
        if (detectedPlayers.Count == 0) return null;
        
        Transform bestTarget = null;
        float bestScore = float.MinValue;
        
        foreach (var player in detectedPlayers)
        {
            float score = CalculateTargetPriorityScore(player);
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = player;
            }
        }
        
        return bestTarget;
    }
    
    private float CalculateTargetPriorityScore(Transform target)
    {
        if (target == null) return float.MinValue;
        
        float distance = Vector3.Distance(transform.position, target.position);
        var character = target.GetComponent<Character>();
        
        float score = 100f;
        
        // Distance factor (closer = higher priority)
        score += Mathf.Max(0, 20f - distance);
        
        // Health factor (lower health = higher priority for aggressive bosses)
        if (character != null && bossType == BossType.Aggressive)
        {
            float healthPercent = character.CurrentHealth / character.MaxHealth;
            score += (1f - healthPercent) * 30f;
        }
        
        // Line of sight factor
        if (HasLineOfSight(target))
            score += 20f;
        
        // Current target continuity bonus
        if (target == priorityTarget)
            score += 15f;
        
        return score;
    }
    
    private bool HasLineOfSight(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        return !Physics2D.Raycast(transform.position, direction.normalized, direction.magnitude, 
            LayerMask.GetMask("Walls", "Obstacles"));
    }
    
    private void UpdateAIStateMachine()
    {
        BossAIState newState = DetermineNextAIState();
        
        if (newState != currentAIState)
        {
            ExitAIState(currentAIState);
            currentAIState = newState;
            EnterAIState(newState);
        }
        
        ExecuteAIState(currentAIState);
    }
    
    private BossAIState DetermineNextAIState()
    {
        if (isPhaseTransitioning) return BossAIState.Transitioning;
        
        if (priorityTarget == null) return BossAIState.Idle;
        
        float distanceToTarget = Vector3.Distance(transform.position, priorityTarget.position);
        
        // State decision based on distance and boss type
        if (distanceToTarget <= minimumDistance)
            return BossAIState.Retreating;
        else if (distanceToTarget > maximumDistance)
            return BossAIState.Pursuing;
        else if (distanceToTarget <= optimalCombatRange)
            return BossAIState.Combat;
        else
            return BossAIState.Pursuing;
    }
    
    private void EnterAIState(BossAIState state)
    {
        switch (state)
        {
            case BossAIState.Combat:
                lastAttackTime = Time.time;
                break;
            case BossAIState.Casting:
                // Prepare for skill casting
                break;
        }
    }
    
    private void ExecuteAIState(BossAIState state)
    {
        switch (state)
        {
            case BossAIState.Idle:
                ExecuteIdleState();
                break;
            case BossAIState.Pursuing:
                ExecutePursuingState();
                break;
            case BossAIState.Combat:
                ExecuteCombatState();
                break;
            case BossAIState.Retreating:
                ExecuteRetreatingState();
                break;
            case BossAIState.Casting:
                ExecuteCastingState();
                break;
        }
    }
    
    private void ExitAIState(BossAIState state)
    {
        // Cleanup when exiting states
    }
    
    #endregion
    
    #region AI State Implementations
    
    private void ExecuteIdleState()
    {
        // Look for targets, patrol if needed
        if (aiController != null && aiController.patrolState != null)
        {
            aiController.ChangeState(aiController.patrolState);
        }
    }
    
    private void ExecutePursuingState()
    {
        if (priorityTarget == null) return;
        
        if (movementController != null)
        {
            movementController.MoveTo(priorityTarget.position);
        }
        
        // Update AI controller
        if (aiController != null)
        {
            aiController.playerTarget = priorityTarget;
            aiController.ChangeState(aiController.chaseState);
        }
    }
    
    private void ExecuteCombatState()
    {
        if (priorityTarget == null) return;
        
        // Stop movement for combat
        if (movementController != null)
        {
            movementController.Stop();
        }
        
        // Face target
        FaceTarget(priorityTarget);
        
        // Attack logic
        if (Time.time - lastAttackTime >= GetAttackCooldown())
        {
            PerformAttack();
            lastAttackTime = Time.time;
        }
        
        // Update AI controller
        if (aiController != null)
        {
            aiController.playerTarget = priorityTarget;
            aiController.ChangeState(aiController.attackState);
        }
    }
    
    private void ExecuteRetreatingState()
    {
        if (priorityTarget == null) return;
        
        // Calculate retreat position
        Vector3 retreatDirection = (transform.position - priorityTarget.position).normalized;
        Vector3 retreatPosition = transform.position + retreatDirection * minimumDistance;
        
        if (movementController != null)
        {
            movementController.MoveTo(retreatPosition);
        }
    }
    
    private void ExecuteCastingState()
    {
        // Handled by skill system
    }
    
    #endregion
    
    #region Enhanced Movement
    
    private void UpdateEnhancedMovement()
    {
        // Check if stuck
        CheckIfStuck();
        
        // Update rotation smoothly
        UpdateSmoothRotation();
        
        // Apply phase speed modifiers
        ApplyPhaseSpeedModification();
    }
    
    private void CheckIfStuck()
    {
        if (Vector3.Distance(transform.position, lastValidPosition) < 0.1f)
        {
            stuckCounter++;
            if (stuckCounter > 30 && canTeleportWhenStuck) // ~3 seconds at 0.1s intervals
            {
                var navAgent = GetComponent<NavMeshAgent>();
                TryTeleportNearPlayer(navAgent);
                stuckCounter = 0;
            }
        }
        else
        {
            lastValidPosition = transform.position;
            stuckCounter = 0;
        }
    }
    
    /// <summary>
    /// Thử teleport đến gần player
    /// </summary>
    private void TryTeleportNearPlayer(NavMeshAgent navAgent)
    {
        Vector3 randomOffset = new Vector3(Random.insideUnitCircle.x * 5f, Random.insideUnitCircle.y * 5f, 0f);
        Vector3 teleportPosition = priorityTarget.position + randomOffset;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(teleportPosition, out hit, 5f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            navAgent.ResetPath();
            Debug.LogError("Boss bị kẹt, đã teleport đến vị trí mới");
        }
    }
    
    private void UpdateSmoothRotation()
    {
        if (priorityTarget != null && currentAIState == BossAIState.Combat)
        {
            FaceTarget(priorityTarget);
        }
    }
    
    private void FaceTarget(Transform target)
    {
        Vector3 direction = (target.position - transform.position).normalized;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float currentAngle = transform.eulerAngles.z;
        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * rotationSpeed / 60f);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);
    }
    
    private void ApplyPhaseSpeedModification()
    {
        var navAgent = GetComponent<NavMeshAgent>();
        if (navAgent != null)
        {
            float speedMultiplier = 1f + (currentPhase * speedIncreasePerPhase);
            navAgent.speed = baseMovementSpeed * speedMultiplier;
        }
    }
    
    #endregion
    
    #region Combat System
    
    private float GetAttackCooldown()
    {
        // Attack speed varies by boss type
        float baseCooldown = 2f;
        return bossType switch
        {
            BossType.Aggressive => baseCooldown * 0.7f,
            BossType.Berserker => baseCooldown * (2f - GetHealthPercent()), // Faster when low health
            BossType.Defensive => baseCooldown * 1.3f,
            BossType.Tactical => baseCooldown * (1f + Random.Range(-0.3f, 0.3f)), // Unpredictable
            _ => baseCooldown
        };
    }
    
    private void PerformAttack()
    {
        var attackController = GetComponent<EnemyAttackController>();
        if (attackController != null && priorityTarget != null)
        {
            attackController.Attack(priorityTarget);
        }
    }
    
    #endregion
    
    #region Skill System Integration
    
    private void ConfigureSkillSystemByType()
    {
        if (skillSystem == null) return;
        
        // Configure based on boss type
        switch (bossType)
        {
            case BossType.Aggressive:
                skillSystem.globalCooldown = 1.5f;
                skillSystem.canUseMultipleSkills = true;
                break;
            case BossType.Defensive:
                skillSystem.globalCooldown = 3f;
                skillSystem.canUseMultipleSkills = false;
                break;
            case BossType.Tactical:
                skillSystem.globalCooldown = 2f;
                skillSystem.canUseMultipleSkills = true;
                break;
            case BossType.Berserker:
                skillSystem.globalCooldown = 2.5f;
                break;
        }
        
        skillSystem.maxSkillRange = maximumDistance;
    }
    
    private void EvaluateSkillUsage()
    {
        if (!useSkillSystem || skillSystem == null || priorityTarget == null) return;
        if (Time.time - lastSkillTime < skillSystem.globalCooldown * (2f - aggressiveLevel)) return;
        
        // Intelligent skill usage based on situation
        bool shouldUseSkill = false;
        
        // Distance-based skill usage
        float distance = Vector3.Distance(transform.position, priorityTarget.position);
        if (distance > optimalCombatRange * 0.8f)
            shouldUseSkill = true;
        
        // Health-based skill usage
        if (skillOnLowHealth && GetHealthPercent() <= lowHealthThreshold)
            shouldUseSkill = true;
        
        // Boss type specific logic
        shouldUseSkill |= EvaluateSkillUsageByType(distance);
        
        if (shouldUseSkill && Random.Range(0f, 1f) < aggressiveLevel * 0.5f)
        {
            currentAIState = BossAIState.Casting;
            skillSystem.TestActivateRandomSkill();
            lastSkillTime = Time.time;
        }
    }
    
    private bool EvaluateSkillUsageByType(float distanceToTarget)
    {
        return bossType switch
        {
            BossType.Aggressive => Random.Range(0f, 1f) < 0.3f,
            BossType.Tactical => distanceToTarget > optimalCombatRange || Random.Range(0f, 1f) < 0.2f,
            BossType.Berserker => GetHealthPercent() < 0.5f && Random.Range(0f, 1f) < 0.4f,
            BossType.Defensive => GetHealthPercent() < 0.7f && Random.Range(0f, 1f) < 0.25f,
            _ => Random.Range(0f, 1f) < 0.15f
        };
    }
    
    #endregion
    
    #region Phase System
    
    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (!autoPhaseTransition || isPhaseTransitioning) return;
        
        float healthPercent = currentHealth / maxHealth;
        
        // Check for phase transition
        for (int i = currentPhase; i < phaseHealthThresholds.Length; i++)
        {
            if (healthPercent <= phaseHealthThresholds[i])
            {
                StartPhaseTransition(i + 1);
                break;
            }
        }
    }
    
    private void StartPhaseTransition(int newPhase)
    {
        if (newPhase == currentPhase || newPhase >= totalPhases) return;
        
        currentPhase = newPhase;
        isPhaseTransitioning = true;
        currentAIState = BossAIState.Transitioning;
        
        StartCoroutine(PhaseTransitionCoroutine());
        
        Debug.Log($"[{bossName}] Transitioning to Phase {currentPhase + 1}");
    }
    
    private IEnumerator PhaseTransitionCoroutine()
    {
        // Disable AI temporarily
        if (aiController != null) aiController.enabled = false;
        
        // Visual effects
        if (phaseTransitionEffect != null)
        {
            var effect = Instantiate(phaseTransitionEffect, transform.position, Quaternion.identity);
            Destroy(effect, phaseTransitionDuration);
        }
        
        // Phase transition animation
        yield return StartCoroutine(AnimatePhaseTransition());
        
        // Apply new phase settings
        ApplyPhaseSettings(currentPhase);
        
        // Activate phase skill if enabled
        if (skillOnPhaseChange && skillSystem != null)
        {
            skillSystem.TestActivateRandomSkill();
        }
        
        // Re-enable AI
        if (aiController != null) aiController.enabled = true;
        
        isPhaseTransitioning = false;
        lastPhaseChangeTime = Time.time;
        
        InvokePhaseChanged(currentPhase);
    }
    
    private IEnumerator AnimatePhaseTransition()
    {
        float elapsed = 0f;
        Color startColor = spriteRenderers.Length > 0 ? spriteRenderers[0].color : Color.white;
        Color targetColor = currentPhase < phaseColors.Length ? phaseColors[currentPhase] : startColor;
        Vector3 targetScale = originalScale * (currentPhase < phaseSizeMultipliers.Length ? phaseSizeMultipliers[currentPhase] : 1f);
        
        while (elapsed < phaseTransitionDuration)
        {
            float t = elapsed / phaseTransitionDuration;
            
            // Color transition
            foreach (var renderer in spriteRenderers)
            {
                renderer.color = Color.Lerp(startColor, targetColor, t);
            }
            
            // Scale transition
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Ensure final values
        foreach (var renderer in spriteRenderers)
        {
            renderer.color = targetColor;
        }
        transform.localScale = targetScale;
    }
    
    private void ApplyPhaseSettings(int phase)
    {
        // Update phase count for other systems
        phaseCount = phase + 1;
        
        // Update skill system for new phase
        if (skillSystem != null)
        {
            // This will be handled by BossSkillSystem automatically
        }
        
        // Boss type specific phase bonuses
        ApplyPhaseTypeBonus(phase);
    }
    
    private void ApplyPhaseTypeBonus(int phase)
    {
        switch (bossType)
        {
            case BossType.Berserker:
                // Increase damage and speed as health decreases
                float healthPercent = GetHealthPercent();
                SetDamageMultiplier(1f + (1f - healthPercent) * 0.5f);
                SetSpeedMultiplier(1f + (1f - healthPercent) * 0.3f);
                break;
                
            case BossType.Defensive:
                // Increase defense in later phases
                SetDefenseMultiplier(1f + phase * 0.2f);
                break;
                
            case BossType.Aggressive:
                // Increase attack speed in later phases
                SetAttackSpeedMultiplier(1f + phase * 0.25f);
                break;
        }
    }
    
    private void GeneratePhaseThresholds()
    {
        phaseHealthThresholds = new float[totalPhases - 1];
        for (int i = 0; i < phaseHealthThresholds.Length; i++)
        {
            phaseHealthThresholds[i] = 1f - ((float)(i + 1) / totalPhases);
        }
    }
    
    #endregion
    
    #region Boss Type Specific Behavior
    
    private void HandleBossTypeSpecialBehavior()
    {
        switch (bossType)
        {
            case BossType.Tactical:
                HandleTacticalBehavior();
                break;
            case BossType.Defensive:
                HandleDefensiveBehavior();
                break;
            case BossType.Berserker:
                HandleBerserkerBehavior();
                break;
        }
    }
    
    private void HandleTacticalBehavior()
    {
        // Tactical bosses change patterns unpredictably
        if (Random.Range(0f, 1f) < 0.1f)
        {
            // Sometimes change target even if current is valid
            var alternativeTarget = detectedPlayers.Where(p => p != priorityTarget).FirstOrDefault();
            if (alternativeTarget != null)
                priorityTarget = alternativeTarget;
        }
    }
    
    private void HandleDefensiveBehavior()
    {
        // Defensive bosses prefer to keep distance
        if (priorityTarget != null)
        {
            float distance = Vector3.Distance(transform.position, priorityTarget.position);
            if (distance < optimalCombatRange * 0.7f)
            {
                currentAIState = BossAIState.Retreating;
            }
        }
    }
    
    private void HandleBerserkerBehavior()
    {
        // Berserker bosses become more aggressive as health decreases
        float healthPercent = GetHealthPercent();
        if (healthPercent < 0.3f)
        {
            // Override minimum distance when in berserker mode
            minimumDistance = 1f;
            aggressiveLevel = Mathf.Min(2f, aggressiveLevel + (1f - healthPercent));
        }
    }
    
    #endregion
    
    #region AI Intelligence Configuration
    
    private void ConfigureAIByIntelligenceLevel()
    {
        switch (aiIntelligenceLevel)
        {
            case 0: // Basic
                AI_UPDATE_INTERVAL = 0.2f;
                break;
            case 1: // Intermediate
                AI_UPDATE_INTERVAL = 0.1f;
                break;
            case 2: // Advanced
                AI_UPDATE_INTERVAL = 0.05f;
                break;
        }
    }
    
    #endregion
    
    #region Event Handlers
    
    private void HandleBossDeath()
    {
        // Cleanup and death effects
        if (phaseTransitionEffect != null)
        {
            var deathEffect = Instantiate(phaseTransitionEffect, transform.position, Quaternion.identity);
            Destroy(deathEffect, 3f);
        }
        
        Debug.Log($"[{bossName}] has been defeated!");
    }
    
    #endregion
    
    #region Target Override
    
    protected override Transform EvaluatePlayerTargetCandidates(List<Transform> candidates)
    {
        // Use our enhanced priority target system
        return priorityTarget ?? base.EvaluatePlayerTargetCandidates(candidates);
    }
    
    #endregion
    
    #region Public API
    
    public int GetCurrentPhase() => currentPhase;
    public int GetTotalPhases() => totalPhases;
    public bool IsPhaseTransitioning() => isPhaseTransitioning;
    public BossAIState GetCurrentAIState() => currentAIState;
    public BossType GetBossType() => bossType;
    public float GetAggressiveLevel() => aggressiveLevel;
    
    public void ForceBossAction(string action)
    {
        switch (action.ToLower())
        {
            case "skill":
                if (skillSystem != null) skillSystem.TestActivateRandomSkill();
                break;
            case "phase":
                if (currentPhase < totalPhases - 1) StartPhaseTransition(currentPhase + 1);
                break;
            case "teleport":
                if (canTeleportWhenStuck)
                {
                    var navAgent = GetComponent<NavMeshAgent>();
                    TryTeleportNearPlayer(navAgent);
                }
                break;
        }
    }
    
    #endregion
    
    #region Gizmos & Debug
    
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Enhanced gizmos
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, optimalCombatRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minimumDistance);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maximumDistance);
        
        // Show AI state and target info - SAFE CHECK
        if (Application.isPlaying)
        {
            #if UNITY_EDITOR
            string priorityTargetName = "None";
            if (priorityTarget != null && priorityTarget.gameObject != null)
            {
                try
                {
                    priorityTargetName = priorityTarget.name;
                }
                catch
                {
                    priorityTargetName = "Destroyed";
                }
            }
            
            UnityEditor.Handles.Label(transform.position + Vector3.up * 4f,
                $"{bossName} (Lv.{bossLevel})\n" +
                $"Phase: {currentPhase + 1}/{totalPhases}\n" +
                $"Health: {GetHealthPercent():P0}\n" +
                $"AI State: {currentAIState}\n" +
                $"Type: {bossType}\n" +
                $"Priority Target: {priorityTargetName}");
            #endif
        }
    }
    
    #endregion
    
    #region Cleanup
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        OnHealthChanged -= HandleHealthChanged;
        OnDeath -= HandleBossDeath;
    }
    
    private void OnDisable()
    {
        OnHealthChanged -= HandleHealthChanged;
        OnDeath -= HandleBossDeath;
    }
    
    #endregion
}
