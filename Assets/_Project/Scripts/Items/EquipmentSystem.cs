// [NEW] EquipmentSystem.cs

using System;

namespace GiangHoKy.Items
{
    // Quản lý các trang bị đang mặc của người chơi.
    public sealed class EquipmentSystem
    {
        // ==============================
        // REFERENCES
        // ==============================

        private readonly Inventory inventory;

        // ==============================
        // EQUIPPED ITEMS
        // ==============================

        public EquipmentInstance Weapon { get; private set; }

        public EquipmentInstance Armor { get; private set; }

        public EquipmentInstance Accessory { get; private set; }

        // ==============================
        // EVENTS
        // ==============================

        // Thông báo khi trang bị thay đổi thành công.
        public event Action OnEquipmentChanged;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // Inventory khởi tạo hệ thống trang bị tương ứng.
        internal EquipmentSystem(Inventory inventory)
        {
            this.inventory = inventory ??
                throw new ArgumentNullException(
                    nameof(inventory)
                );
        }

        // ==============================
        // EQUIPMENT QUERIES
        // ==============================

        // Lấy trang bị đang mặc theo vị trí.
        public EquipmentInstance GetEquipped(
            EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.Weapon:
                    return Weapon;

                case EquipmentSlot.Armor:
                    return Armor;

                case EquipmentSlot.Accessory:
                    return Accessory;

                default:
                    return null;
            }
        }

        // Kiểm tra một vị trí đã có trang bị.
        public bool HasEquipment(EquipmentSlot slot)
        {
            return GetEquipped(slot) != null;
        }

        // Kiểm tra một trang bị cụ thể đang được mặc.
        public bool IsEquipped(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
            {
                return false;
            }

            return MatchesInstance(Weapon, instanceId) ||
                   MatchesInstance(Armor, instanceId) ||
                   MatchesInstance(Accessory, instanceId);
        }

        // ==============================
        // EQUIP
        // ==============================

        // Mặc hoặc hoán đổi trang bị từ hành trang.
        public InventoryResult TryEquip(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
            {
                return InventoryResult.InvalidItem;
            }

            if (IsEquipped(instanceId))
            {
                return InventoryResult.DuplicateEquipment;
            }

            EquipmentInstance incoming =
                inventory.GetEquipment(instanceId);

            if (incoming == null)
            {
                return InventoryResult.ItemNotFound;
            }

            if (incoming.Data == null ||
                !incoming.Data.IsValid())
            {
                return InventoryResult.InvalidItem;
            }

            EquipmentSlot slot = incoming.EquipmentSlot;

            if (!IsValidSlot(slot))
            {
                return InventoryResult.InvalidItemType;
            }

            EquipmentInstance outgoing =
                GetEquipped(slot);

            // Cập nhật hành trang sau khi kiểm tra hợp lệ.
            InventoryResult result =
                inventory.TryExchangeEquipment(
                    incoming,
                    outgoing
                );

            if (result != InventoryResult.Success)
            {
                return result;
            }

            // Cập nhật vị trí mặc trước khi phát event.
            SetEquipped(slot, incoming);

            NotifyChanges();

            return InventoryResult.Success;
        }

        // ==============================
        // UNEQUIP
        // ==============================

        // Tháo trang bị và đưa về hành trang.
        public InventoryResult TryUnequip(
            EquipmentSlot slot)
        {
            if (!IsValidSlot(slot))
            {
                return InventoryResult.InvalidItemType;
            }

            EquipmentInstance outgoing =
                GetEquipped(slot);

            if (outgoing == null)
            {
                return InventoryResult.ItemNotFound;
            }

            InventoryResult result =
                inventory.TryExchangeEquipment(
                    null,
                    outgoing
                );

            if (result != InventoryResult.Success)
            {
                return result;
            }

            SetEquipped(slot, null);

            NotifyChanges();

            return InventoryResult.Success;
        }

        // ==============================
        // INTERNAL HELPERS
        // ==============================

        // Kiểm tra vị trí trang bị được hỗ trợ.
        private static bool IsValidSlot(
            EquipmentSlot slot)
        {
            return slot == EquipmentSlot.Weapon ||
                   slot == EquipmentSlot.Armor ||
                   slot == EquipmentSlot.Accessory;
        }

        // So sánh InstanceId của từng món.
        private static bool MatchesInstance(
            EquipmentInstance equipment,
            string instanceId)
        {
            return equipment != null &&
                   string.Equals(
                       equipment.InstanceId,
                       instanceId,
                       StringComparison.Ordinal
                   );
        }

        // Gán trang bị vào đúng vị trí đã kiểm tra.
        private void SetEquipped(
            EquipmentSlot slot,
            EquipmentInstance equipment)
        {
            switch (slot)
            {
                case EquipmentSlot.Weapon:
                    Weapon = equipment;
                    break;

                case EquipmentSlot.Armor:
                    Armor = equipment;
                    break;

                case EquipmentSlot.Accessory:
                    Accessory = equipment;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(slot)
                    );
            }
        }

        // Thông báo khi cả hai hệ thống đã cập nhật xong.
        private void NotifyChanges()
        {
            OnEquipmentChanged?.Invoke();

            inventory.NotifyEquipmentExchange();
        }
    }
}