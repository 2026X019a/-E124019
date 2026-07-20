using UnityEngine;

public class RedShell : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 8f;
    private int moveDirection = 1; // 1: 右, -1: 左

    [Header("地面・壁の検出")]
    public Transform wallCheck;
    public Transform cliffCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.1f;

    [Header("追跡設定")]
    public string targetTag = "Player";
    public float detectionRange = 10f;
    private Transform targetPlayer;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        FindTarget();
    }

    void Update()
    {
        HandleTargeting();
        CheckObstacles();
    }

    void FixedUpdate()
    {
        // 物理移動の適用
        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    // 1. ターゲット（プレイヤー）の方向を向く（索敵と追尾）
    void HandleTargeting()
    {
        if (targetPlayer == null)
        {
            FindTarget();
            return;
        }

        // ターゲットとの水平距離を計算
        float directionToTarget = targetPlayer.position.x - transform.position.x;

        // 一定の視界（範囲内）にターゲットがいる場合、その方向へ進む
        if (Mathf.Abs(directionToTarget) <= detectionRange)
        {
            if (directionToTarget > 0.1f) moveDirection = 1;
            else if (directionToTarget < -0.1f) moveDirection = -1;
        }
    }

    // 最も近いプレイヤーを探す
    void FindTarget()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag(targetTag);
        float shortestDistance = Mathf.Infinity;
        GameObject nearestPlayer = null;

        foreach (GameObject player in players)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            if (distanceToPlayer < shortestDistance)
            {
                shortestDistance = distanceToPlayer;
                nearestPlayer = player;
            }
        }

        if (nearestPlayer != null)
        {
            targetPlayer = nearestPlayer.transform;
        }
    }

    // 2. 壁への衝突と「崖っぷち」の検出
    void CheckObstacles()
    {
        // 壁の検出（前方に壁があるか）
        bool isHittingWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);
        
        // 崖の検出（前方の足元に地面があるか）
        bool isAtCliff = !Physics2D.OverlapCircle(cliffCheck.position, checkRadius, groundLayer);

        // 壁にぶつかる、または崖に到達したら反転する
        if (isHittingWall || isAtCliff)
        {
            FlipDirection();
        }
    }

    void FlipDirection()
    {
        moveDirection *= -1;
        
        // ローカルスケールを反転させて、センサー（wallCheck/cliffCheck）の位置も反転させる
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    // センサー範囲の可視化（Unityエディタ上用）
    private void OnDrawGizmosSelected()
    {
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }
        if (cliffCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(cliffCheck.position, checkRadius);
        }
    }
}