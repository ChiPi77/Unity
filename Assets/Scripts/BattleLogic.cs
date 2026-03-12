using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class BattleLogic : MonoBehaviour
{
    public InputField inputField;
    public Text resultText;
    public GameObject turnEndButton;
    public GameObject returnTitleButton;
    public GameObject quizUI;
    public InputField answerInput;     // ★追加：消したい入力欄

    public Text timerText; // 画面に「10」とか出す用のテキスト
    private float remainingTime; // 残り時間
    private bool isTimerRunning; // タイマーが動いているかどうか

    // --- 追加：ダメージ関連の変数 ---
    [Header("Battle Settings")]
    public HealthBar enemyHealthBar; // 敵のHPバー（アタッチしてね！）
    public HealthBar playerHealthBar;
    public WeaponData currentWeapon; // 今使っている武器データ
    // ----------------------------

    [System.Serializable]
    public class QuizObject
    {
        public GameObject questionObject;
        public string answer;
        public WeaponData rewardWeapon;
    }

    public List<QuizObject> quizList;
    private int currentIndex = -1;

    void Start()
    {
        if (turnEndButton != null) turnEndButton.SetActive(false);
        enemyHealthBar.SetMaxHealth(100);
        playerHealthBar.SetMaxHealth(100);
    }

    

    public void GameStart()
    {
        foreach (var q in quizList)
        {
            if (q.questionObject != null) q.questionObject.SetActive(false);
        }

        if (quizList.Count > 0)
        {
            currentIndex = Random.Range(0, quizList.Count);
            quizList[currentIndex].questionObject.SetActive(true);

            inputField.gameObject.SetActive(true);
            inputField.text = "";

            if (turnEndButton != null) turnEndButton.SetActive(false);

            resultText.text = "答えを入力してね！";
            resultText.color = Color.white;
        }

        remainingTime = 10f;    // 10秒セット
        isTimerRunning = true;
    }

    public void Decision()
    {
        if (currentIndex == -1) return;

        // 正解した時の処理
        if (inputField.text == quizList[currentIndex].answer)
        {
            resultText.text = "正解！ダメージを与えた！";
            resultText.color = Color.yellow;

            // 1. 即座に攻撃を実行！
            ExecuteAttack();

            // 2. 問題と入力欄を消す
            quizList[currentIndex].questionObject.SetActive(false);
            inputField.gameObject.SetActive(false);

            // 3. ここで「ターン終了ボタン」を出して、プレイヤーに次へ進む操作をさせる
            if (turnEndButton != null) turnEndButton.SetActive(true);
        }
        else
        {
            resultText.text = "ハズレ！もう一度！";
            resultText.color = Color.red;
        }
    }

    private void ExecuteAttack()
    {
        // ★まず最初にタイマーを止める！
        isTimerRunning = false;

        // （ここから下の処理は今のままでOK）
        WeaponData selectedWeapon = quizList[currentIndex].rewardWeapon;
        int damage = selectedWeapon.attackPower;

        enemyHealthBar.TakeDamage(damage);

        // 攻撃メッセージを出す
        resultText.text = $"プレイヤーの攻撃！ 敵に {damage} のダメージ！";
        resultText.color = Color.white;

        // 1.5秒後に敵が反撃（この間はタイマーは止まったまま）
        if (enemyHealthBar.GetValue() > 0)
        {
            Invoke("EnemyRevenge", 1.5f);
        }
        else
        {
            FinishBattle();
        }
    }

    void EnemyRevenge()
    {
        int enemyDamage = Random.Range(10, 41);
        playerHealthBar.TakeDamage(enemyDamage);

        // ★メッセージを「追記」するか「上書き」するか
        // 上書き（現在のメッセージを消して敵のダメージを出す）の場合：
        resultText.text = $"敵の反撃！ プレイヤーは {enemyDamage} のダメージを受けた！";
        resultText.color = Color.red; // ダメージは赤が見やすい
    }

    void GameOver()
    {
        resultText.text = "敗北してしまった…";
        resultText.color = Color.gray;
        // ここでタイトルに戻るボタンを出すなどの処理
        returnTitleButton.SetActive(true);
    }

    void FinishBattle()
    {
        resultText.text = "敵を撃破した！";
        resultText.color = Color.cyan;

        // 敵を消す
        GameObject enemy = GameObject.Find("Enemy");
        if (enemy != null) Destroy(enemy);

        // ★ここで「戻るボタン」を出現させる！
        if (returnTitleButton != null)
        {
            returnTitleButton.SetActive(true);
        }


    }

    public void OnReturnTitle()
    {
        // 好きなシーンに戻る（シーン名を正しく入れてね）
        SceneManager.LoadScene("TitleScene");
    }

    // ★ターン終了ボタン（＝攻撃実行）が押された時の処理
    public void OnTurnEnd()
    {
        // ダメージ処理はすでに Decision で終わっているので、ここでは「戻る」処理だけ書く

        // 1. ターン終了ボタン自体を隠す
        if (turnEndButton != null) turnEndButton.SetActive(false);

        // 2. 結果テキストなどをリセット（任意）
        resultText.text = "選択画面へ戻ります...";
        resultText.color = Color.white;

        // 3. 【重要】ここで選択画面のオブジェクトを表示させたり、シーンをロードしたりする
        // 例：SceneManager.LoadScene("SelectScene"); 
        // または特定のキャンバスを表示：selectCanvas.SetActive(true);

        Debug.Log("ターンを終了して選択画面へ戻る準備をします");
    }

    void Update()
    {
        if (isTimerRunning)
        {
            // 1. 時間を減らす
            remainingTime -= Time.deltaTime;

            // 2. テキストに表示（整数に切り上げ）
            if (timerText != null)
            {
                timerText.text = "あと" + Mathf.CeilToInt(remainingTime).ToString() + "秒";
            }

            // 3. 0秒になった時の処理
            if (remainingTime <= 0)
            {
                remainingTime = 0;
                isTimerRunning = false;
                TimeOver(); // 前に作った時間切れ関数を呼ぶ
            }
        }
    }

    void TimeOver()
    {
        isTimerRunning = false;

        // 1. メッセージを表示
        resultText.text = "時間切れ！ 攻撃できなかった……";
        resultText.color = Color.yellow;

        // 2. クイズUI（問題パネルなど）を隠す
        if (quizUI != null) quizUI.SetActive(false);

        // 3. ★InputFieldを隠す
        if (answerInput != null) answerInput.gameObject.SetActive(false);

        // 4. ★ターン終了ボタンを表示する
        if (turnEndButton != null) turnEndButton.SetActive(true);

        // 5. 敵の反撃を呼ぶ
        Invoke("EnemyRevenge", 1.0f);
    }


}