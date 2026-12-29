using UnityEngine;

namespace GiangHoKy.Character
{
    [CreateAssetMenu(
        fileName = "NewCharacterData",
        menuName = "Giang Ho Ky/Character/Character Data")]
    public class CharacterDataSO : ScriptableObject
    {
        [Header("Thông tin nhân vật")]

        [SerializeField]
        private string characterName = "Vô Danh";

        [SerializeField]
        private Sprite portrait;

        [Header("Chỉ số cơ bản")]

        [SerializeField, Min(1)]
        private int maxHP = 100;

        [SerializeField, Min(0)]
        private int maxMP = 50;

        [SerializeField, Min(0)]
        private int attack = 15;

        [SerializeField, Min(0)]
        private int defense = 5;

        public string CharacterName => characterName;
        public Sprite Portrait => portrait;

        public int MaxHP => maxHP;
        public int MaxMP => maxMP;
        public int Attack => attack;
        public int Defense => defense;

        // Đảm bảo dữ liệu hợp lệ khi chỉnh trong Inspector.
        private void OnValidate()
        {
            maxHP = Mathf.Max(1, maxHP);
            maxMP = Mathf.Max(0, maxMP);
            attack = Mathf.Max(0, attack);
            defense = Mathf.Max(0, defense);
        }
    }
}