using UnityEngine;

/// <summary>
/// Enhanced Boss Setup Guide - H??ng d?n setup và s? d?ng Enhanced Boss System
/// ??t script này vào scene ?? có h??ng d?n nhanh
/// </summary>
public class EnhancedBossSetupGuide : MonoBehaviour
{
    [Header("?? Enhanced Boss Setup Guide")]
    [TextArea(20, 30)]
    public string setupInstructions = @"
?? ENHANCED BOSS SYSTEM - SETUP GUIDE
=====================================

? B??C 1: SETUP C? B?N
------------------------
1. T?o GameObject cho Boss
2. Add component 'EnemyBoss' (Enhanced version)
3. G?n Sprite, Collider2D, Rigidbody2D
4. ??t Boss trên NavMesh

? B??C 2: CONFIGURATION
------------------------
Boss Core Settings:
• bossName: Tên hi?n th?
• bossLevel: Level c?a boss
• bossType: Lo?i boss (Aggressive, Defensive, Balanced, Tactical, Berserker)

Phase System:
• totalPhases: S? phase (1-5)
• phaseHealthThresholds: M?ng % máu chuy?n phase
• autoPhaseTransition: T? ??ng chuy?n phase

Combat Ranges:
• optimalCombatRange: Kho?ng cách lý t??ng
• minimumDistance: Kho?ng cách t?i thi?u
• maximumDistance: Kho?ng cách t?i ?a

Movement & Speed:
• baseMovementSpeed: T?c ?? c? b?n
• rotationSpeed: T?c ?? xoay
• speedIncreasePerPhase: T?ng t?c theo phase

? B??C 3: SKILL SYSTEM
-----------------------
• useSkillSystem = true ?? b?t
• aggressiveLevel: M?c ?? hung h?ng (0-2)
• skillOnPhaseChange: Skill khi chuy?n phase
• skillOnLowHealth: Skill khi máu th?p

AI Behavior:
• aiIntelligenceLevel: 0=Basic, 1=Intermediate, 2=Advanced
• canTeleportWhenStuck: T? teleport khi k?t
• canSummonMinions, canSelfHeal, canCreateClones

? B??C 4: AUTO SETUP
---------------------
S? d?ng EnhancedBossManager:
1. Add EnhancedBossManager vào scene
2. Click 'Setup All Enhanced Bosses'
3. H? th?ng s? t? ??ng:
   - Thêm components c?n thi?t
   - T?i ?u performance
   - S?a l?i c?u hình
   - Ki?m tra validation

? B??C 5: SKILL CONFIGURATION
------------------------------
BossSkillSystem s? t? ??ng ???c thêm.
C?u hình skills trong các phase:
• phase0Skills: Skills phase ??u
• phase1Skills: Skills phase gi?a
• phase2Skills, phase3Skills, phase4Skills

M?i skill có:
• skillName: Tên skill
• skillPrefab: Prefab skill
• category: Lo?i skill (Offensive, Defensive, etc.)
• cooldown: Th?i gian h?i
• activationChance: Xác su?t kích ho?t
• priority: ?? ?u tiên

? BOSS TYPES EXPLAINED
-----------------------
?? Aggressive: T?n công liên t?c, skill nhanh, ít phòng th?
??? Defensive: Thích gi? kho?ng cách, dùng shield, phòng th?
?? Balanced: Cân b?ng gi?a t?n công và phòng th?
?? Tactical: Thông minh, unpredictable, combo skills
?? Berserker: Càng ít máu càng m?nh và nhanh

? AI INTELLIGENCE LEVELS
-------------------------
0 - Basic: AI c? b?n, predictable
1 - Intermediate: AI thông minh v?a ph?i
2 - Advanced: AI r?t thông minh, reactive

? QUICK ACTIONS
----------------
Runtime Commands (qua code):
• boss.ForceBossAction('skill') - Force dùng skill
• boss.ForceBossAction('phase') - Force chuy?n phase
• boss.ForceBossAction('teleport') - Force teleport

Debug Info:
• boss.GetCurrentPhase() - Phase hi?n t?i
• boss.GetCurrentAIState() - Tr?ng thái AI
• boss.GetBossType() - Lo?i boss

? TROUBLESHOOTING
------------------
? Boss không di chuy?n:
   ? Ki?m tra NavMesh
   ? Ensure có NavMeshAgent
   ? Check boss ranges

? Skills không ho?t ??ng:
   ? useSkillSystem = true
   ? Ki?m tra skillPrefab != null
   ? Check cooldown và conditions

? AI không thông minh:
   ? T?ng aiIntelligenceLevel
   ? Check bossType phù h?p
   ? Ensure có EnemyAIController

?? Auto-Fix: Dùng EnhancedBossManager ? 'Fix All Boss Errors'

? PERFORMANCE TIPS
-------------------
• Gi?i h?n maxSkillRange ? 20
• globalCooldown ? 1.0
• maxConcurrentSkills ? 3
• Detection range ? 25
• Movement speed ? 8

?? ENJOY YOUR ENHANCED BOSS!
============================";

    [Header("?? Quick Actions")]
    [Space(10)]
    public bool showQuickActions = true;
    
    [ContextMenu("?? Copy Setup Checklist")]
    public void CopySetupChecklist()
    {
        string checklist = @"
ENHANCED BOSS SETUP CHECKLIST:
? Created Boss GameObject
? Added EnemyBoss component
? Configured bossName and bossType
? Set totalPhases and phaseHealthThresholds
? Configured combat ranges (min < optimal < max)
? Set baseMovementSpeed and rotationSpeed
? Enabled useSkillSystem if needed
? Set aiIntelligenceLevel (0-2)
? Added EnhancedBossManager to scene
? Ran 'Setup All Enhanced Bosses'
? Tested boss behavior in play mode
";
        GUIUtility.systemCopyBuffer = checklist;
        Debug.Log("? Setup checklist copied to clipboard!");
    }
    
    [ContextMenu("?? Auto-Setup Scene")]
    public void AutoSetupScene()
    {
        var manager = FindFirstObjectByType<EnhancedBossManager>();
        if (manager == null)
        {
            var managerGO = new GameObject("Enhanced Boss Manager");
            manager = managerGO.AddComponent<EnhancedBossManager>();
            Debug.Log("? Added EnhancedBossManager to scene");
        }
        
        manager.SetupAllBosses();
        Debug.Log("? Auto-setup complete!");
    }
    
    [ContextMenu("?? Generate Boss Report")]
    public void GenerateBossReport()
    {
        var manager = FindFirstObjectByType<EnhancedBossManager>();
        if (manager != null)
        {
            manager.GenerateBossReport();
        }
        else
        {
            Debug.LogWarning("EnhancedBossManager not found! Add it to scene first.");
        }
    }
    
    [ContextMenu("?? Cleanup Scene")]
    public void CleanupScene()
    {
        var manager = FindFirstObjectByType<EnhancedBossManager>();
        if (manager != null)
        {
            manager.CleanupUnusedComponents();
        }
        
        // Remove this guide if not needed
        if (!Application.isPlaying)
        {
            var response = UnityEditor.EditorUtility.DisplayDialog(
                "Remove Setup Guide?",
                "Do you want to remove this Setup Guide from the scene?\n(You've probably finished setup)",
                "Yes, Remove",
                "No, Keep");
                
            if (response)
            {
                DestroyImmediate(gameObject);
                Debug.Log("? Setup Guide removed from scene");
            }
        }
    }
    
    private void OnValidate()
    {
        // Update instructions when values change
        if (Application.isPlaying) return;
        
        // Force refresh inspector
        #if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }
}