using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Audio;

public class TouchPlayer : MonoBehaviour
{
    private RescueTarget RT; // 救出対象のコントローラーを取得
    
    private void Awake()
    {
        RT = GetComponentInParent<RescueTarget>(); // コンポーネントを代入
    }

    private void OnTriggerEnter(Collider other)
    {
        // プレイヤーに触れたらついていく
        if (!RT.followPlayer && other.CompareTag("Player"))
        {
            RT.TouchedPlayer();
        }

        // 敵に触れたら初期位置に戻る
        if (RT.followPlayer && other.CompareTag("HitDetection"))
        {
            RT.TouchedEnemy();
        }

        // クリアエリアに到達したら、以降は追跡しない
        if (other.CompareTag("ClearFloor"))
        {
            RT.TouchedGoal();
        }
    }
}
