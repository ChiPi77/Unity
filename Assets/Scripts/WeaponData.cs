using UnityEngine;

// プロジェクトウィンドウの右クリックメニューから武器を作れるようにする
[CreateAssetMenu(fileName = "NewWeapon", menuName = "Battle/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName; // 武器の名前
    public int attackPower;   // 攻撃力
}