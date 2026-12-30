// [NEW] MaterialDataSO.cs

using UnityEngine;

namespace GiangHoKy.Items
{
    // Dữ liệu cấu hình nguyên liệu chế tạo và cường hóa.
    [CreateAssetMenu(
        fileName = "NewMaterialData",
        menuName = "Giang Ho Ky/Items/Material Data")]
    public class MaterialDataSO : ItemDataSO
    {
        // Nguyên liệu luôn thuộc nhóm Material.
        public override ItemType Type => ItemType.Material;
    }
}