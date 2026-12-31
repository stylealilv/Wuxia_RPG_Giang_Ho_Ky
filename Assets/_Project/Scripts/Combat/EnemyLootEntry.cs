// [NEW] EnemyLootEntry.cs

using System;
using UnityEngine;
using GiangHoKy.Items;

namespace GiangHoKy.Combat
{
    // Cấu hình một dòng vật phẩm rơi từ Enemy.
    [Serializable]
    public sealed class EnemyLootEntry
    {
        [SerializeField]
        private ItemDataSO item;

        [SerializeField, Range(0, 100)]
        private int dropChance = 100;

        [SerializeField, Min(1)]
        private int minQuantity = 1;

        [SerializeField, Min(1)]
        private int maxQuantity = 1;

        public ItemDataSO Item => item;

        public int DropChance => dropChance;

        public int MinQuantity => minQuantity;

        public int MaxQuantity => maxQuantity;

        // Kiểm tra cấu hình trước khi tạo phần thưởng.
        public bool IsValid()
        {
            if (item == null || !item.IsValid())
            {
                return false;
            }

            if (dropChance < 0 || dropChance > 100)
            {
                return false;
            }

            if (minQuantity <= 0 ||
                maxQuantity < minQuantity ||
                maxQuantity == int.MaxValue)
            {
                return false;
            }

            switch (item.Type)
            {
                case ItemType.Material:
                case ItemType.Consumable:
                    return true;

                case ItemType.Equipment:
                    return item is EquipmentDataSO &&
                           minQuantity == 1 &&
                           maxQuantity == 1;

                default:
                    return false;
            }
        }
    }
}