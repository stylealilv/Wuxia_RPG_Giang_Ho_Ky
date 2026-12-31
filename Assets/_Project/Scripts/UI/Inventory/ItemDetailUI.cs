// [NEW] ItemDetailUI.cs

using System;
using System.Collections.Generic;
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
    // Hiển thị thông tin và hành động của vật phẩm đang chọn.
    [DisallowMultipleComponent]
    public sealed class ItemDetailUI : MonoBehaviour
    {
        // ==============================
        // REFERENCES
        // ==============================

        [Header("States")]
        [SerializeField] private GameObject emptyState;
        [SerializeField] private GameObject detailContent;

        [Header("Icon")]
        [SerializeField] private Image iconFrame;
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text placeholderText;
        [SerializeField] private Sprite placeholderSprite;

        [Header("Item Information")]
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text itemTypeText;
        [SerializeField] private TMP_Text itemMetaText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text effectText;

        [Header("Action")]
        [SerializeField] private TMP_Text actionHintText;
        [SerializeField] private Button actionButton;
        [SerializeField] private TMP_Text actionButtonText;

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

        public ItemDataSO Data { get; private set; }

        public EquipmentInstance Equipment { get; private set; }

        public int Quantity { get; private set; }

        public bool IsEquipped { get; private set; }

        public bool HasItem => Data != null;

        // Controller quyết định hành động thực tế.
        public event Action OnActionRequested;

        // ==============================
        // LIFECYCLE
        // ==============================

        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            Clear();
        }

        private void OnEnable()
        {
            actionButton.onClick.AddListener(
                HandleActionClicked
            );
        }

        private void OnDisable()
        {
            if (actionButton != null)
            {
                actionButton.onClick.RemoveListener(
                    HandleActionClicked
                );
            }

#if UNITY_EDITOR
            OnActionRequested -= HandleTestAction;
#endif
        }

        // ==============================
        // SHOW ITEM
        // ==============================

        // Hiển thị dữ liệu từ một ô giao diện.
        public void Show(
            InventorySlotUI slot,
            bool isEquipped,
            bool canAct,
            string hint)
        {
            if (slot == null || slot.IsEmpty)
            {
                Clear();
                return;
            }

            Display(
                slot.Data,
                slot.Quantity,
                slot.Equipment,
                isEquipped,
                canAct,
                hint
            );
        }

        // Cập nhật toàn bộ panel chi tiết.
        private void Display(
            ItemDataSO data,
            int quantity,
            EquipmentInstance equipment,
            bool isEquipped,
            bool canAct,
            string hint)
        {
            if (data == null || quantity <= 0)
            {
                Clear();
                return;
            }

            Data = data;
            Quantity = quantity;
            Equipment = equipment;
            IsEquipped = isEquipped && equipment != null;

            emptyState.SetActive(false);
            detailContent.SetActive(true);

            Color rarityColor = GetRarityColor(data.Rarity);

            UpdateIcon(rarityColor);

            itemNameText.text = data.ItemName;
            itemNameText.color = rarityColor;

            itemTypeText.text =
                $"{GetRarityName(data.Rarity)} · {GetTypeName(data)}";

            itemTypeText.color = rarityColor;

            itemMetaText.text = equipment != null
                ? $"Cường hóa +{equipment.EnhancementLevel}"
                : $"Số lượng: {quantity}";

            descriptionText.text = data.Description;

            effectText.text = GetEffectText(data);

            SetActionState(canAct, hint);
        }

        // Trả về trạng thái chưa chọn vật phẩm.
        public void Clear()
        {
            Data = null;
            Equipment = null;
            Quantity = 0;
            IsEquipped = false;

            actionButton.interactable = false;
            actionButton.gameObject.SetActive(false);

            itemIcon.sprite = null;
            placeholderText.text = string.Empty;

            itemNameText.text = string.Empty;
            itemTypeText.text = string.Empty;
            itemMetaText.text = string.Empty;
            descriptionText.text = string.Empty;
            effectText.text = string.Empty;
            actionHintText.text = string.Empty;
            actionButtonText.text = string.Empty;

            detailContent.SetActive(false);
            emptyState.SetActive(true);
        }

        // ==============================
        // ICON
        // ==============================

        private void UpdateIcon(Color rarityColor)
        {
            bool usePlaceholder =
                Data.Icon == null ||
                Data.Icon == placeholderSprite;

            iconFrame.color = rarityColor;

            itemIcon.sprite = usePlaceholder
                ? placeholderSprite
                : Data.Icon;

            itemIcon.color = usePlaceholder
                ? rarityColor
                : Color.white;

            placeholderText.text = usePlaceholder
                ? GetInitials(Data.ItemName)
                : string.Empty;

            placeholderText.gameObject.SetActive(
                usePlaceholder
            );
        }

        // ==============================
        // ACTION
        // ==============================

        // Cập nhật trạng thái hành động từ controller.
        public void SetActionState(
            bool canAct,
            string hint)
        {
            if (!HasItem)
            {
                actionButton.interactable = false;
                actionButton.gameObject.SetActive(false);
                return;
            }

            bool showButton = true;

            if (Data is EquipmentDataSO)
            {
                actionButtonText.text = IsEquipped
                    ? "Tháo"
                    : "Trang bị";

                if (Equipment == null)
                {
                    canAct = false;
                    hint = "Dữ liệu trang bị không hợp lệ.";
                }
            }
            else if (Data is ConsumableDataSO consumable)
            {
                actionButtonText.text = "Sử dụng";

                if (consumable.ConsumableType ==
                    ConsumableType.Breakthrough)
                {
                    canAct = false;
                    hint = "Sử dụng tại chức năng đột phá.";
                }
            }
            else
            {
                showButton = false;
                canAct = false;

                actionButtonText.text = string.Empty;
            }

            actionHintText.text = hint ?? string.Empty;

            actionHintText.color = showButton && !canAct
                ? new Color32(230, 143, 123, 255)
                : new Color32(196, 177, 141, 255);

            actionButton.gameObject.SetActive(showButton);

            actionButton.interactable = showButton && canAct;
        }

        private void HandleActionClicked()
        {
            if (!HasItem ||
                !actionButton.interactable ||
                !actionButton.gameObject.activeInHierarchy)
            {
                return;
            }

            OnActionRequested?.Invoke();
        }

        // ==============================
        // ITEM INFORMATION
        // ==============================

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

        private static string GetRarityName(
            ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare:
                    return "Hiếm";

                case ItemRarity.Epic:
                    return "Quý";

                default:
                    return "Thường";
            }
        }

        private static string GetTypeName(ItemDataSO data)
        {
            if (data is EquipmentDataSO equipment)
            {
                switch (equipment.EquipmentSlot)
                {
                    case EquipmentSlot.Weapon:
                        return "Vũ khí";

                    case EquipmentSlot.Armor:
                        return "Áo giáp";

                    case EquipmentSlot.Accessory:
                        return "Phụ kiện";
                }
            }

            if (data is ConsumableDataSO)
            {
                return "Đan dược";
            }

            return "Nguyên liệu";
        }

        // Chọn nội dung hiệu ứng theo loại vật phẩm.
        private static string GetEffectText(ItemDataSO data)
        {
            if (data is EquipmentDataSO equipment)
            {
                return GetEquipmentEffects(equipment);
            }

            if (data is ConsumableDataSO consumable)
            {
                return GetConsumableEffects(consumable);
            }

            return "Nguyên liệu chế tác.";
        }

        // Hiển thị tối đa bốn chỉ số theo hai cột.
        private static string GetEquipmentEffects(
            EquipmentDataSO data)
        {
            List<string> effects = new List<string>(4);

            if (data.MaxHPBonus > 0)
            {
                effects.Add($"Sinh lực +{data.MaxHPBonus}");
            }

            if (data.MaxMPBonus > 0)
            {
                effects.Add($"Nội lực +{data.MaxMPBonus}");
            }

            if (data.AttackBonus > 0)
            {
                effects.Add($"Công kích +{data.AttackBonus}");
            }

            if (data.DefenseBonus > 0)
            {
                effects.Add($"Phòng ngự +{data.DefenseBonus}");
            }

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < effects.Count; i++)
            {
                if (i > 0)
                {
                    result.Append(
                        i % 2 == 0 ? "\n" : "<pos=52%>"
                    );
                }

                result.Append(effects[i]);
            }

            return result.ToString();
        }

        // Đọc công dụng trực tiếp từ cấu hình đan dược.
        private static string GetConsumableEffects(
            ConsumableDataSO data)
        {
            if (data.ConsumableType ==
                ConsumableType.Breakthrough)
            {
                return "Hỗ trợ đột phá cảnh giới.";
            }

            List<string> effects = new List<string>(2);

            if (data.HPRecoveryPercent > 0)
            {
                effects.Add(
                    $"Hồi {data.HPRecoveryPercent}% sinh lực tối đa."
                );
            }

            if (data.MPRecoveryPercent > 0)
            {
                effects.Add(
                    $"Hồi {data.MPRecoveryPercent}% nội lực tối đa."
                );
            }

            if (data.AttackBuffPercent > 0)
            {
                effects.Add(
                    $"Tăng {data.AttackBuffPercent}% công kích."
                );
            }

            if (data.DefenseBuffPercent > 0)
            {
                effects.Add(
                    $"Tăng {data.DefenseBuffPercent}% phòng ngự."
                );
            }

            return string.Join("\n", effects);
        }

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

        // ==============================
        // VALIDATION
        // ==============================

        private bool ValidateReferences()
        {
            if (emptyState == null ||
                detailContent == null ||
                iconFrame == null ||
                itemIcon == null ||
                placeholderText == null ||
                placeholderSprite == null ||
                itemNameText == null ||
                itemTypeText == null ||
                itemMetaText == null ||
                descriptionText == null ||
                effectText == null ||
                actionHintText == null ||
                actionButton == null ||
                actionButtonText == null)
            {
                Debug.LogError(
                    "[ItemDetailUI] Thiếu reference trong Inspector.",
                    this
                );

                return false;
            }

            return true;
        }

