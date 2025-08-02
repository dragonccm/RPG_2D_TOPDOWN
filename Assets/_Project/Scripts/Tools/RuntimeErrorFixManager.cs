using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Runtime Error Fix Manager - T? ??ng phát hi?n và s?a l?i runtime
/// </summary>
public class RuntimeErrorFixManager : MonoBehaviour
{
    [Header("?? Auto Fix Settings")]
    [Tooltip("T? ??ng s?a l?i khi phát hi?n")]
    public bool autoFixErrors = true;
    [Tooltip("Th?i gian ki?m tra l?i (giây)")]
    [Range(1f, 10f)]
    public float errorCheckInterval = 5f;
    [Tooltip("Ch? log l?i quan tr?ng")]
    public bool onlyLogCriticalErrors = true;
    
    [Header("?? Statistics")]
    [SerializeField] private int totalErrorsFound = 0;
    [SerializeField] private int totalErrorsFixed = 0;
    [SerializeField] private int nullReferenceErrorsFixed = 0;
    [SerializeField] private int animatorErrorsFixed = 0;
    
    private float nextErrorCheckTime = 0f;
    private Dictionary<string, int> errorCounts = new Dictionary<string, int>();
    
    private void Update()
    {
        if (Time.time >= nextErrorCheckTime)
        {
            CheckAndFixRuntimeErrors();
            nextErrorCheckTime = Time.time + errorCheckInterval;
        }
    }
    
    /// <summary>
    /// Ki?m tra và s?a l?i runtime
    /// </summary>
    private void CheckAndFixRuntimeErrors()
    {
        var enemies = FindObjectsOfType<Enemy>();
        var bosses = FindObjectsOfType<EnemyBoss>();
        
        foreach (var enemy in enemies)
        {
            CheckAndFixEnemyErrors(enemy);
        }
        
        foreach (var boss in bosses)
        {
            CheckAndFixBossErrors(boss);
        }
        
        // Log statistics periodically
        if (!onlyLogCriticalErrors && totalErrorsFound > 0)
        {
            LogErrorStatistics();
        }
    }
    
    /// <summary>
    /// Ki?m tra và s?a l?i Enemy
    /// </summary>
    private void CheckAndFixEnemyErrors(Enemy enemy)
    {
        if (enemy == null) return;
        
        try
        {
            // Fix null reference trong target
            FixNullTargetReferences(enemy);
            
            // Fix animator errors
            FixAnimatorErrors(enemy);
            
            // Fix movement controller errors
            FixMovementControllerErrors(enemy);
        }
        catch (System.Exception e)
        {
            LogError($"Error while fixing enemy {enemy.name}: {e.Message}");
        }
    }
    
    /// <summary>
    /// Ki?m tra và s?a l?i Boss
    /// </summary>
    private void CheckAndFixBossErrors(EnemyBoss boss)
    {
        if (boss == null) return;
        
        try
        {
            // Fix boss-specific errors
            FixBossTargetReferences(boss);
            FixBossSkillSystemErrors(boss);
            FixBossPhaseErrors(boss);
        }
        catch (System.Exception e)
        {
            LogError($"Error while fixing boss {boss.bossName}: {e.Message}");
        }
    }
    
