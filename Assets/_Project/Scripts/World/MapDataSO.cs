// [NEW] MapDataSO.cs

using UnityEngine;

namespace GiangHoKy.World
{
    // Phân loại chức năng của khu vực.
    public enum MapType
    {
        Tutorial = 0,
        Hub = 1,
        Exploration = 2,
        Boss = 3
    }

    [CreateAssetMenu(
        fileName = "NewMapData",
        menuName = "Giang Ho Ky/World/Map Data")]
    public sealed class MapDataSO : ScriptableObject
    {
        [Header("Thông tin khu vực")]

        [SerializeField]
        [Tooltip("ID ổn định dùng cho lưu và khôi phục dữ liệu.")]
        private string mapId;

        [SerializeField]
        private string mapName;

        [SerializeField]
        [TextArea(3, 5)]
        private string description;

        [SerializeField]
        private MapType mapType;

        [Header("Hình ảnh")]

        [SerializeField]
        [Tooltip("Có thể để trống trong giai đoạn placeholder.")]
        private Sprite background;

        [SerializeField]
        private Color backgroundColor =
            new Color32(35, 45, 50, 255);

        public string MapId => mapId;

        public string MapName => mapName;

        public string Description => description;

        public MapType Type => mapType;

        public Sprite Background => background;

        public Color BackgroundColor => backgroundColor;

        public bool HasBackground => background != null;

        // Kiểm tra dữ liệu cơ bản của khu vực.
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(mapId) ||
                string.IsNullOrWhiteSpace(mapName) ||
                string.IsNullOrWhiteSpace(description))
            {
                return false;
            }

            if (!IsValidId(mapId))
            {
                return false;
            }

            if (!System.Enum.IsDefined(typeof(MapType), mapType))
            {
                return false;
            }

            return backgroundColor.a > 0f;
        }

        // ID chỉ sử dụng chữ thường, số và dấu gạch dưới.
        private static bool IsValidId(string id)
        {
            if (!id.StartsWith(
                    "map_",
                    System.StringComparison.Ordinal) ||
                id.Length <= 4)
            {
                return false;
            }

            foreach (char character in id)
            {
                bool isLetter =
                    character >= 'a' && character <= 'z';

                bool isNumber =
                    character >= '0' && character <= '9';

                if (!isLetter &&
                    !isNumber &&
                    character != '_')
                {
                    return false;
                }
            }

            return true;
        }

        // Kiểm tra trực tiếp từ Inspector.
        [ContextMenu("Validate Map Data")]
        private void ValidateMapData()
        {
            if (!IsValid())
            {
                Debug.LogError(
                    $"[FAIL] Map Data không hợp lệ: {name}",
                    this
                );

                return;
            }

            Debug.Log(
                $"[PASS] {MapName} | ID: {MapId} | " +
                $"Type: {Type} | Background: {HasBackground}",
                this
            );
        }
    }
}