#if UNITY_EDITOR

        // ==============================
        // EDITOR TESTS
        // ==============================

        private const string ItemFolder =
            "Assets/_Project/Data/Items/";

        private static readonly string[] TestItems =
        {
            "Materials/Item_LinhThao",
            "Materials/Item_LinhHoa",
            "Materials/Item_HuyenThiet",
            "Materials/Item_TinhThach",
            "Materials/Item_YeuDan",

            "Consumables/Item_HoiHuyetDan",
            "Consumables/Item_HoiLinhDan",
            "Consumables/Item_CuongLucDan",
            "Consumables/Item_HoTheDan",
            "Consumables/Item_PhaCanhDan",

            "Equipment/Item_ThanhPhongKiem",
            "Equipment/Item_XichDiemKiem",
            "Equipment/Item_BoY",
            "Equipment/Item_HuyenThietGiap",
            "Equipment/Item_ThanhNgocBoi",
            "Equipment/Item_ThienLinhChau"
        };

        private int testIndex = -1;
        private int testActionCount;

        private bool CanRunTest()
        {
            if (Application.isPlaying &&
                isActiveAndEnabled &&
                ValidateReferences())
            {
                return true;
            }

            Debug.LogWarning(
                "Hãy bật Play Mode và ItemDetailPanel.",
                this
            );

            return false;
        }

        [ContextMenu("Test/01 - Empty State")]
        private void TestEmpty()
        {
            if (!CanRunTest())
            {
                return;
            }

            testIndex = -1;

            Clear();
        }

        [ContextMenu("Test/02 - Next Item")]
        private void TestNextItem()
        {
            if (!CanRunTest())
            {
                return;
            }

            testIndex = (testIndex + 1) % TestItems.Length;

            PreviewItem(testIndex);
        }

        [ContextMenu("Test/03 - Material")]
        private void TestMaterial()
        {
            if (CanRunTest())
            {
                PreviewItem(0);
            }
        }

        [ContextMenu("Test/04 - Recovery Consumable")]
        private void TestRecovery()
        {
            if (CanRunTest())
            {
                PreviewItem(5);
            }
        }

        [ContextMenu("Test/05 - Buff Consumable")]
        private void TestBuff()
        {
            if (CanRunTest())
            {
                PreviewItem(7);
            }
        }

        [ContextMenu("Test/06 - Breakthrough")]
        private void TestBreakthrough()
        {
            if (CanRunTest())
            {
                PreviewItem(9);
            }
        }

        [ContextMenu("Test/07 - Equipment In Bag")]
        private void TestEquipmentInBag()
        {
            if (CanRunTest())
            {
                PreviewItem(15);
            }
        }

        [ContextMenu("Test/08 - Equipped Item")]
        private void TestEquippedItem()
        {
            if (CanRunTest())
            {
                PreviewItem(13, true);
            }
        }

        [ContextMenu("Test/09 - Locked Action")]
        private void TestLockedAction()
        {
            if (!CanRunTest())
            {
                return;
            }

            PreviewItem(13, true);

            SetActionState(
                false,
                "Hành trang đã đầy."
            );
        }

        [ContextMenu("Test/10 - Enable Action Test")]
        private void TestEnableAction()
        {
            if (!CanRunTest())
            {
                return;
            }

            testActionCount = 0;

            OnActionRequested -= HandleTestAction;
            OnActionRequested += HandleTestAction;

            Debug.Log(
                "[ItemDetailUI] Action test enabled.",
                this
            );
        }

        [ContextMenu("Test/11 - Disable Action Test")]
        private void TestDisableAction()
        {
            if (!CanRunTest())
            {
                return;
            }

            OnActionRequested -= HandleTestAction;

            Debug.Log(
                "[ItemDetailUI] Action test disabled.",
                this
            );
        }

        private void HandleTestAction()
        {
            testActionCount++;

            Debug.Log(
                $"[ItemDetailUI] Action #{testActionCount}" +
                $" | {Data.ItemName}" +
                $" | {actionButtonText.text}",
                this
            );
        }

        // Đọc asset thật và tạo dữ liệu xem thử độc lập.
        private void PreviewItem(
            int index,
            bool equipped = false)
        {
            testIndex = index;

            string path =
                ItemFolder + TestItems[index] + ".asset";

            ItemDataSO data =
                AssetDatabase.LoadAssetAtPath<ItemDataSO>(
                    path
                );

            if (data == null || !data.IsValid())
            {
                Debug.LogError(
                    $"Asset không hợp lệ: {path}",
                    this
                );

                return;
            }

            EquipmentInstance gear = null;

            int quantity = 12;
            bool canAct = false;

            string hint =
                "Nguyên liệu dùng cho các hoạt động chế tác.";

            if (data is EquipmentDataSO equipmentData)
            {
                int level = equipped ? 3 : 5;

                if (!EquipmentInstance.TryRestore(
                        equipmentData,
                        Guid.NewGuid().ToString("N"),
                        level,
                        out gear))
                {
                    Debug.LogError(
                        $"Không tạo được trang bị: {data.name}",
                        this
                    );

                    return;
                }

                quantity = 1;
                canAct = true;

                hint = equipped
                    ? "Trang bị đang được sử dụng."
                    : "Có thể trang bị.";
            }
            else if (data is ConsumableDataSO consumable)
            {
                quantity = 5;

                canAct = consumable.CanUseOutsideCombat;

                hint = canAct
                    ? "Có thể sử dụng."
                    : "Không thể sử dụng trực tiếp.";
            }

            Display(
                data,
                quantity,
                gear,
                equipped,
                canAct,
                hint
            );

            Debug.Log(
                $"[ItemDetailUI] Preview {index + 1}/16" +
                $" | {data.ItemName}",
                this
            );
        }

#endif
    }
}