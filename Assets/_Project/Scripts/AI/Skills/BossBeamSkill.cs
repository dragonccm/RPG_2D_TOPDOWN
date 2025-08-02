using UnityEngine;

/// <summary>
/// Skill tia laser cho boss
/// </summary>
public partial class BossBeamSkill : BossSkill
{
    [Header("Beam Settings")]
    [Tooltip("Độ dài tia")]
    public float range = 10f;
    [Tooltip("Độ rộng tia")]
    public float width = 0.5f;
    [Tooltip("Tốc độ quét")]
    public float sweepSpeed = 30f;
    [Tooltip("Có quét không")]
    public bool sweeping = false;
    [Tooltip("Góc quét")]
    public float sweepAngle = 90f;
    
    private LineRenderer lineRenderer;
    private Vector3 beamDirection;
    private float currentSweepAngle;
    private float initialSweepAngle;
    
    protected override void Start()
    {
        base.Start();
        SetupBeam();
    }
    
    protected override void Update()
    {
        base.Update();
        
        if (sweeping)
        {
            UpdateBeamSweep();
        }
        
        UpdateBeamDamage();
    }
    
    /// <summary>
    /// Setup beam
    /// </summary>
    private void SetupBeam()
    {
        // Tạo LineRenderer
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }
        
        // Setup LineRenderer
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.material.color = skillColor;
        lineRenderer.sortingOrder = 10;
        
        // Tìm hướng beam
        if (targetPlayer)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                beamDirection = (player.transform.position - transform.position).normalized;
            }
            else
            {
                beamDirection = transform.right;
            }
        }
        else
        {
            beamDirection = transform.right;
        }
        
        initialSweepAngle = Mathf.Atan2(beamDirection.y, beamDirection.x) * Mathf.Rad2Deg;
        currentSweepAngle = initialSweepAngle;
        
        UpdateBeamVisual();
    }
    
    /// <summary>
    /// Cập nhật beam quét
    /// </summary>
    private void UpdateBeamSweep()
    {
        currentSweepAngle += sweepSpeed * Time.deltaTime;
        
        // Giới hạn góc quét
        float halfSweep = sweepAngle * 0.5f;
        if (currentSweepAngle > initialSweepAngle + halfSweep)
        {
            currentSweepAngle = initialSweepAngle - halfSweep;
        }
        
        beamDirection = new Vector3(
            Mathf.Cos(currentSweepAngle * Mathf.Deg2Rad),
            Mathf.Sin(currentSweepAngle * Mathf.Deg2Rad),
            0
        ).normalized;
        
        UpdateBeamVisual();
    }
    
    /// <summary>
    /// Cập nhật visual của beam
    /// </summary>
    private void UpdateBeamVisual()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + beamDirection * range;
        
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
    }
    
    /// <summary>
    /// Cập nhật damage của beam
    /// </summary>
    private void UpdateBeamDamage()
    {
        if (targetPlayer)
        {
            var hit = Physics2D.Raycast(transform.position, beamDirection, range, LayerMask.GetMask("Player"));
            if (hit.collider != null)
            {
                DealDamage(hit.collider.gameObject);
            }
        }
    }
    
    protected override void OnSkillActivated()
    {
        base.OnSkillActivated();
        Debug.Log($"Beam Skill {skillName} kích hoạt với range {range}");
    }
    
    protected override void OnSkillExpired()
    {
        base.OnSkillExpired();
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        // Vẽ gizmo cho beam
        Gizmos.color = skillColor;
        Gizmos.DrawRay(transform.position, beamDirection * range);
        
        if (sweeping)
        {
            // Vẽ góc quét
            float halfSweep = sweepAngle * 0.5f;
            Vector3 leftDir = Quaternion.Euler(0, 0, -halfSweep) * beamDirection;
            Vector3 rightDir = Quaternion.Euler(0, 0, halfSweep) * beamDirection;
            
            Gizmos.color = new Color(skillColor.r, skillColor.g, skillColor.b, 0.3f);
            Gizmos.DrawRay(transform.position, leftDir * range);
            Gizmos.DrawRay(transform.position, rightDir * range);
        }
    }
}