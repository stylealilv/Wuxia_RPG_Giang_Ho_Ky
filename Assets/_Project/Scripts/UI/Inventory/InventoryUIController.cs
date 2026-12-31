// [NEW] InventoryUIController.cs

using GiangHoKy.Character;
using GiangHoKy.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using System;
using UnityEditor;
#endif

namespace GiangHoKy.UI.Inventory
{
    // Điều phối giao diện hành trang và trang bị.
    [DisallowMultipleComponent]
    public sealed class InventoryUIController : MonoBehaviour
    {
        // ==============================
        // REFERENCES
        // ==============================

        [Header("Player")]
        [SerializeField] private PlayerSession playerSession;

        [Header("Main Views")]
        [SerializeField] private InventoryCharacterUI characterUI;
        [SerializeField] private ItemDetailUI itemDetailUI;

        [Header("Inventory")]
        [SerializeField] private Transform inventoryGrid;
        [SerializeField] private TMP_Text capacityText;

        [Header("Footer")]
        [SerializeField] private TMP_Text silverText;
        [SerializeField] private TMP_Text orbText;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Window")]
        [SerializeField] private Button closeButton;

        // ==============================
        // FEEDBACK COLORS
        // ==============================

        [Header("Feedback Colors")]
        [SerializeField]
        private Color normalColor =
            new Color32(196, 177, 141, 255);

        [SerializeField]
        private Color successColor =
            new Color32(145, 211, 155, 255);

        [SerializeField]
        private Color errorColor =
            new Color32(230, 143, 123, 255);

        // ==============================
        // RUNTIME
        // ==============================

        private PlayerRuntime player;

        private InventorySlotUI[] bagSlots;

        private InventorySlotUI selectedSlot;

        private bool selectedEquipped;
        private bool isBound;

        public bool IsOpen => gameObject.activeInHierarchy;

        // ==============================
        // LIFECYCLE
        // ==============================

        private void OnEnable()
        {
            if (!ValidateReferences())
            {
                return;
            }

            if (!playerSession.Initialize())
            {
                return;
            }

            player = playerSession.Player;

            if (!InitializeSlots())
            {
                player = null;
                return;
            }

            Bind();

            RefreshAll();
        }

        private void OnDisable()
        {
            Unbind();

            selectedSlot = null;
            selectedEquipped = false;

            player = null;
        }

        // ==============================
        // INITIALIZATION
        // ==============================

        // Lấy các ô theo thứ tự Hierarchy.
        private bool InitializeSlots()
        {
            int capacity = player.Inventory.Capacity;

            if (inventoryGrid.childCount != capacity)
            {
                Debug.LogError(
                    $"[InventoryUIController] Cần {capacity} ô, " +
                    $"hiện có {inventoryGrid.childCount} ô.",
                    this
                );

                return false;
            }

            if (bagSlots == null ||
                bagSlots.Length != capacity)
            {
                bagSlots = new InventorySlotUI[capacity];
            }

            for (int i = 0; i < capacity; i++)
            {
                InventorySlotUI slot =
                    inventoryGrid.GetChild(i)
                        .GetComponent<InventorySlotUI>();

                if (slot == null)
                {
                    Debug.LogError(
                        $"[InventoryUIController] Ô {i + 1} " +
                        "thiếu InventorySlotUI.",
                        this
                    );

                    return false;
                }

                bagSlots[i] = slot;
            }

            return true;
        }

        // ==============================
        // BIND AND UNBIND
        // ==============================

        private void Bind()
        {
            if (isBound)
            {
                return;
            }

            player.Inventory.OnInventoryChanged +=
                HandleInventoryChanged;

            player.Wallet.OnBalanceChanged +=
                HandleBalanceChanged;

            foreach (InventorySlotUI slot in bagSlots)
            {
                slot.OnClicked += HandleBagSlotClicked;
            }

            characterUI.WeaponSlot.OnClicked +=
                HandleEquippedSlotClicked;

            characterUI.ArmorSlot.OnClicked +=
                HandleEquippedSlotClicked;

            characterUI.AccessorySlot.OnClicked +=
                HandleEquippedSlotClicked;

            itemDetailUI.OnActionRequested +=
                HandleActionRequested;

            closeButton.onClick.AddListener(Close);

            isBound = true;
        }

