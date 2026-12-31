// [NEW] InventorySlotUI.cs

using System;
using System.Text;
using GiangHoKy.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GiangHoKy.UI.Inventory
{
    // Hiển thị một ô hành trang hoặc trang bị.
    public sealed class InventorySlotUI : MonoBehaviour
    {
        // ==============================
        // REFERENCES
        // ==============================

        [Header("Slot")]
        [SerializeField] private Button slotButton;
        [SerializeField] private Image slotBorder;
        [SerializeField] private Image itemIcon;

        [Header("Text")]
        [SerializeField] private TMP_Text placeholderText;
        [SerializeField] private TMP_Text quantityText;
        [SerializeField] private TMP_Text enhancementText;

        [Header("Selection")]
        [SerializeField] private GameObject selectionFrame;

        [Header("Placeholder")]
        [SerializeField] private Sprite placeholderSprite;

        // ==============================
        // COLORS
        // ==============================

        [Header("Rarity Colors")]
        [SerializeField]
        private Color commonColor =
            new Color32(243, 231, 208, 255);

        [SerializeField]
        private Color rareColor =
            new Color32(120, 191, 255, 255);

        [SerializeField]
        private Color epicColor =
            new Color32(203, 166, 255, 255);

        // ==============================
        // RUNTIME
        // ==============================

        private Color emptyBorderColor;
        private bool initialized;

        public ItemDataSO Data { get; private set; }

        public EquipmentInstance Equipment { get; private set; }

        public int Quantity { get; private set; }

        public bool IsEmpty => Data == null;

        public bool IsSelected { get; private set; }

        // Thông báo ô vừa được người chơi chọn.
        public event Action<InventorySlotUI> OnClicked;

        // ==============================
        // LIFECYCLE
        // ==============================

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            Initialize();

            slotButton.onClick.AddListener(HandleClick);
        }

        private void OnDisable()
        {
            slotButton.onClick.RemoveListener(HandleClick);
        }

        // Lưu màu viền riêng của từng prefab instance.
        private void Initialize()
        {
            if (initialized)
            {
                return;
            }

            emptyBorderColor = slotBorder.color;

            initialized = true;

            Clear();
        }

        // ==============================
        // BIND DATA
        // ==============================

        // Hiển thị vật phẩm trong hành trang.
        public void Bind(InventorySlot slot)
        {
            if (slot == null)
            {
                Clear();
                return;
            }

            Display(
                slot.Data,
                slot.Quantity,
                slot.Equipment
            );
        }

        // Hiển thị trang bị đang mặc.
        public void BindEquipment(
            EquipmentInstance equipment)
        {
            if (equipment == null)
            {
                Clear();
                return;
            }

            Display(
                equipment.Data,
                1,
                equipment
            );
        }

        // Cập nhật toàn bộ nội dung của ô.
        private void Display(
            ItemDataSO data,
            int quantity,
            EquipmentInstance equipment)
        {
            Initialize();

            if (data == null || quantity <= 0)
            {
                Clear();
                return;
            }

            Data = data;
            Quantity = quantity;
            Equipment = equipment;

            Color rarityColor = GetRarityColor(data.Rarity);

            slotBorder.color = rarityColor;

            UpdateIcon(data, rarityColor);
            UpdateQuantity();
            UpdateEnhancement();

            slotButton.interactable = true;

            SetSelected(false);
        }

        // ==============================
        // DISPLAY
        // ==============================

        // Hiển thị icon thật hoặc placeholder có chữ.
        private void UpdateIcon(
            ItemDataSO data,
            Color rarityColor)
        {
            bool usePlaceholder =
                data.Icon == null ||
                data.Icon == placeholderSprite;

            itemIcon.sprite = usePlaceholder
                ? placeholderSprite
                : data.Icon;

            itemIcon.color = usePlaceholder
                ? rarityColor
                : Color.white;

            itemIcon.gameObject.SetActive(true);

            placeholderText.text = usePlaceholder
                ? GetInitials(data.ItemName)
                : string.Empty;

            placeholderText.gameObject.SetActive(
                usePlaceholder
            );
        }

        // Chỉ hiển thị số lượng khi stack lớn hơn 1.
        private void UpdateQuantity()
        {
            bool showQuantity =
                Equipment == null && Quantity > 1;

            quantityText.text = showQuantity
                ? Quantity.ToString()
                : string.Empty;

            quantityText.gameObject.SetActive(showQuantity);
        }

        // Trang bị +0 không cần hiển thị cấp.
        private void UpdateEnhancement()
        {
            bool showLevel =
                Equipment != null &&
                Equipment.EnhancementLevel > 0;

            enhancementText.text = showLevel
                ? $"+{Equipment.EnhancementLevel}"
                : string.Empty;

            enhancementText.gameObject.SetActive(showLevel);
        }

        // Xóa dữ liệu và trả ô về trạng thái trống.
        public void Clear()
        {
            if (!initialized)
            {
                Initialize();
                return;
            }

            Data = null;
            Equipment = null;
            Quantity = 0;

            slotBorder.color = emptyBorderColor;

            itemIcon.sprite = null;
            itemIcon.color = Color.white;
            itemIcon.gameObject.SetActive(false);

            placeholderText.text = string.Empty;
            quantityText.text = string.Empty;
            enhancementText.text = string.Empty;

            placeholderText.gameObject.SetActive(false);
            quantityText.gameObject.SetActive(false);
            enhancementText.gameObject.SetActive(false);

            slotButton.interactable = false;

            SetSelected(false);
        }

        // Bật hoặc tắt viền chọn.
        public void SetSelected(bool selected)
        {
            IsSelected = selected && !IsEmpty;

            selectionFrame.SetActive(IsSelected);
        }

        // ==============================
        // INPUT
        // ==============================

        private void HandleClick()
        {
            if (IsEmpty || !isActiveAndEnabled)
            {
                return;
            }

            OnClicked?.Invoke(this);
        }

        // ==============================
        // HELPERS
        // ==============================

        // Lấy màu theo phẩm chất vật phẩm.
        private Color GetRarityColor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare:
                    return rareColor;

                case ItemRarity.Epic:
                    return epicColor;

                default:
                    return commonColor;
            }
        }

        // Tạo tối đa ba chữ cái đầu từ tên vật phẩm.
        private static string GetInitials(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                return "?";
            }

            string[] words = itemName.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            StringBuilder result = new StringBuilder(3);

            for (int i = 0; i < words.Length && i < 3; i++)
            {
                result.Append(
                    char.ToUpperInvariant(words[i][0])
                );
            }

            return result.ToString();
        }