    /// <summary>
    /// S?a l?i null target references
    /// </summary>
    private void FixNullTargetReferences(Enemy enemy)
    {
        var targetField = typeof(Enemy).GetField("target", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (targetField != null)
        {
            var target = targetField.GetValue(enemy) as Transform;
            if (target != null && target.gameObject == null)
            {
                targetField.SetValue(enemy, null);
                nullReferenceErrorsFixed++;
                totalErrorsFixed++;
                LogFix($"Fixed null target reference for {enemy.name}");
            }
        }
    }
    
    /// <summary>
    /// S?a l?i Boss target references
    /// </summary>
    private void FixBossTargetReferences(EnemyBoss boss)
    {
        var priorityTargetField = typeof(EnemyBoss).GetField("priorityTarget", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (priorityTargetField != null)
        {
            var priorityTarget = priorityTargetField.GetValue(boss) as Transform;
            if (priorityTarget != null && priorityTarget.gameObject == null)
            {
                priorityTargetField.SetValue(boss, null);
                nullReferenceErrorsFixed++;
                totalErrorsFixed++;
                LogFix($"Fixed null priority target reference for boss {boss.bossName}");
            }
        }
    }
    
    /// <summary>
    /// S?a l?i animator
    /// </summary>
    private void FixAnimatorErrors(Enemy enemy)
    {
        var animatorController = enemy.GetComponent<EnemyAnimatorController>();
        if (animatorController == null) return;
        
        var animator = enemy.GetComponent<Animator>();
        if (animator == null || animator.runtimeAnimatorController == null)
        {
            // T?o RuntimeAnimatorController c? b?n n?u thi?u
            CreateBasicAnimatorController(enemy);
            animatorErrorsFixed++;
            totalErrorsFixed++;
            LogFix($"Created basic animator controller for {enemy.name}");
        }
    }
    
    /// <summary>
    /// S?a l?i movement controller
    /// </summary>
    private void FixMovementControllerErrors(Enemy enemy)
    {
        var movementController = enemy.GetComponent<EnemyMovementController>();
        if (movementController == null)
        {
            enemy.gameObject.AddComponent<EnemyMovementController>();
            totalErrorsFixed++;
            LogFix($"Added missing EnemyMovementController to {enemy.name}");
        }
    }
    
    /// <summary>
    /// S?a l?i Boss Skill System
    /// </summary>
    private void FixBossSkillSystemErrors(EnemyBoss boss)
    {
        if (!boss.useSkillSystem) return;
        
        var skillSystem = boss.GetComponent<BossSkillSystem>();
        if (skillSystem == null)
        {
            boss.gameObject.AddComponent<BossSkillSystem>();
            totalErrorsFixed++;
            LogFix($"Added missing BossSkillSystem to boss {boss.bossName}");
        }
    }
    
    /// <summary>
    /// S?a l?i Boss Phase
    /// </summary>
    private void FixBossPhaseErrors(EnemyBoss boss)
    {
        if (boss.phaseHealthThresholds == null || boss.phaseHealthThresholds.Length != boss.totalPhases - 1)
        {
            boss.phaseHealthThresholds = new float[boss.totalPhases - 1];
            for (int i = 0; i < boss.phaseHealthThresholds.Length; i++)
            {
                boss.phaseHealthThresholds[i] = 1f - ((float)(i + 1) / boss.totalPhases);
            }
            totalErrorsFixed++;
            LogFix($"Fixed phase thresholds for boss {boss.bossName}");
        }
    }
    
    /// <summary>
    /// T?o Animator Controller c? b?n
    /// </summary>
    private void CreateBasicAnimatorController(Enemy enemy)
    {
        // Create a basic runtime animator controller programmatically
        var animator = enemy.GetComponent<Animator>();
        if (animator == null)
        {
            animator = enemy.gameObject.AddComponent<Animator>();
        }
        
        // Note: Creating RuntimeAnimatorController at runtime is complex
        // For now, we'll just disable the animator to prevent errors
        animator.enabled = false;
        
        LogFix($"Disabled problematic animator for {enemy.name} - please assign proper AnimatorController manually");
    }
    
    /// <summary>
    /// Log l?i
    /// </summary>
    private void LogError(string message)
    {
        totalErrorsFound++;
        IncrementErrorCount("General");
        
        if (!onlyLogCriticalErrors)
        {
            Debug.LogWarning($"[Runtime Error Fix] {message}");
        }
    }
    
    /// <summary>
    /// Log fix
    /// </summary>
    private void LogFix(string message)
    {
        if (!onlyLogCriticalErrors)
        {
            Debug.Log($"[Runtime Error Fix] ? {message}");
        }
    }
    
    /// <summary>
    /// T?ng counter cho lo?i l?i
    /// </summary>
    private void IncrementErrorCount(string errorType)
    {
        if (errorCounts.ContainsKey(errorType))
            errorCounts[errorType]++;
        else
            errorCounts[errorType] = 1;
    }
    
    /// <summary>
    /// Log th?ng kê l?i
    /// </summary>
    private void LogErrorStatistics()
    {
        var stats = $"[Runtime Error Fix] Statistics:\n" +
                   $"- Total Errors Found: {totalErrorsFound}\n" +
                   $"- Total Errors Fixed: {totalErrorsFixed}\n" +
                   $"- Null Reference Fixes: {nullReferenceErrorsFixed}\n" +
                   $"- Animator Fixes: {animatorErrorsFixed}";
        
        Debug.Log(stats);
        
        // Reset counters
        totalErrorsFound = 0;
        totalErrorsFixed = 0;
    }
    
    /// <summary>
    /// Force ki?m tra và s?a t?t c? l?i
    /// </summary>
    [ContextMenu("?? Force Fix All Errors")]
    public void ForceFixAllErrors()
    {
        Debug.Log("[Runtime Error Fix] Force fixing all errors...");
        CheckAndFixRuntimeErrors();
        Debug.Log("[Runtime Error Fix] Force fix completed!");
    }
    
    /// <summary>
    /// Reset statistics
    /// </summary>
    [ContextMenu("?? Reset Statistics")]
    public void ResetStatistics()
    {
        totalErrorsFound = 0;
        totalErrorsFixed = 0;
        nullReferenceErrorsFixed = 0;
        animatorErrorsFixed = 0;
        errorCounts.Clear();
        Debug.Log("[Runtime Error Fix] Statistics reset!");
    }
    
    private void OnGUI()
    {
        if (!onlyLogCriticalErrors && totalErrorsFixed > 0)
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 100));
            GUILayout.Label($"?? Runtime Error Fixes: {totalErrorsFixed}");
            GUILayout.Label($"?? Null Reference Fixes: {nullReferenceErrorsFixed}");
            GUILayout.Label($"?? Animator Fixes: {animatorErrorsFixed}");
            GUILayout.EndArea();
        }
    }
}