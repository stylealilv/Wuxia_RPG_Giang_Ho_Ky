// [NEW] CombatReward.cs

using System;
using System.Collections.Generic;
using GiangHoKy.Character;
using GiangHoKy.Items;

namespace GiangHoKy.Combat
{
    // Kết quả nhận phần thưởng.
    public enum RewardClaimResult
    {
        Success = 0,
        AlreadyClaimed = 1,
        InventoryFull = 2,
        WalletOverflow = 3,
        InvalidReward = 4,
        DuplicateEquipment = 5,
        InvalidPlayer = 6
    }

    // Gói phần thưởng đã được xác định của một trận thắng.
    public sealed class CombatReward
    {
        public int Silver { get; }
        public int Orb { get; }

        public IReadOnlyList<(ItemDataSO Data, int Quantity)>
            Items
        { get; }

        public IReadOnlyList<EquipmentInstance>
            Equipment
        { get; }

        public bool IsClaimed { get; private set; }

        public bool HasItems =>
            Items.Count > 0 || Equipment.Count > 0;

        public bool HasRewards =>
            Silver > 0 || Orb > 0 || HasItems;

        // Sao chép danh sách để giữ nguyên kết quả phần thưởng.
        public CombatReward(
            int silver,
            int orb,
            IEnumerable<(ItemDataSO Data, int Quantity)> items = null,
            IEnumerable<EquipmentInstance> equipment = null)
        {
            Silver = silver;
            Orb = orb;

            var itemList =
                new List<(ItemDataSO Data, int Quantity)>();

            var equipmentList =
                new List<EquipmentInstance>();

            if (items != null)
            {
                itemList.AddRange(items);
            }

            if (equipment != null)
            {
                equipmentList.AddRange(equipment);
            }

            Items = itemList.AsReadOnly();
            Equipment = equipmentList.AsReadOnly();
        }

        // Nhận toàn bộ phần thưởng trong một giao dịch.
        public RewardClaimResult TryClaim(PlayerRuntime player)
        {
            if (IsClaimed)
            {
                return RewardClaimResult.AlreadyClaimed;
            }

            if (player == null)
            {
                return RewardClaimResult.InvalidPlayer;
            }

            if (Silver < 0 || Orb < 0)
            {
                return RewardClaimResult.InvalidReward;
            }

            Wallet wallet = player.Wallet;
            Inventory inventory = player.Inventory;

            // Kiểm tra tràn số trước khi thay đổi hành trang.
            if (Silver > int.MaxValue - wallet.Silver ||
                Orb > int.MaxValue - wallet.Orb)
            {
                return RewardClaimResult.WalletOverflow;
            }

            Action applyChanges = null;

            // Kiểm tra toàn bộ vật phẩm cùng lúc.
            if (HasItems)
            {
                InventoryResult result =
                    inventory.TryPrepareReward(
                        Items,
                        Equipment,
                        out applyChanges
                    );

                if (result != InventoryResult.Success)
                {
                    return ConvertInventoryResult(result);
                }
            }

            // Không có event hoặc thao tác bất đồng bộ
            // giữa bước kiểm tra và cập nhật dữ liệu.
            applyChanges?.Invoke();

            // Khóa nhận lại trước khi Wallet phát event.
            IsClaimed = true;

            // Điều kiện TryAdd đã được kiểm tra phía trên.
            wallet.TryAdd(Silver, Orb);

            if (HasItems)
            {
                inventory.NotifyRewardReceived();
            }

            return RewardClaimResult.Success;
        }

        // Chuyển lỗi hành trang thành kết quả nhận thưởng.
        private static RewardClaimResult ConvertInventoryResult(
            InventoryResult result)
        {
            switch (result)
            {
                case InventoryResult.InventoryFull:
                    return RewardClaimResult.InventoryFull;

                case InventoryResult.DuplicateEquipment:
                    return RewardClaimResult.DuplicateEquipment;

                default:
                    return RewardClaimResult.InvalidReward;
            }
        }
    }
}