        private void Unbind()
        {
            if (!isBound)
            {
                return;
            }

            player.Inventory.OnInventoryChanged -=
                HandleInventoryChanged;

            player.Wallet.OnBalanceChanged -=
                HandleBalanceChanged;

            foreach (InventorySlotUI slot in bagSlots)
            {
                slot.OnClicked -= HandleBagSlotClicked;
            }

            characterUI.WeaponSlot.OnClicked -=
                HandleEquippedSlotClicked;

            characterUI.ArmorSlot.OnClicked -=
                HandleEquippedSlotClicked;

            characterUI.AccessorySlot.OnClicked -=
                HandleEquippedSlotClicked;

            itemDetailUI.OnActionRequested -=
                HandleActionRequested;

            closeButton.onClick.RemoveListener(Close);

            isBound = false;
        }

        // ==============================
        // WINDOW
        // ==============================

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        // ==============================
        // REFRESH
        // ==============================

        // Đồng bộ dữ liệu khi mở cửa sổ.
        public void RefreshAll()
        {
            if (!isBound)
            {
                return;
            }

            RefreshInventory();

            HandleBalanceChanged(
                player.Wallet.Silver,
                player.Wallet.Orb
            );

            ShowFeedback(
                "Chọn một vật phẩm để xem chi tiết.",
                normalColor
            );
        }

        // Cập nhật danh sách hành trang sau giao dịch.
        private void RefreshInventory()
        {
            ClearSelection();

            var slots = player.Inventory.Slots;

            for (int i = 0; i < bagSlots.Length; i++)
            {
                if (i < slots.Count)
                {
                    bagSlots[i].Bind(slots[i]);
                }
                else
                {
                    bagSlots[i].Clear();
                }
            }

            capacityText.text =
                $"{player.Inventory.UsedSlots}/" +
                $"{player.Inventory.Capacity}";
        }

        private void ClearSelection()
        {
            if (selectedSlot != null)
            {
                selectedSlot.SetSelected(false);
            }

            selectedSlot = null;
            selectedEquipped = false;

            characterUI.ClearSelection();

            itemDetailUI.Clear();
        }

        // ==============================
        // SLOT SELECTION
        // ==============================

        private void HandleBagSlotClicked(
            InventorySlotUI slot)
        {
            SelectSlot(slot, false);
        }

        private void HandleEquippedSlotClicked(
            InventorySlotUI slot)
        {
            SelectSlot(slot, true);
        }

        // Chỉ cho phép một ô được chọn tại một thời điểm.
        private void SelectSlot(
            InventorySlotUI slot,
            bool equipped)
        {
            if (!isBound || slot == null || slot.IsEmpty)
            {
                return;
            }

            if (selectedSlot != null)
            {
                selectedSlot.SetSelected(false);
            }

            selectedSlot = slot;
            selectedEquipped = equipped;

            selectedSlot.SetSelected(true);

            ShowSelectedItem();

            ShowFeedback(
                $"Đã chọn {slot.Data.ItemName}.",
                normalColor
            );
        }

        // ==============================
        // ITEM DETAILS
        // ==============================

        private void ShowSelectedItem()
        {
            if (selectedSlot == null ||
                selectedSlot.IsEmpty)
            {
                ClearSelection();
                return;
            }

            bool canAct = false;
            string hint;

            if (selectedSlot.Data is EquipmentDataSO)
            {
                if (selectedEquipped)
                {
                    canAct = !player.Inventory.IsFull;

                    hint = canAct
                        ? "Trang bị đang được sử dụng."
                        : "Hành trang đã đầy.";
                }
                else
                {
                    canAct = true;

                    bool replacing =
                        selectedSlot.Equipment != null &&
                        player.Equipment.HasEquipment(
                            selectedSlot.Equipment.EquipmentSlot
                        );

                    hint = replacing
                        ? "Sẽ thay thế trang bị đang mặc."
                        : "Có thể trang bị.";
                }
            }
            else if (selectedSlot.Data is ConsumableDataSO)
            {
                hint = "Chưa thể sử dụng đan dược tại đây.";
            }
            else
            {
                hint = "Nguyên liệu dùng cho các hoạt động chế tác.";
            }

            itemDetailUI.Show(
                selectedSlot,
                selectedEquipped,
                canAct,
                hint
            );
        }

        // ==============================
        // ACTIONS
        // ==============================

