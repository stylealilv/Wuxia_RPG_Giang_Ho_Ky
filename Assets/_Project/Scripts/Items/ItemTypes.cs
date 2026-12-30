// [NEW] ItemTypes.cs

namespace GiangHoKy.Items
{
    // ==============================
    // ITEM TYPE
    // ==============================

    // Phân loại vật phẩm trong Inventory.
    public enum ItemType
    {
        Material = 0,
        Consumable = 1,
        Equipment = 2
    }

    // ==============================
    // ITEM RARITY
    // ==============================

    // Phẩm chất vật phẩm.
    public enum ItemRarity
    {
        Common = 0,
        Rare = 1,
        Epic = 2
    }

    // ==============================
    // EQUIPMENT SLOT
    // ==============================

    // Vị trí trang bị trên nhân vật.
    public enum EquipmentSlot
    {
        Weapon = 0,
        Armor = 1,
        Accessory = 2
    }

    // ==============================
    // CONSUMABLE TYPE
    // ==============================

    // Phân loại công dụng của đan dược.
    public enum ConsumableType
    {
        Recovery = 0,
        Buff = 1,
        Breakthrough = 2
    }
}