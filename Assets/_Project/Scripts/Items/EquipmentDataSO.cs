// [NEW] EquipmentDataSO.cs

using UnityEngine;

namespace GiangHoKy.Items
{
    // Dữ liệu cấu hình cơ bản của trang bị.
    [CreateAssetMenu(
        fileName = "NewEquipmentData",
        menuName = "Giang Ho Ky/Items/Equipment Data")]
    public class EquipmentDataSO : ItemDataSO
    {
        // ==============================
        // EQUIPMENT SETTINGS
        // ==============================

        [Header("Phân loại trang bị")]

        [SerializeField]
        [Tooltip("Vị trí mặc trang bị trên nhân vật.")]
        private EquipmentSlot equipmentSlot =
            EquipmentSlot.Weapon;

        // ==============================
        // EQUIPMENT STAT BONUSES
        // ==============================

        [Header("Chỉ số cộng thêm")]

        [SerializeField]
        [Min(0)]
        [Tooltip("Sinh lực tối đa cộng thêm.")]
        private int maxHPBonus;

        [SerializeField]
        [Min(0)]
        [Tooltip("Linh lực tối đa cộng thêm.")]
        private int maxMPBonus;

        [SerializeField]
        [Min(0)]
        [Tooltip("Sức tấn công cộng thêm.")]
        private int attackBonus;

        [SerializeField]
        [Min(0)]
        [Tooltip("Phòng thủ cộng thêm.")]
        private int defenseBonus;

        // ==============================
        // PUBLIC PROPERTIES
        // ==============================

        // Trang bị luôn thuộc nhóm Equipment.
        public override ItemType Type =>
            ItemType.Equipment;

        // Mỗi trang bị chiếm một ô riêng.
        public override int MaxStack => 1;

        // Vị trí trang bị trên nhân vật.
        public EquipmentSlot EquipmentSlot =>
            equipmentSlot;

        // Chỉ số cơ bản trước khi cường hóa.
        public int MaxHPBonus =>
            Mathf.Max(0, maxHPBonus);

        public int MaxMPBonus =>
            Mathf.Max(0, maxMPBonus);

        public int AttackBonus =>
            Mathf.Max(0, attackBonus);

        public int DefenseBonus =>
            Mathf.Max(0, defenseBonus);

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra dữ liệu chung và cấu hình trang bị.
        public override bool IsValid()
        {
            if (!base.IsValid())
            {
                return false;
            }

            // Dữ liệu Inspector phải thống nhất với MaxStack.
            if (base.MaxStack != 1)
            {
                return false;
            }

            if (!IsEquipmentSlotValid())
            {
                return false;
            }

            if (!AreStatBonusesValid())
            {
                return false;
            }

            return true;
        }

        // Kiểm tra vị trí trang bị hợp lệ.
        private bool IsEquipmentSlotValid()
        {
            switch (equipmentSlot)
            {
                case EquipmentSlot.Weapon:
                case EquipmentSlot.Armor:
                case EquipmentSlot.Accessory:
                    return true;

                default:
                    return false;
            }
        }

        // Trang bị cần có ít nhất một chỉ số cộng thêm.
        private bool AreStatBonusesValid()
        {
            if (maxHPBonus < 0 ||
                maxMPBonus < 0 ||
                attackBonus < 0 ||
                defenseBonus < 0)
            {
                return false;
            }

            return maxHPBonus > 0 ||
                   maxMPBonus > 0 ||
                   attackBonus > 0 ||
                   defenseBonus > 0;
        }

        // Chuẩn hóa dữ liệu khi chỉnh trong Inspector.
        protected override void OnValidate()
        {
            base.OnValidate();

            maxHPBonus = Mathf.Max(0, maxHPBonus);

            maxMPBonus = Mathf.Max(0, maxMPBonus);

            attackBonus = Mathf.Max(0, attackBonus);

            defenseBonus = Mathf.Max(0, defenseBonus);
        }
    }
}
