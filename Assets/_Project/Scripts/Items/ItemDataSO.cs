// [NEW] ItemDataSO.cs

using UnityEngine;

namespace GiangHoKy.Items
{
    // Dữ liệu cấu hình chung của mọi vật phẩm.
    public abstract class ItemDataSO : ScriptableObject
    {
        // ==============================
        // ITEM INFORMATION
        // ==============================

        [Header("Thông tin vật phẩm")]

        [SerializeField]
        [Tooltip("ID cố định dùng để nhận diện và lưu vật phẩm.")]
        private string itemId;

        [SerializeField]
        private string itemName;

        [SerializeField]
        [TextArea(3, 6)]
        private string description;

        [SerializeField]
        private Sprite icon;

        [SerializeField]
        private ItemRarity rarity = ItemRarity.Common;

        // ==============================
        // INVENTORY SETTINGS
        // ==============================

        [Header("Cấu hình túi đồ")]

        [SerializeField]
        [Min(1)]
        private int maxStack = 99;

        // ==============================
        // TRADING SETTINGS
        // ==============================

        [Header("Cấu hình giao dịch")]

        [SerializeField]
        private bool canBuy = true;

        [SerializeField]
        [Min(0)]
        private int buyPrice;

        [SerializeField]
        private bool canSell = true;

        [SerializeField]
        [Min(0)]
        private int sellPrice;

        // ==============================
        // PUBLIC PROPERTIES
        // ==============================

        // ID cố định của loại vật phẩm.
        public string ItemId => itemId;

        public string ItemName => itemName;

        public string Description => description;

        public Sprite Icon => icon;

        public ItemRarity Rarity => rarity;

        // Loại vật phẩm do class con quyết định.
        public abstract ItemType Type { get; }

        // Số lượng tối đa trong một ô Inventory.
        public virtual int MaxStack =>
            Mathf.Max(1, maxStack);

        // Kiểm tra vật phẩm có thể xếp chồng.
        public bool IsStackable => MaxStack > 1;

        // Quyền giao dịch.
        public bool CanBuy => canBuy;

        public bool CanSell => canSell;

        // Giá giao dịch tính bằng Ngân lượng.
        public int BuyPrice => Mathf.Max(0, buyPrice);

        public int SellPrice => Mathf.Max(0, sellPrice);

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra cấu hình cơ bản của vật phẩm.
        public virtual bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(itemName))
            {
                return false;
            }

            if (maxStack < 1)
            {
                return false;
            }

            if (buyPrice < 0 || sellPrice < 0)
            {
                return false;
            }

            // Ngăn mua rồi bán lại để tạo lợi nhuận trực tiếp.
            if (canBuy &&
                canSell &&
                sellPrice > buyPrice)
            {
                return false;
            }

            return true;
        }

        // Chuẩn hóa dữ liệu khi chỉnh trong Inspector.
        protected virtual void OnValidate()
        {
            if (itemId != null)
            {
                itemId = itemId.Trim();
            }

            if (itemName != null)
            {
                itemName = itemName.Trim();
            }

            maxStack = Mathf.Max(1, maxStack);

            buyPrice = Mathf.Max(0, buyPrice);

            sellPrice = Mathf.Max(0, sellPrice);
        }
    }
}