        // Chuyển yêu cầu tới hệ thống quản lý trang bị.
        private void HandleActionRequested()
        {
            if (!isBound ||
                selectedSlot == null ||
                selectedSlot.IsEmpty)
            {
                return;
            }

            EquipmentInstance equipment =
                selectedSlot.Equipment;

            if (equipment == null)
            {
                return;
            }

            // Lưu dữ liệu trước khi event làm mới giao diện.
            string itemName = equipment.Data.ItemName;
            bool unequip = selectedEquipped;

            InventoryResult result;

            if (unequip)
            {
                // Xác nhận đúng món đang mặc trước khi tháo.
                if (!ReferenceEquals(
                        player.Equipment.GetEquipped(
                            equipment.EquipmentSlot
                        ),
                        equipment))
                {
                    result = InventoryResult.ItemNotFound;
                }
                else
                {
                    result = player.Equipment.TryUnequip(
                        equipment.EquipmentSlot
                    );
                }
            }
            else
            {
                result = player.Equipment.TryEquip(
                    equipment.InstanceId
                );
            }

            if (result == InventoryResult.Success)
            {
                string message = unequip
                    ? $"Đã tháo {itemName}."
                    : $"Đã trang bị {itemName}.";

                ShowFeedback(message, successColor);

                return;
            }

            RefreshInventory();

            ShowFeedback(
                GetErrorMessage(result),
                errorColor
            );
        }

        // ==============================
        // EVENT HANDLERS
        // ==============================

        private void HandleInventoryChanged()
        {
            RefreshInventory();

            ShowFeedback(
                "Hành trang đã được cập nhật.",
                normalColor
            );
        }

        private void HandleBalanceChanged(
            int silver,
            int orb)
        {
            silverText.text = $"Ngân lượng: {silver:N0}";
            orbText.text = $"Linh Châu: {orb:N0}";
        }

        // ==============================
        // FEEDBACK
        // ==============================

        private void ShowFeedback(
            string message,
            Color color)
        {
            feedbackText.text = message;
            feedbackText.color = color;
        }

        private static string GetErrorMessage(
            InventoryResult result)
        {
            switch (result)
            {
                case InventoryResult.InventoryFull:
                    return "Hành trang đã đầy.";

                case InventoryResult.ItemNotFound:
                    return "Không tìm thấy vật phẩm.";

                case InventoryResult.DuplicateEquipment:
                    return "Trang bị này đã được sử dụng.";

                case InventoryResult.InvalidItem:
                    return "Dữ liệu vật phẩm không hợp lệ.";

                case InventoryResult.InvalidItemType:
                    return "Loại vật phẩm không phù hợp.";

                case InventoryResult.NotEnoughQuantity:
                    return "Không đủ số lượng vật phẩm.";

                default:
                    return "Không thể thực hiện thao tác.";
            }
        }

        // ==============================
        // VALIDATION
        // ==============================

