// [NEW] ConsumableDataSO.cs

using UnityEngine;

namespace GiangHoKy.Items
{
    // Dữ liệu cấu hình đan dược.
    [CreateAssetMenu(
        fileName = "NewConsumableData",
        menuName = "Giang Ho Ky/Items/Consumable Data")]
    public class ConsumableDataSO : ItemDataSO
    {
        // ==============================
        // CONSUMABLE SETTINGS
        // ==============================

        [Header("Phân loại đan dược")]

        [SerializeField]
        private ConsumableType consumableType =
            ConsumableType.Recovery;

        // ==============================
        // USAGE SETTINGS
        // ==============================

        [Header("Điều kiện sử dụng")]

        [SerializeField]
        [Tooltip("Cho phép sử dụng trong chiến đấu.")]
        private bool canUseInCombat = true;

        [SerializeField]
        [Tooltip("Cho phép sử dụng ngoài chiến đấu.")]
        private bool canUseOutsideCombat = true;

        // ==============================
        // RECOVERY SETTINGS
        // ==============================

        [Header("Hồi phục")]

        [SerializeField]
        [Range(0, 100)]
        [Tooltip("Phần trăm HP tối đa được hồi.")]
        private int hpRecoveryPercent;

        [SerializeField]
        [Range(0, 100)]
        [Tooltip("Phần trăm MP tối đa được hồi.")]
        private int mpRecoveryPercent;

        // ==============================
        // BUFF SETTINGS
        // ==============================

        [Header("Tăng chỉ số tạm thời")]

        [SerializeField]
        [Min(0)]
        [Tooltip("Phần trăm tăng sức tấn công.")]
        private int attackBuffPercent;

        [SerializeField]
        [Min(0)]
        [Tooltip("Phần trăm tăng phòng thủ.")]
        private int defenseBuffPercent;

        // ==============================
        // PUBLIC PROPERTIES
        // ==============================

        // Đan dược luôn thuộc nhóm Consumable.
        public override ItemType Type =>
            ItemType.Consumable;

        public ConsumableType ConsumableType =>
            consumableType;

        // Phá Cảnh Đan chỉ sử dụng khi đột phá.
        public bool CanUseInCombat =>
            consumableType != ConsumableType.Breakthrough &&
            canUseInCombat;

        public bool CanUseOutsideCombat =>
            consumableType != ConsumableType.Breakthrough &&
            canUseOutsideCombat;

        // Hiệu quả hồi phục.
        public int HPRecoveryPercent =>
            consumableType == ConsumableType.Recovery
                ? Mathf.Clamp(hpRecoveryPercent, 0, 100)
                : 0;

        public int MPRecoveryPercent =>
            consumableType == ConsumableType.Recovery
                ? Mathf.Clamp(mpRecoveryPercent, 0, 100)
                : 0;

        // Hiệu quả tăng chỉ số.
        public int AttackBuffPercent =>
            consumableType == ConsumableType.Buff
                ? Mathf.Max(0, attackBuffPercent)
                : 0;

        public int DefenseBuffPercent =>
            consumableType == ConsumableType.Buff
                ? Mathf.Max(0, defenseBuffPercent)
                : 0;

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra cấu hình chung và từng nhóm đan dược.
        public override bool IsValid()
        {
            if (!base.IsValid())
            {
                return false;
            }

            switch (consumableType)
            {
                case ConsumableType.Recovery:
                    return IsRecoveryValid();

                case ConsumableType.Buff:
                    return IsBuffValid();

                case ConsumableType.Breakthrough:
                    return IsBreakthroughValid();

                default:
                    return false;
            }
        }

        // Thuốc hồi phục cần có ít nhất một hiệu quả.
        private bool IsRecoveryValid()
        {
            if (!canUseInCombat && !canUseOutsideCombat)
            {
                return false;
            }

            if (hpRecoveryPercent < 0 ||
                hpRecoveryPercent > 100)
            {
                return false;
            }

            if (mpRecoveryPercent < 0 ||
                mpRecoveryPercent > 100)
            {
                return false;
            }

            return hpRecoveryPercent > 0 ||
                   mpRecoveryPercent > 0;
        }

        // Thuốc tăng chỉ số cần có ít nhất một hiệu quả.
        private bool IsBuffValid()
        {
            if (!canUseInCombat && !canUseOutsideCombat)
            {
                return false;
            }

            if (attackBuffPercent < 0 ||
                defenseBuffPercent < 0)
            {
                return false;
            }

            return attackBuffPercent > 0 ||
                   defenseBuffPercent > 0;
        }

        // Phá Cảnh Đan không được sử dụng trực tiếp.
        private bool IsBreakthroughValid()
        {
            return !canUseInCombat &&
                   !canUseOutsideCombat;
        }

        // Chuẩn hóa dữ liệu khi chỉnh trong Inspector.
        protected override void OnValidate()
        {
            base.OnValidate();

            hpRecoveryPercent = Mathf.Clamp(
                hpRecoveryPercent, 0, 100);

            mpRecoveryPercent = Mathf.Clamp(
                mpRecoveryPercent, 0, 100);

            attackBuffPercent = Mathf.Max(
                0, attackBuffPercent);

            defenseBuffPercent = Mathf.Max(
                0, defenseBuffPercent);

            // Khóa sử dụng trực tiếp đối với Phá Cảnh Đan.
            if (consumableType == ConsumableType.Breakthrough)
            {
                canUseInCombat = false;
                canUseOutsideCombat = false;
            }
        }
    }
}