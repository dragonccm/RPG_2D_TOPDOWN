using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Enhanced Boss Setup & Management Tool
/// Tích h?p t?t c? các ch?c n?ng setup, optimization và debugging cho Enhanced Boss System
/// </summary>
public class EnhancedBossManager : MonoBehaviour
{
    [Header("?? Setup Configuration")]
    [Tooltip("T? ??ng setup boss khi start")]
    public bool autoSetupOnStart = true;
    [Tooltip("T? ??ng t?i ?u performance")]
    public bool autoOptimize = true;
    [Tooltip("T? ??ng ki?m tra và s?a l?i")]
    public bool autoFixErrors = true;
    
    [Header("?? Performance Settings")]
    [Tooltip("Gi?i h?n skill range t?i ?a")]
    [Range(10f, 30f)]
    public float maxSkillRange = 20f;
    [Tooltip("Cooldown t?i thi?u gi?a skills")]
    [Range(0.5f, 5f)]
    public float minGlobalCooldown = 1f;
    [Tooltip("S? l??ng skill ??ng th?i t?i ?a")]
    [Range(1, 5)]
    public int maxConcurrentSkills = 3;
    
    [Header("?? Visual Settings")]
    [Tooltip("Màu s?c debug info")]
    public Color debugInfoColor = Color.yellow;
    [Tooltip("Hi?n th? thông tin debug")]
    public bool showDebugInfo = true;
    
    // Cache for performance
    private EnemyBoss[] cachedBosses;
    private float lastCacheTime;
    private const float CACHE_DURATION = 5f;
    
    #region Unity Lifecycle
    
    private void Start()
    {
        if (autoSetupOnStart)
        {
            SetupAllBosses();
        }
    }
    
    #endregion
    
    #region Boss Setup & Management
    
    /// <summary>
    /// Setup t?t c? boss trong scene v?i Enhanced system
    /// </summary>
    [ContextMenu("?? Setup All Enhanced Bosses")]
    public void SetupAllBosses()
    {
        var bosses = GetCachedBosses();
        int setupCount = 0;
        int errorCount = 0;
        
        // Thêm RuntimeErrorFixManager n?u ch?a có
        var errorFixManager = FindFirstObjectByType<RuntimeErrorFixManager>();
        if (errorFixManager == null)
        {
            var managerGO = new GameObject("Runtime Error Fix Manager");
            errorFixManager = managerGO.AddComponent<RuntimeErrorFixManager>();
            Debug.Log("? Added RuntimeErrorFixManager to scene");
        }
        
        foreach (var boss in bosses)
        {
            if (boss != null)
            {
                if (SetupEnhancedBoss(boss))
                    setupCount++;
                else
                    errorCount++;
            }
        }

        Debug.Log($"[Enhanced Boss Manager] Setup Complete: {setupCount} bosses setup, {errorCount} errors");
        
        if (autoOptimize)
            OptimizeAllBosses();
        
        if (autoFixErrors)
            FixAllBossErrors();
            
        // Force fix runtime errors
        if (errorFixManager != null)
        {
            errorFixManager.ForceFixAllErrors();
        }
    }
    
