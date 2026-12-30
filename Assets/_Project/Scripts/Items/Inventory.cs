// [MODIFIED] Inventory.cs

using System;
using System.Collections.Generic;

namespace GiangHoKy.Items
{
    // Quản lý hành trang và vật phẩm của người chơi.
    public sealed class Inventory
    {
        // ==============================
        // CONSTANTS
        // ==============================

        public const int DefaultCapacity = 30;

        // ==============================
        // INTERNAL DATA
        // ==============================

        private readonly List<InventorySlot> slots;

        // ==============================
        // PUBLIC PROPERTIES
        // ==============================

        // Tổng số ô hành trang.
        public int Capacity { get; }

        // Số ô đang sử dụng.
        public int UsedSlots => slots.Count;

        // Số ô còn trống.
        public int FreeSlots => Capacity - UsedSlots;

        // Kiểm tra đã sử dụng hết số ô.
        public bool IsFull => UsedSlots >= Capacity;

        // Danh sách chỉ đọc dành cho các hệ thống khác.
        public IReadOnlyList<InventorySlot> Slots { get; }

        // [NEW] Hệ thống trang bị gắn với hành trang.
        public EquipmentSystem Equipment { get; }

        // ==============================
        // EVENTS
        // ==============================

        // Thông báo sau khi hành trang thay đổi thành công.
        public event Action OnInventoryChanged;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // [MODIFIED] Khởi tạo hành trang và hệ thống trang bị.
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

            // [NEW]
            Equipment = new EquipmentSystem(this);
        }

        // ==============================
        // ITEM QUERIES
        // ==============================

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

        // Kiểm tra có đủ số lượng vật phẩm yêu cầu.
        public bool HasItem(
            string itemId,
            int quantity = 1)
        {
            if (quantity <= 0)
            {
                return false;
            }

            return GetQuantity(itemId) >= quantity;
        }

        // Kiểm tra một trang bị cụ thể có trong hành trang.
        public bool ContainsEquipment(string instanceId)
        {
            return FindEquipmentIndex(instanceId) >= 0;
        }

        // [NEW] Lấy trang bị trong túi mà không xóa.
        public EquipmentInstance GetEquipment(
            string instanceId)
        {
            int index = FindEquipmentIndex(instanceId);

            if (index < 0)
            {
                return null;
            }

            return slots[index].Equipment;
        }

        // ==============================
        // CHECK ITEM CAPACITY
        // ==============================

        // Kiểm tra khả năng nhận toàn bộ số lượng vật phẩm.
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

            // Tính thêm chỗ trống trong các stack hiện có.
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

        // ==============================
        // ADD ITEM
        // ==============================

        // Thêm nguyên liệu hoặc đan dược vào hành trang.
        public InventoryResult TryAddItem(
            ItemDataSO data,
            int quantity)
        {
            InventoryResult result =
                CanAddItem(data, quantity);

            if (result != InventoryResult.Success)
            {
                return result;
            }

            int remaining = quantity;

            // Chuẩn bị trạng thái mới trước khi cập nhật.
            List<InventorySlot> updatedSlots =
                new List<InventorySlot>(slots);

            // Ưu tiên lấp đầy các stack hiện có.
            for (int i = 0;
                 i < slots.Count && remaining > 0;
                 i++)
            {
                InventorySlot slot = slots[i];

                if (!slot.CanStackWith(data) ||
                    slot.IsFull)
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

                result = updatedSlot.TryAddQuantity(
                    amountToAdd
                );

                if (result != InventoryResult.Success)
                {
                    return result;
                }

                updatedSlots[i] = updatedSlot;

                remaining -= amountToAdd;
            }

            // Tạo các ô mới cho số lượng còn lại.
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

        // ==============================
        // REMOVE ITEM
        // ==============================

        // Tiêu hao nguyên liệu hoặc đan dược theo ItemId.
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

            // Kiểm tra toàn bộ số lượng trước khi tiêu hao.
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

                if (slot.Quantity >=
                    quantity - availableQuantity)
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

            // Ưu tiên tiêu hao các stack phía cuối.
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

                // Xóa cả ô nếu tiêu hao toàn bộ stack.
                if (remaining >= slot.Quantity)
                {
                    remaining -= slot.Quantity;

                    updatedSlots.RemoveAt(i);

                    continue;
                }

                // Tạo bản sao cho ô cần giảm một phần.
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

                result = updatedSlot.TryRemoveQuantity(
                    remaining
                );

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

        // ==============================
        // CHECK EQUIPMENT CAPACITY
        // ==============================

        // [MODIFIED] Kiểm tra trang bị trong túi và đang mặc.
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

            // [MODIFIED] Ngăn trùng ID ở cả hai vị trí.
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

        // ==============================
        // ADD EQUIPMENT
        // ==============================

        // Thêm một trang bị độc lập vào hành trang.
        public InventoryResult TryAddEquipment(
            EquipmentInstance equipment)
        {
            InventoryResult result =
                CanAddEquipment(equipment);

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

        // ==============================
        // REMOVE EQUIPMENT
        // ==============================

        // Lấy đúng trang bị theo InstanceId.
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

        // ==============================
        // [NEW] EQUIPMENT EXCHANGE
        // ==============================

        // Chuyển trang bị giữa hành trang và vị trí đang mặc.
        // Chưa phát event cho tới khi EquipmentSystem hoàn tất.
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
                    incoming.EquipmentSlot !=
                    outgoing.EquipmentSlot)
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

            // Tất cả điều kiện đã hợp lệ.
            if (incoming != null && outgoing != null)
            {
                // Hoán đổi trực tiếp tại ô hiện có.
                slots[incomingIndex] = outgoingSlot;
            }
            else if (incoming != null)
            {
                // Mặc vào vị trí trống.
                slots.RemoveAt(incomingIndex);
            }
            else
            {
                // Tháo trang bị về hành trang.
                slots.Add(outgoingSlot);
            }

            return InventoryResult.Success;
        }

        // [NEW] Thông báo sau khi giao dịch hoàn tất.
        internal void NotifyEquipmentExchange()
        {
            NotifyInventoryChanged();
        }

        // ==============================
        // INTERNAL HELPERS
        // ==============================

        // Tìm vị trí trang bị trong danh sách.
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

        // Áp dụng dữ liệu khi toàn bộ thao tác đã hợp lệ.
        private void ApplySlotChanges(
            List<InventorySlot> updatedSlots)
        {
            slots.Clear();

            slots.AddRange(updatedSlots);

            NotifyInventoryChanged();
        }

        // Phát sự kiện sau khi hoàn tất thay đổi.
        private void NotifyInventoryChanged()
        {
            OnInventoryChanged?.Invoke();
        }
    }
}