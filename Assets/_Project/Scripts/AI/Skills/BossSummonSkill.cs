using UnityEngine;

/// <summary>
/// Skill triệu hồi minion cho boss
/// </summary>
public partial class BossSummonSkill : BossSkill
{
    [Header("Summon Settings")]
    [Tooltip("Số lượng minion triệu hồi")]
    public int summonCount = 3;
    [Tooltip("Bán kính triệu hồi")]
    public float summonRadius = 5f;
    [Tooltip("Thời gian tồn tại của minion")]
    public float summonLifetime = 30f;
    [Tooltip("Prefab của minion")]
    public GameObject minionPrefab;
    
    protected override void Start()
    {
        base.Start();
        SpawnMinions();
    }
    
    /// <summary>
    /// Triệu hồi minion
    /// </summary>
    private void SpawnMinions()
    {
        for (int i = 0; i < summonCount; i++)
        {
            // Tính toán vị trí ngẫu nhiên trong bán kính
            float angle = Random.Range(0f, 360f);
            float distance = Random.Range(0f, summonRadius);
            Vector3 spawnPosition = transform.position + Quaternion.Euler(0, 0, angle) * Vector3.right * distance;
            
            // Tạo minion
            if (minionPrefab != null)
            {
                var minion = Instantiate(minionPrefab, spawnPosition, Quaternion.identity);
                if (summonLifetime > 0)
                {
                    Destroy(minion, summonLifetime);
                }
            }
        }
        
        OnSkillActivated();
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Summon Skill {skillName} triệu hồi {summonCount} minion");
    }
}