    /// <summary>
    /// Setup m?t boss c? th? v?i Enhanced system
    /// </summary>
    public bool SetupEnhancedBoss(EnemyBoss boss)
    {
        if (boss == null) return false;
        
        try
        {
            Debug.Log($"[Enhanced Boss Manager] Setting up {boss.bossName}...");
            
            // 1. Ensure required components
            EnsureRequiredComponents(boss);
            
            // 2. Setup skill system
            SetupSkillSystem(boss);
            
            // 3. Configure AI integration
            ConfigureAIIntegration(boss);
            
            // 4. Optimize components
            OptimizeBossComponents(boss);
            
            // 5. Validate setup
            ValidateBossSetup(boss);
            
            Debug.Log($"[Enhanced Boss Manager] ? {boss.bossName} setup complete");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Enhanced Boss Manager] ? Failed to setup {boss.name}: {e.Message}");
            return false;
        }
    }
    
    private void EnsureRequiredComponents(EnemyBoss boss)
    {
        // Ensure core components exist
        if (boss.GetComponent<Character>() == null)
        {
            var character = boss.gameObject.AddComponent<Character>();
            Debug.Log($"Added Character component to {boss.name}");
        }
        
        if (boss.GetComponent<EnemyAIController>() == null)
        {
            // Try to find appropriate AI controller based on boss type
            var aiController = AddAppropriateAIController(boss);
            Debug.Log($"Added {aiController.GetType().Name} to {boss.name}");
        }
        
        if (boss.GetComponent<EnemyMovementController>() == null)
        {
            boss.gameObject.AddComponent<EnemyMovementController>();
            Debug.Log($"Added EnemyMovementController to {boss.name}");
        }
        
        if (boss.GetComponent<EnemyAttackController>() == null)
        {
            boss.gameObject.AddComponent<EnemyAttackController>();
            Debug.Log($"Added EnemyAttackController to {boss.name}");
        }
        
        if (boss.GetComponent<UnityEngine.AI.NavMeshAgent>() == null)
        {
            boss.gameObject.AddComponent<UnityEngine.AI.NavMeshAgent>();
            Debug.Log($"Added NavMeshAgent to {boss.name}");
        }
    }
    
    private EnemyAIController AddAppropriateAIController(EnemyBoss boss)
    {
        // Add appropriate AI controller based on boss type
        return boss.GetBossType() switch
        {
            EnemyBoss.BossType.Aggressive => boss.gameObject.AddComponent<MeleeEnemyAI>(),
            EnemyBoss.BossType.Defensive => boss.gameObject.AddComponent<SupportEnemyAI>(),
            EnemyBoss.BossType.Tactical => boss.gameObject.AddComponent<RangedEnemyAI>(),
            _ => boss.gameObject.AddComponent<MeleeEnemyAI>()
        };
    }
    
    private void SetupSkillSystem(EnemyBoss boss)
    {
        if (!boss.useSkillSystem) return;
        
        var skillSystem = boss.GetComponent<BossSkillSystem>();
        if (skillSystem == null)
        {
            skillSystem = boss.gameObject.AddComponent<BossSkillSystem>();
        }
        
        // Configure skill system based on boss settings
        skillSystem.maxSkillRange = Mathf.Min(boss.maximumDistance, maxSkillRange);
        skillSystem.globalCooldown = Mathf.Max(minGlobalCooldown, skillSystem.globalCooldown);
        skillSystem.maxConcurrentSkills = maxConcurrentSkills;
        skillSystem.enhancedAIIntegration = true;
        skillSystem.adaptToBossType = true;
        skillSystem.intelligentTargeting = boss.aiIntelligenceLevel >= 1;
        
        // Set selection mode based on AI intelligence
        skillSystem.selectionMode = boss.aiIntelligenceLevel switch
        {
            0 => BossSkillSystem.SkillSelectionMode.Random,
            1 => BossSkillSystem.SkillSelectionMode.Intelligent,
            2 => BossSkillSystem.SkillSelectionMode.Reactive,
            _ => BossSkillSystem.SkillSelectionMode.Intelligent
        };
        
        Debug.Log($"Configured skill system for {boss.name} (Intelligence: {boss.aiIntelligenceLevel})");
    }
    
    private void ConfigureAIIntegration(EnemyBoss boss)
    {
        var aiController = boss.GetComponent<EnemyAIController>();
        if (aiController != null)
        {
            // Configure detection ranges
            boss.detectionRange = Mathf.Min(boss.detectionRange, 25f);
            boss.chaseRange = Mathf.Min(boss.chaseRange, 30f);
            
            // Set enemy type for AI controller
            aiController.enemyType = EnemyType.Boss;
        }
    }
    
    private void OptimizeBossComponents(EnemyBoss boss)
    {
        // Optimize NavMeshAgent
        var navAgent = boss.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navAgent != null)
        {
            navAgent.updateRotation = false;
            navAgent.updateUpAxis = false;
            navAgent.radius = 0.5f;
            navAgent.height = 1f;
            navAgent.speed = boss.baseMovementSpeed;
            navAgent.acceleration = 15f;
            navAgent.angularSpeed = boss.rotationSpeed;
            navAgent.stoppingDistance = 1f;
            navAgent.avoidancePriority = 30; // High priority for bosses
        }
        
        // Optimize colliders
        var colliders = boss.GetComponents<Collider2D>();
        foreach (var collider in colliders)
        {
            if (collider is CircleCollider2D)
                collider.isTrigger = true; // For detection
            else
                collider.isTrigger = false; // For physics
        }
        
        // Ensure boss is on NavMesh
        EnsureValidNavMeshPosition(boss);
    }
    
    private void ValidateBossSetup(EnemyBoss boss)
    {
        var issues = new List<string>();
        
        // Validate phase system
        if (boss.phaseHealthThresholds.Length != boss.totalPhases - 1)
        {
            issues.Add("Phase thresholds count mismatch");
        }
        
        // Validate ranges
        if (boss.minimumDistance >= boss.optimalCombatRange)
        {
            issues.Add("Minimum distance >= optimal combat range");
        }
        
        if (boss.optimalCombatRange >= boss.maximumDistance)
        {
            issues.Add("Optimal range >= maximum distance");
        }
        
        // Validate skill system
        if (boss.useSkillSystem)
        {
            var skillSystem = boss.GetComponent<BossSkillSystem>();
            if (skillSystem == null)
            {
                issues.Add("Missing BossSkillSystem component");
            }
        }
        
        if (issues.Count > 0)
        {
            Debug.LogWarning($"[Enhanced Boss Manager] Validation issues for {boss.name}:\n- " + 
                string.Join("\n- ", issues));
        }
    }
    
    #endregion
    
    #region Optimization
    
    /// <summary>
    /// T?i ?u t?t c? boss trong scene
    /// </summary>
    [ContextMenu("? Optimize All Bosses")]
    public void OptimizeAllBosses()
    {
        var bosses = GetCachedBosses();
        int optimizedCount = 0;
        
        foreach (var boss in bosses)
        {
            if (boss != null && OptimizeBoss(boss))
            {
                optimizedCount++;
            }
        }
        
        Debug.Log($"[Enhanced Boss Manager] Optimization Complete: {optimizedCount} bosses optimized");
    }
    
    private bool OptimizeBoss(EnemyBoss boss)
    {
        try
        {
            // Performance optimization
            ClampPerformanceValues(boss);
            
            // Memory optimization
            OptimizeSkillSystem(boss);
            
            // NavMesh optimization
            EnsureValidNavMeshPosition(boss);
            
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Enhanced Boss Manager] Failed to optimize {boss.name}: {e.Message}");
            return false;
        }
    }
    
    private void ClampPerformanceValues(EnemyBoss boss)
    {
        bool changed = false;
        
        if (boss.baseMovementSpeed > 8f)
        {
            boss.baseMovementSpeed = 8f;
            changed = true;
        }
        
        if (boss.optimalCombatRange > 20f)
        {
            boss.optimalCombatRange = 20f;
            changed = true;
        }
        
        if (boss.maximumDistance > 25f)
        {
            boss.maximumDistance = 25f;
            changed = true;
        }
        
        if (changed)
        {
            Debug.Log($"Clamped performance values for {boss.name}");
        }
    }
    
    private void OptimizeSkillSystem(EnemyBoss boss)
    {
        var skillSystem = boss.GetComponent<BossSkillSystem>();
        if (skillSystem == null) return;
        
        skillSystem.maxSkillRange = Mathf.Min(skillSystem.maxSkillRange, maxSkillRange);
        skillSystem.globalCooldown = Mathf.Max(skillSystem.globalCooldown, minGlobalCooldown);
        skillSystem.maxConcurrentSkills = Mathf.Min(skillSystem.maxConcurrentSkills, maxConcurrentSkills);
    }
    
    private void EnsureValidNavMeshPosition(EnemyBoss boss)
    {
        var navAgent = boss.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navAgent == null) return;
        
        UnityEngine.AI.NavMeshHit hit;
        if (!UnityEngine.AI.NavMesh.SamplePosition(boss.transform.position, out hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
        {
            if (UnityEngine.AI.NavMesh.SamplePosition(boss.transform.position, out hit, 20f, UnityEngine.AI.NavMesh.AllAreas))
            {
                boss.transform.position = hit.position;
                Debug.LogWarning($"Moved {boss.name} to valid NavMesh position");
            }
            else
            {
                Debug.LogError($"Cannot find valid NavMesh position for {boss.name}");
            }
        }
    }
    
    #endregion
    
    #region Error Checking & Fixing
    
    /// <summary>
    /// Ki?m tra và s?a l?i cho t?t c? boss
    /// </summary>
    [ContextMenu("?? Fix All Boss Errors")]
    public void FixAllBossErrors()
    {
        var bosses = GetCachedBosses();
        int totalErrors = 0;
        int fixedBosses = 0;
        
        foreach (var boss in bosses)
        {
            var errors = CheckBossErrors(boss);
            if (errors.Count > 0)
            {
                totalErrors += errors.Count;
                if (FixBossErrors(boss, errors))
                    fixedBosses++;
            }
        }
        
        Debug.Log($"[Enhanced Boss Manager] Error Fix Complete: {totalErrors} errors found, {fixedBosses} bosses fixed");
    }
    
    private List<string> CheckBossErrors(EnemyBoss boss)
    {
        var errors = new List<string>();
        
        if (boss == null)
        {
            errors.Add("Boss is null");
            return errors;
        }
        
        // Check required components
        CheckRequiredComponents(boss, errors);
        
        // Check configuration issues
        CheckConfigurationIssues(boss, errors);
        
        // Check performance issues
        CheckPerformanceIssues(boss, errors);
        
        // Check skill system issues
        CheckSkillSystemIssues(boss, errors);
        
        return errors;
    }
    
    private void CheckRequiredComponents(EnemyBoss boss, List<string> errors)
    {
        if (boss.GetComponent<Character>() == null)
            errors.Add("Missing Character component");
        
        if (boss.GetComponent<EnemyAIController>() == null)
            errors.Add("Missing EnemyAIController component");
        
        if (boss.GetComponent<EnemyMovementController>() == null)
            errors.Add("Missing EnemyMovementController component");
        
        if (boss.GetComponent<UnityEngine.AI.NavMeshAgent>() == null)
            errors.Add("Missing NavMeshAgent component");
    }
    
    private void CheckConfigurationIssues(EnemyBoss boss, List<string> errors)
    {
        if (boss.minimumDistance >= boss.optimalCombatRange)
            errors.Add("Minimum distance >= optimal combat range");
        
        if (boss.optimalCombatRange >= boss.maximumDistance)
            errors.Add("Optimal range >= maximum distance");
        
        if (boss.phaseHealthThresholds.Length != boss.totalPhases - 1)
            errors.Add("Phase thresholds count mismatch");
        
        if (boss.baseMovementSpeed <= 0f)
            errors.Add("Invalid movement speed");
    }
    
    private void CheckPerformanceIssues(EnemyBoss boss, List<string> errors)
    {
        if (boss.baseMovementSpeed > 10f)
            errors.Add("Movement speed too high");
        
        if (boss.maximumDistance > 30f)
            errors.Add("Maximum distance too large");
        
        if (boss.detectionRange > 30f)
            errors.Add("Detection range too large");
    }
    
    private void CheckSkillSystemIssues(EnemyBoss boss, List<string> errors)
    {
        if (!boss.useSkillSystem) return;
        
        var skillSystem = boss.GetComponent<BossSkillSystem>();
        if (skillSystem == null)
        {
            errors.Add("useSkillSystem=true but missing BossSkillSystem");
            return;
        }
        
        if (skillSystem.maxSkillRange > 30f)
            errors.Add("Skill range too large");
        
        if (skillSystem.globalCooldown < 0.5f)
            errors.Add("Global cooldown too low");
    }
    
    private bool FixBossErrors(EnemyBoss boss, List<string> errors)
    {
        bool hasFixed = false;
        
        foreach (var error in errors)
        {
            switch (error)
            {
                case "Missing Character component":
                    boss.gameObject.AddComponent<Character>();
                    hasFixed = true;
                    break;
                    
                case "Missing EnemyAIController component":
                    AddAppropriateAIController(boss);
                    hasFixed = true;
                    break;
                    
                case "Missing EnemyMovementController component":
                    boss.gameObject.AddComponent<EnemyMovementController>();
                    hasFixed = true;
                    break;
                    
                case "Missing NavMeshAgent component":
                    boss.gameObject.AddComponent<UnityEngine.AI.NavMeshAgent>();
                    hasFixed = true;
                    break;
                    
                case "Minimum distance >= optimal combat range":
                    boss.minimumDistance = boss.optimalCombatRange * 0.5f;
                    hasFixed = true;
                    break;
                    
                case "Optimal range >= maximum distance":
                    boss.maximumDistance = boss.optimalCombatRange * 1.5f;
                    hasFixed = true;
                    break;
                    
                case "Phase thresholds count mismatch":
                    GeneratePhaseThresholds(boss);
                    hasFixed = true;
                    break;
                    
                case "Movement speed too high":
                    boss.baseMovementSpeed = Mathf.Min(boss.baseMovementSpeed, 8f);
                    hasFixed = true;
                    break;
                    
                case "Maximum distance too large":
                    boss.maximumDistance = Mathf.Min(boss.maximumDistance, 25f);
                    hasFixed = true;
                    break;
                    
                case "useSkillSystem=true but missing BossSkillSystem":
                    boss.gameObject.AddComponent<BossSkillSystem>();
                    hasFixed = true;
                    break;
                    
                default:
                    // Try generic fixes
                    hasFixed |= TryGenericFix(boss, error);
                    break;
            }
        }
        
        return hasFixed;
    }
    
    private bool TryGenericFix(EnemyBoss boss, string error)
    {
        if (error.Contains("too large") || error.Contains("too high"))
        {
            // Generic clamping for "too large" errors
            ClampPerformanceValues(boss);
            return true;
        }
        
        return false;
    }
    
    private void GeneratePhaseThresholds(EnemyBoss boss)
    {
        boss.phaseHealthThresholds = new float[boss.totalPhases - 1];
        for (int i = 0; i < boss.phaseHealthThresholds.Length; i++)
        {
            boss.phaseHealthThresholds[i] = 1f - ((float)(i + 1) / boss.totalPhases);
        }
        Debug.Log($"Generated phase thresholds for {boss.name}");
    }
    
    #endregion
    
    #region Utility & Debug
    
    private EnemyBoss[] GetCachedBosses()
    {
        if (cachedBosses == null || Time.time - lastCacheTime > CACHE_DURATION)
        {
            cachedBosses = FindObjectsOfType<EnemyBoss>();
            lastCacheTime = Time.time;
        }
        return cachedBosses;
    }
    
    /// <summary>
    /// T?o report chi ti?t v? t?t c? boss
    /// </summary>
    [ContextMenu("?? Generate Boss Report")]
    public void GenerateBossReport()
    {
        var bosses = GetCachedBosses();
        var report = new System.Text.StringBuilder();
        
        report.AppendLine("=== ENHANCED BOSS SYSTEM REPORT ===");
        report.AppendLine($"Total Bosses: {bosses.Length}");
        report.AppendLine($"Scan Time: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine();
        
        foreach (var boss in bosses)
        {
            if (boss == null) continue;
            
            report.AppendLine($"?? BOSS: {boss.bossName} (Level {boss.bossLevel})");
            report.AppendLine($"   Type: {boss.GetBossType()}");
            report.AppendLine($"   AI Intelligence: {boss.aiIntelligenceLevel}/2");
            report.AppendLine($"   Current Phase: {boss.GetCurrentPhase() + 1}/{boss.GetTotalPhases()}");
            report.AppendLine($"   Health: {boss.GetHealthPercent():P0}");
            report.AppendLine($"   Combat Range: {boss.minimumDistance:F1} - {boss.optimalCombatRange:F1} - {boss.maximumDistance:F1}");
            report.AppendLine($"   Movement Speed: {boss.baseMovementSpeed:F1}");
            report.AppendLine($"   Aggressive Level: {boss.GetAggressiveLevel():F1}");
            
            // Skill system info
            var skillSystem = boss.GetComponent<BossSkillSystem>();
            if (skillSystem != null)
            {
                var currentSkills = skillSystem.GetCurrentSkills();
                var activeSkills = skillSystem.GetActiveSkills();
                report.AppendLine($"   Skills Available: {currentSkills.Count}");
                report.AppendLine($"   Skills Active: {activeSkills.Count}");
                report.AppendLine($"   Skill Range: {skillSystem.maxSkillRange:F1}");
                report.AppendLine($"   Selection Mode: {skillSystem.selectionMode}");
            }
            else
            {
                report.AppendLine($"   Skills: Not using skill system");
            }
            
            // Component check
            var components = new[]
            {
                boss.GetComponent<Character>() != null ? "?" : "?",
                boss.GetComponent<EnemyAIController>() != null ? "?" : "?",
                boss.GetComponent<EnemyMovementController>() != null ? "?" : "?",
                boss.GetComponent<UnityEngine.AI.NavMeshAgent>() != null ? "?" : "?"
            };
            report.AppendLine($"   Components: Char{components[0]} AI{components[1]} Move{components[2]} Nav{components[3]}");
            
            report.AppendLine();
        }
        
        report.AppendLine("=== END REPORT ===");
        Debug.Log(report.ToString());
    }
    
    /// <summary>
    /// Cleanup unused components t? t?t c? boss
    /// </summary>
    [ContextMenu("?? Cleanup Unused Components")]
    public void CleanupUnusedComponents()
    {
        var bosses = GetCachedBosses();
        int cleanupCount = 0;
        
        var unusedTypes = new System.Type[]
        {
            typeof(EnemySkillManager), // Replaced by BossSkillSystem
        };
        
        foreach (var boss in bosses)
        {
            if (boss == null) continue;
            
            foreach (var componentType in unusedTypes)
            {
                var component = boss.GetComponent(componentType);
                if (component != null)
                {
                    DestroyImmediate(component);
                    cleanupCount++;
                    Debug.Log($"Removed unused {componentType.Name} from {boss.name}");
                }
            }
        }
        
        if (cleanupCount > 0)
        {
            Debug.Log($"[Enhanced Boss Manager] Cleanup Complete: {cleanupCount} unused components removed");
        }
        else
        {
            Debug.Log("[Enhanced Boss Manager] No unused components found");
        }
    }
    
    #endregion
    
    #region Gizmos
    
    private void OnDrawGizmos()
    {
        if (!showDebugInfo) return;
        
        var bosses = FindObjectsOfType<EnemyBoss>();
        foreach (var boss in bosses)
        {
            if (boss == null) continue;
            
            // Draw boss info
            var position = boss.transform.position + Vector3.up * 5f;
            
            #if UNITY_EDITOR
            UnityEditor.Handles.color = debugInfoColor;
            UnityEditor.Handles.Label(position, 
                $"?? {boss.bossName}\n" +
                $"Type: {boss.GetBossType()}\n" +
                $"AI: {boss.aiIntelligenceLevel}/2\n" +
                $"Phase: {boss.GetCurrentPhase() + 1}/{boss.GetTotalPhases()}\n" +
                $"State: {boss.GetCurrentAIState()}");
            #endif
        }
    }
    
    #endregion
}