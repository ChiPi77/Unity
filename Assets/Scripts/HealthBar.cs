using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshProを使う場合はこれが必要

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public Text hpText; // ここにさっき作ったHPTextをドラッグ＆ドロップ！

    private int maxHp;
    private int currentHp;

    public void SetMaxHealth(int health)
    {
        maxHp = health;
        currentHp = health;

        slider.maxValue = health;
        slider.value = health;

        UpdateText();
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        if (currentHp < 0) currentHp = 0;

        slider.value = currentHp;
        UpdateText();
    }

    // 数値を書き換える専用の関数
    void UpdateText()
    {
        if (hpText != null)
        {
            hpText.text = $"{currentHp} / {maxHp}";
        }
    }

    public int GetValue()
    {
        return currentHp; // 今のHPを外（BattleLogic）に教えてあげる
    }
}