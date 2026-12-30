// [MODIFIED] PlayerRuntime.cs

using System;
using GiangHoKy.Items; // [NEW]

namespace GiangHoKy.Character
{
    // Quản lý dữ liệu runtime thuộc về người chơi.
    public class PlayerRuntime
    {
        // ==============================
        // BASE DATA
        // ==============================

        // Dữ liệu cấu hình gốc của nhân vật.
        public CharacterDataSO BaseData { get; }

        // ==============================
        // RUNTIME DATA
        // ==============================

        // Chỉ số nhân vật dùng chung trong phiên chơi.
        public CharacterStats Stats { get; }

        // Ví tiền tệ của người chơi.
        public Wallet Wallet { get; }

        // [NEW] Hành trang của người chơi.
        public Inventory Inventory { get; }

        // [NEW] Dùng chung hệ thống trang bị của hành trang.
        public EquipmentSystem Equipment =>
            Inventory.Equipment;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // [MODIFIED] Khởi tạo dữ liệu runtime của người chơi.
        public PlayerRuntime(CharacterDataSO baseData)
        {
            if (baseData == null)
            {
                throw new ArgumentNullException(
                    nameof(baseData)
                );
            }

            BaseData = baseData;

            Stats = new CharacterStats(baseData);

            Wallet = new Wallet();

            // [NEW] Khởi tạo hành trang mặc định 30 ô.
            Inventory = new Inventory();

            // [NEW] Tự động cập nhật chỉ số khi đổi đồ.
            Equipment.OnEquipmentChanged += RecalculateStats;
        }

        // ==============================
        // [NEW] STAT CALCULATION
        // ==============================

        // Tính lại chỉ số từ dữ liệu gốc và trang bị.
        private void RecalculateStats()
        {
            long maxHP = Math.Max(1, BaseData.MaxHP);
            long maxMP = Math.Max(0, BaseData.MaxMP);
            long attack = Math.Max(0, BaseData.Attack);
            long defense = Math.Max(0, BaseData.Defense);

            AddEquipmentBonus(Equipment.Weapon);
            AddEquipmentBonus(Equipment.Armor);
            AddEquipmentBonus(Equipment.Accessory);

            Stats.ApplyStats(
                (int)Math.Min(maxHP, int.MaxValue),
                (int)Math.Min(maxMP, int.MaxValue),
                (int)Math.Min(attack, int.MaxValue),
                (int)Math.Min(defense, int.MaxValue)
            );

            // Cộng bonus của từng trang bị đang mặc.
            void AddEquipmentBonus(
                EquipmentInstance equipment)
            {
                if (equipment == null)
                {
                    return;
                }

                EquipmentDataSO data = equipment.Data;

                maxHP += data.MaxHPBonus;
                maxMP += data.MaxMPBonus;
                attack += data.AttackBonus;
                defense += data.DefenseBonus;
            }
        }
    }
}