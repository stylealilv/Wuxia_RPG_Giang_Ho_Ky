// [NEW] InventorySlot.cs

using System;

namespace GiangHoKy.Items
{
    // Đại diện cho một ô đang chứa vật phẩm trong hành trang.
    public sealed class InventorySlot
    {
        // ==============================
        // ITEM DATA
        // ==============================

        // Cấu hình chung của vật phẩm.
        public ItemDataSO Data { get; }

        // ID của loại vật phẩm.
        public string ItemId => Data.ItemId;

        // Loại vật phẩm.
        public ItemType Type => Data.Type;

        // ==============================
        // EQUIPMENT DATA
        // ==============================

        // Trang bị cụ thể nếu ô đang chứa Equipment.
        public EquipmentInstance Equipment { get; }

        // Kiểm tra ô có chứa trang bị hay không.
        public bool IsEquipment => Equipment != null;

        // ==============================
        // STACK DATA
        // ==============================

        // Số lượng vật phẩm hiện tại trong ô.
        public int Quantity { get; private set; }

        // Số lượng tối đa được phép chứa trong ô.
        public int MaxStack => Data.MaxStack;

        // Kiểm tra khả năng xếp chồng.
        public bool IsStackable =>
            !IsEquipment && Data.IsStackable;

        // Số lượng vật phẩm có thể thêm vào ô.
        public int RemainingSpace =>
            Math.Max(0, MaxStack - Quantity);

        // Kiểm tra ô đã đầy.
        public bool IsFull => Quantity >= MaxStack;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // Chỉ khởi tạo sau khi dữ liệu được kiểm tra.
        private InventorySlot(
            ItemDataSO data,
            int quantity,
            EquipmentInstance equipment)
        {
            Data = data;

            Quantity = quantity;

            Equipment = equipment;
        }

        // ==============================
        // CREATE ITEM SLOT
        // ==============================

        // Tạo ô chứa nguyên liệu hoặc đan dược.
        public static InventoryResult TryCreateItem(
            ItemDataSO data,
            int quantity,
            out InventorySlot slot)
        {
            slot = null;

            if (data == null || !data.IsValid())
            {
                return InventoryResult.InvalidItem;
            }

            if (data.Type != ItemType.Material &&
                data.Type != ItemType.Consumable)
            {
                return InventoryResult.InvalidItemType;
            }

            if (quantity <= 0 || quantity > data.MaxStack)
            {
                return InventoryResult.InvalidQuantity;
            }

            slot = new InventorySlot(
                data,
                quantity,
                null
            );

            return InventoryResult.Success;
        }

        // ==============================
        // CREATE EQUIPMENT SLOT
        // ==============================

        // Tạo ô chứa một trang bị đã có InstanceId.
        public static InventoryResult TryCreateEquipment(
            EquipmentInstance equipment,
            out InventorySlot slot)
        {
            slot = null;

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

            slot = new InventorySlot(
                equipment.Data,
                1,
                equipment
            );

            return InventoryResult.Success;
        }

        // ==============================
        // STACK COMPATIBILITY
        // ==============================

        // Kiểm tra vật phẩm có thể xếp vào cùng ô.
        public bool CanStackWith(ItemDataSO data)
        {
            if (data == null || !data.IsValid())
            {
                return false;
            }

            if (!IsStackable || !data.IsStackable)
            {
                return false;
            }

            if (Type != data.Type)
            {
                return false;
            }

            return string.Equals(
                ItemId,
                data.ItemId,
                StringComparison.Ordinal
            );
        }

        // ==============================
        // ADD QUANTITY
        // ==============================

        // Tăng số lượng trong ô mà không vượt MaxStack.
        internal InventoryResult TryAddQuantity(
            int quantity)
        {
            if (IsEquipment)
            {
                return InventoryResult.InvalidItemType;
            }

            if (quantity <= 0)
            {
                return InventoryResult.InvalidQuantity;
            }

            if (quantity > RemainingSpace)
            {
                return InventoryResult.InventoryFull;
            }

            Quantity += quantity;

            return InventoryResult.Success;
        }

        // ==============================
        // REMOVE QUANTITY
        // ==============================

        // Giảm số lượng nhưng vẫn giữ ô có vật phẩm.
        internal InventoryResult TryRemoveQuantity(
            int quantity)
        {
            if (IsEquipment)
            {
                return InventoryResult.InvalidItemType;
            }

            if (quantity <= 0)
            {
                return InventoryResult.InvalidQuantity;
            }

            if (quantity > Quantity)
            {
                return InventoryResult.NotEnoughQuantity;
            }

            // Inventory sẽ xóa slot khi tiêu hao toàn bộ.
            if (quantity == Quantity)
            {
                return InventoryResult.InvalidQuantity;
            }

            Quantity -= quantity;

            return InventoryResult.Success;
        }
    }
}