#if UNITY_EDITOR

        // ==============================
        // EDITOR TESTS
        // ==============================

        private const string ItemFolder =
            "Assets/_Project/Data/Items/";

        private int testClickCount;

        private bool CanRunTest()
        {
            if (Application.isPlaying)
            {
                return true;
            }

            Debug.LogWarning("Hãy vào Play Mode.", this);

            return false;
        }

        [ContextMenu("Test/01 - Empty Slot")]
        private void TestEmpty()
        {
            if (!CanRunTest())
            {
                return;
            }

            Clear();
        }

        [ContextMenu("Test/02 - Material x99")]
        private void TestMaterial()
        {
            if (!CanRunTest())
            {
                return;
            }

            TestStack(
                "Materials/Item_LinhThao",
                99
            );
        }

        [ContextMenu("Test/03 - Consumable x1")]
        private void TestConsumable()
        {
            if (!CanRunTest())
            {
                return;
            }

            TestStack(
                "Consumables/Item_HoiHuyetDan",
                1
            );
        }

        [ContextMenu("Test/04 - Common Weapon +0")]
        private void TestCommonWeapon()
        {
            if (!CanRunTest())
            {
                return;
            }

            TestGear("Item_ThanhPhongKiem", 0, false);
        }

        [ContextMenu("Test/05 - Rare Armor +3")]
        private void TestRareArmor()
        {
            if (!CanRunTest())
            {
                return;
            }

            TestGear("Item_HuyenThietGiap", 3, false);
        }

        [ContextMenu("Test/06 - Epic Accessory +5")]
        private void TestEpicAccessory()
        {
            if (!CanRunTest())
            {
                return;
            }

            TestGear("Item_ThienLinhChau", 5, true);
        }

        [ContextMenu("Test/07 - Toggle Selection")]
        private void TestSelection()
        {
            if (!CanRunTest())
            {
                return;
            }

            SetSelected(!IsSelected);
        }

        [ContextMenu("Test/08 - Enable Click Test")]
        private void TestEnableClick()
        {
            if (!CanRunTest())
            {
                return;
            }

            testClickCount = 0;

            OnClicked -= HandleTestClick;
            OnClicked += HandleTestClick;

            Debug.Log("[InventorySlotUI] Click test enabled.", this);
        }

        [ContextMenu("Test/09 - Disable Click Test")]
        private void TestDisableClick()
        {
            if (!CanRunTest())
            {
                return;
            }

            OnClicked -= HandleTestClick;

            Debug.Log("[InventorySlotUI] Click test disabled.", this);
        }

        private void HandleTestClick(InventorySlotUI slot)
        {
            testClickCount++;

            slot.SetSelected(!slot.IsSelected);

            Debug.Log(
                $"[InventorySlotUI] Click #{testClickCount}" +
                $" | {slot.Data.ItemName}" +
                $" | Selected: {slot.IsSelected}",
                this
            );
        }

        // Tạo stack kiểm thử, không thay đổi túi người chơi.
        private void TestStack(string path, int quantity)
        {
            ItemDataSO data =
                AssetDatabase.LoadAssetAtPath<ItemDataSO>(
                    ItemFolder + path + ".asset"
                );

            InventoryResult result =
                InventorySlot.TryCreateItem(
                    data,
                    quantity,
                    out InventorySlot slot
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không tạo được stack: {result}",
                    this
                );

                return;
            }

            Bind(slot);
        }

        // Tạo trang bị kiểm thử với cấp cường hóa xác định.
        private void TestGear(
            string assetName,
            int level,
            bool equipped)
        {
            EquipmentDataSO data =
                AssetDatabase.LoadAssetAtPath<EquipmentDataSO>(
                    ItemFolder +
                    "Equipment/" +
                    assetName +
                    ".asset"
                );

            if (!EquipmentInstance.TryRestore(
                    data,
                    Guid.NewGuid().ToString("N"),
                    level,
                    out EquipmentInstance equipment))
            {
                Debug.LogError(
                    $"Không tạo được trang bị: {assetName}",
                    this
                );

                return;
            }

            if (equipped)
            {
                BindEquipment(equipment);
                return;
            }

            InventoryResult result =
                InventorySlot.TryCreateEquipment(
                    equipment,
                    out InventorySlot slot
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không tạo được ô trang bị: {result}",
                    this
                );

                return;
            }

            Bind(slot);
        }

#endif
    }
}