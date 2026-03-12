using UnityEngine;
using UnityEngine.UI; // UIを操作するために追加

public class UnitStatus : MonoBehaviour
{
    [Header("HP設定")]
    [SerializeField] private int maxHp = 100;
    private int currentHp;

    [Header("連動させるUIスライダー")]
    [SerializeField] private Slider hpSlider;

    void Awake()
    {
        currentHp = maxHp;

        // スライダーの初期設定
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = currentHp;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

        // UI（スライダー）に反映
        if (hpSlider != null)
        {
            hpSlider.value = currentHp;
        }

        Debug.Log(gameObject.name + " の残りHP: " + currentHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " は倒れた！");
    }
}