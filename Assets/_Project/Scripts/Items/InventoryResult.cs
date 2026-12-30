// [NEW] InventoryResult.cs

namespace GiangHoKy.Items
{
    // Kết quả thực hiện một thao tác trong Inventory.
    public enum InventoryResult
    {
        // Thao tác thành công.
        Success = 0,

        // Dữ liệu vật phẩm không hợp lệ.
        InvalidItem = 1,

        // Số lượng yêu cầu không hợp lệ.
        InvalidQuantity = 2,

        // Loại vật phẩm không phù hợp với thao tác.
        InvalidItemType = 3,

        // Hành trang không đủ sức chứa.
        InventoryFull = 4,

        // Không tìm thấy vật phẩm trong hành trang.
        ItemNotFound = 5,

        // Số lượng vật phẩm hiện có không đủ.
        NotEnoughQuantity = 6,

        // Trang bị có InstanceId đã tồn tại.
        DuplicateEquipment = 7
    }
}