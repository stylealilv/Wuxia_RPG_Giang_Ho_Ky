// [MODIFIED] Inventory.cs

using System;
using System.Collections.Generic;

namespace GiangHoKy.Items
{
    // Quản lý hành trang và vật phẩm của người chơi.
    public sealed class Inventory
    {
        public const int DefaultCapacity = 30;

        private readonly List<InventorySlot> slots;

        public int Capacity { get; }
        public int UsedSlots => slots.Count;
        public int FreeSlots => Capacity - UsedSlots;
        public bool IsFull => UsedSlots >= Capacity;

        public IReadOnlyList<InventorySlot> Slots { get; }

        public EquipmentSystem Equipment { get; }

        public event Action OnInventoryChanged;

        // Khởi tạo hành trang và hệ thống trang bị.
        public Inventory(int capacity = DefaultCapacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity),
                    "Sức chứa hành trang phải lớn hơn 0."
                );
            }

            Capacity = capacity;
            slots = new List<InventorySlot>();
            Slots = slots.AsReadOnly();
            Equipment = new EquipmentSystem(this);
        }

        // Tổng số lượng vật phẩm theo ItemId.
        public int GetQuantity(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            int total = 0;

            foreach (InventorySlot slot in slots)
            {
                if (!string.Equals(
                        slot.ItemId,
                        itemId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                if (slot.Quantity > int.MaxValue - total)
                {
                    return int.MaxValue;
                }

                total += slot.Quantity;
            }

            return total;
        }

        // Kiểm tra số lượng vật phẩm.
        public bool HasItem(string itemId, int quantity = 1)
        {
            return quantity > 0 &&
                   GetQuantity(itemId) >= quantity;
        }

        // Kiểm tra trang bị trong hành trang.
        public bool ContainsEquipment(string instanceId)
        {
            return FindEquipmentIndex(instanceId) >= 0;
        }

        // Lấy trang bị theo InstanceId.
        public EquipmentInstance GetEquipment(string instanceId)
        {
            int index = FindEquipmentIndex(instanceId);

            return index < 0 ? null : slots[index].Equipment;
        }

        // Kiểm tra khả năng nhận toàn bộ vật phẩm.
        public InventoryResult CanAddItem(
            ItemDataSO data,
            int quantity)
        {
            if (data == null || !data.IsValid())
            {
                return InventoryResult.InvalidItem;
            }

            if (data.Type != ItemType.Material &&
                data.Type != ItemType.Consumable)
            {
                return InventoryResult.InvalidItemType;
            }

            if (quantity <= 0)
            {
                return InventoryResult.InvalidQuantity;
            }

            long availableSpace =
                (long)FreeSlots * data.MaxStack;

            foreach (InventorySlot slot in slots)
            {
                if (slot.CanStackWith(data))
                {
                    availableSpace += slot.RemainingSpace;
                }
            }

            if (quantity > availableSpace)
            {
                return InventoryResult.InventoryFull;
            }

            return InventoryResult.Success;
        }

        // Thêm nguyên liệu hoặc đan dược.
        public InventoryResult TryAddItem(
            ItemDataSO data,
            int quantity)
        {
            InventoryResult result = CanAddItem(data, quantity);

            if (result != InventoryResult.Success)
            {
                return result;
            }

            int remaining = quantity;

            List<InventorySlot> updatedSlots =
                new List<InventorySlot>(slots);

            // Ưu tiên lấp đầy stack hiện có.
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];

                if (!slot.CanStackWith(data) || slot.IsFull)
                {
                    continue;
                }

                int amountToAdd = Math.Min(
                    remaining,
                    slot.RemainingSpace
                );

                result = InventorySlot.TryCreateItem(
                    slot.Data,
                    slot.Quantity,
                    out InventorySlot updatedSlot
                );

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                result = updatedSlot.TryAddQuantity(amountToAdd);

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                updatedSlots[i] = updatedSlot;
                remaining -= amountToAdd;
            }

            // Tạo stack mới cho số lượng còn lại.
            while (remaining > 0)
            {
                if (updatedSlots.Count >= Capacity)
                {
                    return InventoryResult.InventoryFull;
                }

                int stackQuantity = Math.Min(
                    remaining,
                    data.MaxStack
                );

                result = InventorySlot.TryCreateItem(
                    data,
                    stackQuantity,
                    out InventorySlot newSlot
                );

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                updatedSlots.Add(newSlot);
                remaining -= stackQuantity;
            }

            ApplySlotChanges(updatedSlots);

            return InventoryResult.Success;
        }

        // Tiêu hao vật phẩm từ stack cuối.
        public InventoryResult TryRemoveItem(
            string itemId,
            int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return InventoryResult.InvalidItem;
            }

            if (quantity <= 0)
            {
                return InventoryResult.InvalidQuantity;
            }

            int availableQuantity = 0;

            foreach (InventorySlot slot in slots)
            {
                if (!string.Equals(
                        slot.ItemId,
                        itemId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                if (slot.IsEquipment)
                {
                    return InventoryResult.InvalidItemType;
                }

                if (slot.Quantity >= quantity - availableQuantity)
                {
                    availableQuantity = quantity;
                    break;
                }

                availableQuantity += slot.Quantity;
            }

            if (availableQuantity == 0)
            {
                return InventoryResult.ItemNotFound;
            }

            if (availableQuantity < quantity)
            {
                return InventoryResult.NotEnoughQuantity;
            }

            List<InventorySlot> updatedSlots =
                new List<InventorySlot>(slots);

            int remaining = quantity;

            for (int i = slots.Count - 1;
                 i >= 0 && remaining > 0;
                 i--)
            {
                InventorySlot slot = slots[i];

                if (!string.Equals(
                        slot.ItemId,
                        itemId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                if (slot.IsEquipment)
                {
                    return InventoryResult.InvalidItemType;
                }

                if (remaining >= slot.Quantity)
                {
                    remaining -= slot.Quantity;
                    updatedSlots.RemoveAt(i);
                    continue;
                }

                InventoryResult result =
                    InventorySlot.TryCreateItem(
                        slot.Data,
                        slot.Quantity,
                        out InventorySlot updatedSlot
                    );

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                result = updatedSlot.TryRemoveQuantity(remaining);

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                updatedSlots[i] = updatedSlot;
                remaining = 0;
            }

            if (remaining != 0)
            {
                return InventoryResult.NotEnoughQuantity;
            }

            ApplySlotChanges(updatedSlots);

            return InventoryResult.Success;
        }

        // Kiểm tra trang bị trong túi và đang mặc.
        public InventoryResult CanAddEquipment(
            EquipmentInstance equipment)
        {
            if (equipment == null ||
                equipment.Data == null ||
                !equipment.Data.IsValid())
            {
                return InventoryResult.InvalidItem;
            }

            if (equipment.Data.Type != ItemType.Equipment)
            {
                return InventoryResult.InvalidItemType;
            }

            if (ContainsEquipment(equipment.InstanceId) ||
                Equipment.IsEquipped(equipment.InstanceId))
            {
                return InventoryResult.DuplicateEquipment;
            }

            if (IsFull)
            {
                return InventoryResult.InventoryFull;
            }

            return InventoryResult.Success;
        }

        // Thêm trang bị độc lập.
        public InventoryResult TryAddEquipment(
            EquipmentInstance equipment)
        {
            InventoryResult result = CanAddEquipment(equipment);

            if (result != InventoryResult.Success)
            {
                return result;
            }

            result = InventorySlot.TryCreateEquipment(
                equipment,
                out InventorySlot slot
            );

            if (result != InventoryResult.Success)
            {
                return result;
            }

            slots.Add(slot);
            NotifyInventoryChanged();

            return InventoryResult.Success;
        }

        // Lấy trang bị ra khỏi hành trang.
        public InventoryResult TryRemoveEquipment(
            string instanceId,
            out EquipmentInstance equipment)
        {
            equipment = null;

            if (string.IsNullOrWhiteSpace(instanceId))
            {
                return InventoryResult.InvalidItem;
            }

            int index = FindEquipmentIndex(instanceId);

            if (index < 0)
            {
                return InventoryResult.ItemNotFound;
            }

            equipment = slots[index].Equipment;
            slots.RemoveAt(index);

            NotifyInventoryChanged();

            return InventoryResult.Success;
        }

        // Chuyển trang bị giữa hành trang và vị trí đang mặc.
        internal InventoryResult TryExchangeEquipment(
            EquipmentInstance incoming,
            EquipmentInstance outgoing)
        {
            if (incoming == null && outgoing == null)
            {
                return InventoryResult.InvalidItem;
            }

            int incomingIndex = -1;

            if (incoming != null)
            {
                incomingIndex =
                    FindEquipmentIndex(incoming.InstanceId);

                if (incomingIndex < 0 ||
                    !ReferenceEquals(
                        slots[incomingIndex].Equipment,
                        incoming))
                {
                    return InventoryResult.ItemNotFound;
                }

                if (Equipment.IsEquipped(incoming.InstanceId))
                {
                    return InventoryResult.DuplicateEquipment;
                }
            }

            InventorySlot outgoingSlot = null;

            if (outgoing != null)
            {
                if (outgoing.Data == null ||
                    !outgoing.Data.IsValid())
                {
                    return InventoryResult.InvalidItem;
                }

                if (!ReferenceEquals(
                        Equipment.GetEquipped(
                            outgoing.EquipmentSlot
                        ),
                        outgoing))
                {
                    return InventoryResult.ItemNotFound;
                }

                if (ContainsEquipment(outgoing.InstanceId))
                {
                    return InventoryResult.DuplicateEquipment;
                }

                if (incoming == null && IsFull)
                {
                    return InventoryResult.InventoryFull;
                }

                if (incoming != null &&
                    incoming.EquipmentSlot != outgoing.EquipmentSlot)
                {
                    return InventoryResult.InvalidItemType;
                }

                InventoryResult result =
                    InventorySlot.TryCreateEquipment(
                        outgoing,
                        out outgoingSlot
                    );

                if (result != InventoryResult.Success)
                {
                    return result;
                }
            }

            if (incoming != null && outgoing != null)
            {
                slots[incomingIndex] = outgoingSlot;
            }
            else if (incoming != null)
            {
                slots.RemoveAt(incomingIndex);
            }
            else
            {
                slots.Add(outgoingSlot);
            }

            return InventoryResult.Success;
        }

        internal void NotifyEquipmentExchange()
        {
            NotifyInventoryChanged();
        }

        // [NEW] Chuẩn bị toàn bộ phần thưởng trên hành trang tạm.
        internal InventoryResult TryPrepareReward(
            IReadOnlyList<(ItemDataSO Data, int Quantity)> items,
            IReadOnlyList<EquipmentInstance> equipment,
            out Action applyChanges)
        {
            applyChanges = null;

            if (items == null || equipment == null)
            {
                return InventoryResult.InvalidItem;
            }

            Inventory temporary = new Inventory(Capacity);

            // TryAddItem tạo bản sao trước khi thay đổi stack.
            temporary.slots.AddRange(slots);

            foreach (var item in items)
            {
                InventoryResult result =
                    temporary.TryAddItem(item.Data, item.Quantity);

                if (result != InventoryResult.Success)
                {
                    return result;
                }
            }

            foreach (EquipmentInstance instance in equipment)
            {
                // Hành trang tạm không chứa đồ đang mặc.
                if (instance != null &&
                    Equipment.IsEquipped(instance.InstanceId))
                {
                    return InventoryResult.DuplicateEquipment;
                }

                InventoryResult result =
                    temporary.TryAddEquipment(instance);

                if (result != InventoryResult.Success)
                {
                    return result;
                }
            }

            // Chỉ áp dụng sau khi toàn bộ gói hợp lệ.
            // Chưa phát event để chờ cập nhật Wallet.
            applyChanges = () =>
            {
                slots.Clear();
                slots.AddRange(temporary.slots);
            };

            return InventoryResult.Success;
        }

        // [NEW] Thông báo sau khi nhận thưởng hoàn tất.
        internal void NotifyRewardReceived()
        {
            NotifyInventoryChanged();
        }

        // Tìm vị trí trang bị theo InstanceId.
        private int FindEquipmentIndex(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
            {
                return -1;
            }

            for (int i = 0; i < slots.Count; i++)
            {
                InventorySlot slot = slots[i];

                if (!slot.IsEquipment)
                {
                    continue;
                }

                if (string.Equals(
                        slot.Equipment.InstanceId,
                        instanceId,
                        StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private void ApplySlotChanges(
            List<InventorySlot> updatedSlots)
        {
            slots.Clear();
            slots.AddRange(updatedSlots);

            NotifyInventoryChanged();
        }

        private void NotifyInventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }
    }
}