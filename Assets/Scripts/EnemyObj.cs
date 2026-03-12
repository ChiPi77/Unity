using UnityEngine;

public class EnemyObj : MonoBehaviour
{
    // 倒された時の演出
    public void OnDefeated()
    {
        // 1. 赤く染める（ダメージ受けた感）
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null) renderer.color = Color.red;

        // 2. 少し遅らせて消す、または即座に消す
        Debug.Log("敵を倒した！");
        Destroy(gameObject, 0.5f); // 0.5秒後に消える
    }
}