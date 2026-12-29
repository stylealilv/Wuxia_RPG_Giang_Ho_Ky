using UnityEngine;

namespace GiangHoKy.Combat
{
    [CreateAssetMenu(
        fileName = "CombatConfig",
        menuName = "Giang Ho Ky/Combat/Combat Config")]
    public class CombatConfigSO : ScriptableObject
    {
        // [NEW] Cấu hình công thức sát thương.
        [Header("Công thức sát thương")]

        [SerializeField, Min(1f)]
        [Tooltip("Khi DEF bằng giá trị này, giảm 50% sát thương.")]
        private float defenseConstant = 50f;

        [Header("Tấn công thường")]

        [SerializeField, Min(0f)]
        private float normalAttackMultiplier = 1f;

        [SerializeField, Min(0)]
        private int normalAttackMPRecovery = 5;

        [Header("Võ công")]

        [SerializeField, Min(0f)]
        private float skillDamageMultiplier = 2f;

        [SerializeField, Min(0)]
        private int skillMPCost = 20;

        [Header("Phòng thủ")]

        [SerializeField, Range(0f, 1f)]
        private float guardDamageReduction = 0.7f;

        [SerializeField, Min(0)]
        private int guardMPRecovery = 10;

        [Header("Hồi phục sau chiến thắng")]

        [SerializeField, Range(0f, 1f)]
        private float victoryMPRecoveryRate = 0.3f;

        // [NEW] Hằng số phòng ngự.
        public float DefenseConstant =>
            defenseConstant;

        // Tấn công thường
        public float NormalAttackMultiplier =>
            normalAttackMultiplier;

        public int NormalAttackMPRecovery =>
            normalAttackMPRecovery;

        // Võ công
        public float SkillDamageMultiplier =>
            skillDamageMultiplier;

        public int SkillMPCost =>
            skillMPCost;

        // Phòng thủ
        public float GuardDamageReduction =>
            guardDamageReduction;

        public int GuardMPRecovery =>
            guardMPRecovery;

        // Hồi phục sau chiến thắng
        public float VictoryMPRecoveryRate =>
            victoryMPRecoveryRate;

        // Tính lượng MP hồi phục sau chiến thắng.
        public int CalculateVictoryMPRecovery(int maxMP)
        {
            if (maxMP <= 0)
            {
                return 0;
            }

            return Mathf.RoundToInt(
                maxMP * victoryMPRecoveryRate
            );
        }
    }
}