        private bool ValidateReferences()
        {
            if (playerSession == null ||
                characterUI == null ||
                itemDetailUI == null ||
                inventoryGrid == null ||
                capacityText == null ||
                silverText == null ||
                orbText == null ||
                feedbackText == null ||
                closeButton == null)
            {
                Debug.LogError(
                    "[InventoryUIController] Thiếu reference " +
                    "trong Inspector.",
                    this
                );

                return false;
            }

            if (characterUI.WeaponSlot == null ||
                characterUI.ArmorSlot == null ||
                characterUI.AccessorySlot == null)
            {
                Debug.LogError(
                    "[InventoryUIController] Thiếu ô trang bị.",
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

        private bool CanRunTest()
        {
            if (Application.isPlaying &&
                isActiveAndEnabled &&
                isBound)
            {
                return true;
            }

            Debug.LogWarning(
                "Hãy bật Play Mode và InventoryPanel.",
                this
            );

            return false;
        }

        [ContextMenu("Test/01 - Add Sample Items")]
        private void TestAddSampleItems()
        {
            if (!CanRunTest())
            {
                return;
            }

            if (player.Inventory.UsedSlots != 0 ||
                player.Equipment.Weapon != null ||
                player.Equipment.Armor != null ||
                player.Equipment.Accessory != null)
            {
                Debug.LogWarning(
                    "Chỉ tạo dữ liệu mẫu khi túi và trang bị trống.",
                    this
                );

                return;
            }

            AddTestStack(
                "Materials/Item_LinhThao",
                12
            );

            AddTestStack(
                "Consumables/Item_HoiHuyetDan",
                5
            );

            AddTestEquipment("Item_ThanhPhongKiem", 0);
            AddTestEquipment("Item_XichDiemKiem", 3);
            AddTestEquipment("Item_HuyenThietGiap", 2);
            AddTestEquipment("Item_ThienLinhChau", 5);

            if (player.Inventory.UsedSlots == 6)
            {
                ShowFeedback(
                    "Đã thêm 6 ô vật phẩm kiểm thử.",
                    successColor
                );
            }
        }

        [ContextMenu("Test/02 - Add Test Currency")]
        private void TestAddCurrency()
        {
            if (!CanRunTest())
            {
                return;
            }

            if (!player.Wallet.TryAdd(500, 25))
            {
                Debug.LogError(
                    "Không thể thêm tiền kiểm thử.",
                    this
                );

                return;
            }

            ShowFeedback(
                "Đã nhận 500 Ngân lượng và 25 Linh Châu.",
                successColor
            );
        }

        [ContextMenu("Test/03 - Fill Inventory")]
        private void TestFillInventory()
        {
            if (!CanRunTest())
            {
                return;
            }

            if (player.Inventory.IsFull)
            {
                ShowFeedback(
                    "Hành trang đã đầy.",
                    normalColor
                );

                return;
            }

            ItemDataSO data = LoadTestItem(
                "Materials/Item_LinhHoa"
            );

            if (data == null)
            {
                return;
            }

            int quantity =
                player.Inventory.FreeSlots * data.MaxStack;

            InventoryResult result =
                player.Inventory.TryAddItem(
                    data,
                    quantity
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không thể làm đầy túi: {result}",
                    this
                );

                return;
            }

            ShowFeedback(
                "Đã thêm Linh Hoa để kiểm thử túi đầy.",
                successColor
            );
        }

        [ContextMenu("Test/04 - Remove One Test Stack")]
        private void TestRemoveOneStack()
        {
            if (!CanRunTest())
            {
                return;
            }

            ItemDataSO data = LoadTestItem(
                "Materials/Item_LinhHoa"
            );

            if (data == null)
            {
                return;
            }

            InventoryResult result =
                player.Inventory.TryRemoveItem(
                    data.ItemId,
                    data.MaxStack
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogWarning(
                    $"Không thể xóa stack kiểm thử: {result}",
                    this
                );

                return;
            }

            ShowFeedback(
                "Đã xóa một stack Linh Hoa.",
                successColor
            );
        }

        [ContextMenu("Test/05 - Refresh Inventory UI")]
        private void TestRefresh()
        {
            if (CanRunTest())
            {
                RefreshAll();
            }
        }

        // Đọc cấu hình từ asset thật.
        private ItemDataSO LoadTestItem(string path)
        {
            ItemDataSO data =
                AssetDatabase.LoadAssetAtPath<ItemDataSO>(
                    ItemFolder + path + ".asset"
                );

            if (data == null || !data.IsValid())
            {
                Debug.LogError(
                    $"Asset không hợp lệ: {path}",
                    this
                );

                return null;
            }

            return data;
        }

        private void AddTestStack(
            string path,
            int quantity)
        {
            ItemDataSO data = LoadTestItem(path);

            if (data == null)
            {
                return;
            }

            InventoryResult result =
                player.Inventory.TryAddItem(
                    data,
                    quantity
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không thêm được {path}: {result}",
                    this
                );
            }
        }

        private void AddTestEquipment(
            string assetName,
            int level)
        {
            EquipmentDataSO data =
                LoadTestItem("Equipment/" + assetName)
                as EquipmentDataSO;

            if (data == null)
            {
                return;
            }

            if (!EquipmentInstance.TryRestore(
                    data,
                    Guid.NewGuid().ToString("N"),
                    level,
                    out EquipmentInstance equipment))
            {
                Debug.LogError(
                    $"Không tạo được {assetName}.",
                    this
                );

                return;
            }

            InventoryResult result =
                player.Inventory.TryAddEquipment(
                    equipment
                );

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không thêm được {assetName}: {result}",
                    this
                );
            }
        }

#endif
    }
}