using UnityEngine;
using System.Collections.Generic;

public class RandomDisplay : MonoBehaviour
{
    // インスペクターから表示させたいオブジェクトを全部入れるリスト
    public List<GameObject> targets;

    public void ShowRandomObject()
    {
        // 1. まず全部非表示にする（リセット）
        foreach (var obj in targets)
        {
            if (obj != null) obj.SetActive(false);
        }

        // 2. リストが空でなければ、ランダムに1つ選んで表示する
        if (targets.Count > 0)
        {
            int index = Random.Range(0, targets.Count);
            targets[index].SetActive(true);
        }
    }
}
