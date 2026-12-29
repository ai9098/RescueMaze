using System.Collections;
using TMPro;
using UnityEngine;

// 救出対象の処理
public class RescueTarget : MonoBehaviour
{
    [SerializeField] float MoveSpeed = 3.0f;
    [SerializeField] Vector3 offset;

    private Vector3 worldPos; // ゲーム開始時の座標を格納する

    [Header("参照オブジェクト")] 
    [SerializeField] GameObject ResetLight;
    [SerializeField] GameObject CheckMark;
    private Transform player; // プレイヤーの位置を格納する変数
    private Transform playerCamera; // プレイヤーの一人称カメラ
    private Rigidbody rb; // Rigidbodyを格納する
    private TextMeshProUGUI targetLostUI;  // はぐれたときに表示するUI
    private Canvas canvas; // シーン内のCanvasを格納

    [Header("サウンド設定")]
    private AudioSource audioSource;
    [SerializeField] private AudioClip RescueSE;
    [SerializeField] private AudioClip EnemyAtackSE;

    [Header("アニメーション設定")]
    private Animator animator;

    public bool followPlayer = false;  // Playerについていく状態かどうか
    private bool clear = false;  // 救出済みかどうか

    void Start()
    {
        // プレイヤーの位置を取得
        player = GameObject.FindWithTag("Player").transform;
        // プレイヤーカメラの位置を取得
        playerCamera = GameObject.FindWithTag("MainCamera").transform;

        // Rigidbodyを取得する
        rb = GetComponent<Rigidbody>();

        // シーン内のCanvasを検索
        canvas = FindFirstObjectByType<Canvas>();

        // シーン内のTargetLostを探す
        if (canvas != null) {     
            targetLostUI = canvas.transform.Find("TargetLost").GetComponent<TextMeshProUGUI>();
        }

        // ゲーム開始したタイミングで、自身の座標を取得する
        worldPos = transform.position;

        audioSource = GetComponent<AudioSource>(); // AudioSourceコンポーネントを取得
        animator = GetComponentInChildren<Animator>(); // Animatorコンポーネントを取得
    }

    // 一定間隔で呼ばれる更新関数（Rigidbodyを正常に処理）
    void FixedUpdate()
    {
        // Playerについていく状態でなければreturn
        if (!followPlayer || rb == null) return;

        // プレイヤーの1.5m後ろをついていく(向きはカメラの正面の逆側に)
        Vector3 targetPos = player.position - playerCamera.forward * 1.5f; // カメラの向きとオフセットを考慮した、目標位置を計算
        transform.rotation = Quaternion.LookRotation(player.position - transform.position); // プレイヤーの方を向く（自身の位置から計算）

        // 自身から目標への距離を計算
        Vector3 toTarget = targetPos - rb.position;
        toTarget.y = 0f; // y座標は無視

        // 現在地と目標位置（プレイヤー）の距離を計算
        float distance = toTarget.magnitude; // toTargetの長さを格納
        float stopThreshold = 0.5f; // がたつき防止

        // ログ用
        //Debug.Log($"dist:{distance:F2} / speed:{MoveSpeed} / rbNull:{rb == null} / run:{animator.GetBool("Run")}");
        
        // 一定距離 離れていたら
        if (distance > stopThreshold)
        {
            Vector3 moveVel = toTarget.normalized * MoveSpeed; // 正規化したベクトルにスピードを掛ける
            rb.linearVelocity = new Vector3(moveVel.x, rb.linearVelocity.y, moveVel.z); // 各軸の直線速度

            // 追跡アニメーション開始
            animator.SetBool("Run", true);
        }
        else
        {
            // 水平速度を0にする
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

            // 追跡アニメーション終了
            animator.SetBool("Run", false);
        }  
    }

    // プレイヤーに触れられたら呼び出される関数
    public void TouchedPlayer()
    {
        // 救出前であれば追跡開始
        if (!clear)
        {
            // 仲間になった時のみ
            if (!followPlayer)
            {
                // ESを鳴らす
                audioSource.PlayOneShot(RescueSE);
            }

            followPlayer = true;
        }
    }

    // 敵に触れられたら呼び出される関数
    public void TouchedEnemy()
    {
        // プレイヤー追跡中に敵に触れられたら、初期位置に戻る
        Debug.Log("敵に触れられました");
        transform.position = worldPos;
        rb.linearVelocity = Vector3.zero; // 水平速度を0にする

        // ESを鳴らす
        audioSource.PlayOneShot(EnemyAtackSE);
        // 追跡アニメーション終了
        animator.SetBool("Run", false);

        // 初期位置に戻ったことを知らせるコルーチン開始
        StartCoroutine(LostUI());

        // 追跡中止
        followPlayer = false;
    }

    // ゴールに触れたら関数
    public void TouchedGoal()
    {
        // クリアエリアに到達したらLogを出力
        // Debug.Log("救出成功");

        // 追跡中止
        followPlayer = false;
        rb.linearVelocity = Vector3.zero; // 水平速度を0にする

        // 救出成功後は追跡しない
        clear = true;

        // 救出完了のチェックマークを表示
        CheckMark.SetActive(true);

        // ESを鳴らす
        audioSource.PlayOneShot(RescueSE);

        // 追跡アニメーション終了
        animator.SetBool("Run", false);
        // 勝利アニメーション開始
        animator.SetBool("Win", true);

        // 助けた人数のカウントを増やす
        GameManager.Instance.RescueOne();
    }

    IEnumerator LostUI()
    {
        // UIを表示する
        targetLostUI.gameObject.SetActive(true);
        // 初期位置を光らせる
        ResetLight.SetActive(true);

        yield return new WaitForSeconds(3f);  // 3間秒表示

        // UIを非表示にする
        targetLostUI.gameObject.SetActive(false);
        // 初期位置を光らせるのをやめる
        ResetLight.SetActive(false);

        yield break;
    }
}