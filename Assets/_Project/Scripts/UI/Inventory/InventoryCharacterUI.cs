// [NEW] InventoryCharacterUI.cs

using GiangHoKy.Character;
using GiangHoKy.Items;
using GiangHoKy.UI.Common;
using TMPro;
using UnityEngine;

#if UNITY_EDITOR
using System;
using UnityEditor;
#endif

namespace GiangHoKy.UI.Inventory
{
    // Hiển thị nhân vật và trang bị trong cửa sổ hành trang.
    [DisallowMultipleComponent]
    public sealed class InventoryCharacterUI : MonoBehaviour
    {
        // ==============================
        // REFERENCES
        // ==============================

        [Header("Player")]
        [SerializeField] private PlayerSession playerSession;

        [Header("Character Information")]
        [SerializeField] private TMP_Text characterNameText;
        [SerializeField] private TMP_Text realmText;

        [Header("Resources")]
        [SerializeField] private StatBarUI healthBar;
        [SerializeField] private StatBarUI manaBar;

        [Header("Combat Stats")]
        [SerializeField] private TMP_Text attackValueText;
        [SerializeField] private TMP_Text defenseValueText;

        [Header("Weapon")]
        [SerializeField] private InventorySlotUI weaponSlot;
        [SerializeField] private TMP_Text weaponEmptyText;

        [Header("Armor")]
        [SerializeField] private InventorySlotUI armorSlot;
        [SerializeField] private TMP_Text armorEmptyText;

        [Header("Accessory")]
        [SerializeField] private InventorySlotUI accessorySlot;
        [SerializeField] private TMP_Text accessoryEmptyText;

        // ==============================
        // RUNTIME
        // ==============================

        private PlayerRuntime player;

        public InventorySlotUI WeaponSlot => weaponSlot;
        public InventorySlotUI ArmorSlot => armorSlot;
        public InventorySlotUI AccessorySlot => accessorySlot;

        public bool IsBound => player != null;

        // ==============================
        // LIFECYCLE
        // ==============================

        private void OnEnable()
        {
            if (!ValidateReferences())
            {
                return;
            }

            BindSessionPlayer();
        }

        private void OnDisable()
        {
            Unbind();

#if UNITY_EDITOR
            testPlayer = null;
#endif
        }

        // ==============================
        // BIND AND UNBIND
        // ==============================

        // Lấy đúng nhân vật đang được PlayerSession quản lý.
        private void BindSessionPlayer()
        {
            if (!playerSession.Initialize())
            {
                return;
            }

            Bind(playerSession.Player);
        }

        // Liên kết dữ liệu và đăng ký event một lần.
        private void Bind(PlayerRuntime target)
        {
            Unbind();

            if (target == null)
            {
                return;
            }

            player = target;

            player.Stats.OnHPChanged += HandleHPChanged;
            player.Stats.OnMPChanged += HandleMPChanged;

            player.Equipment.OnEquipmentChanged +=
                HandleEquipmentChanged;

            RefreshAll();
        }

        // Ngắt toàn bộ liên kết với dữ liệu cũ.
        private void Unbind()
        {
            if (player == null)
            {
                return;
            }

            player.Stats.OnHPChanged -= HandleHPChanged;
            player.Stats.OnMPChanged -= HandleMPChanged;

            player.Equipment.OnEquipmentChanged -=
                HandleEquipmentChanged;

            player = null;
        }

        // ==============================
        // REFRESH
        // ==============================

        // Đồng bộ toàn bộ giao diện khi mở hành trang.
        public void RefreshAll()
        {
            if (!IsBound)
            {
                return;
            }

            CharacterStats stats = player.Stats;

            characterNameText.text = stats.CharacterName;

            // Tạm thời cho tới khi triển khai cảnh giới.
            realmText.text = "Phàm Nhân";

            healthBar.SetValueInstant(
                stats.CurrentHP,
                stats.MaxHP
            );

            manaBar.SetValueInstant(
                stats.CurrentMP,
                stats.MaxMP
            );

            RefreshCombatStats();
            RefreshEquipment();
        }

        // Hiển thị chỉ số tổng đã được PlayerRuntime tính.
        private void RefreshCombatStats()
        {
            attackValueText.text =
                player.Stats.Attack.ToString();

            defenseValueText.text =
                player.Stats.Defense.ToString();
        }

        // Cập nhật ba vị trí trang bị.
        private void RefreshEquipment()
        {
            EquipmentSystem equipment = player.Equipment;

            RefreshSlot(
                weaponSlot,
                weaponEmptyText,
                equipment.Weapon
            );

            RefreshSlot(
                armorSlot,
                armorEmptyText,
                equipment.Armor
            );

            RefreshSlot(
                accessorySlot,
                accessoryEmptyText,
                equipment.Accessory
            );
        }

        // Đồng bộ icon và thông báo vị trí trống.
        private static void RefreshSlot(
            InventorySlotUI slot,
            TMP_Text emptyText,
            EquipmentInstance equipment)
        {
            slot.BindEquipment(equipment);

            emptyText.gameObject.SetActive(
                equipment == null
            );
        }

        // Bỏ chọn toàn bộ trang bị.
        public void ClearSelection()
        {
            weaponSlot.SetSelected(false);
            armorSlot.SetSelected(false);
            accessorySlot.SetSelected(false);
        }

        // ==============================
        // EVENT HANDLERS
        // ==============================

        private void HandleHPChanged(int current, int max)
        {
            healthBar.SetValue(current, max);
        }

        private void HandleMPChanged(int current, int max)
        {
            manaBar.SetValue(current, max);
        }

        // PlayerRuntime đã tính lại chỉ số trước event này.
        private void HandleEquipmentChanged()
        {
            RefreshCombatStats();
            RefreshEquipment();
        }

        // ==============================
        // VALIDATION
        // ==============================

        private bool ValidateReferences()
        {
            if (playerSession == null ||
                characterNameText == null ||
                realmText == null ||
                healthBar == null ||
                manaBar == null ||
                attackValueText == null ||
                defenseValueText == null ||
                weaponSlot == null ||
                weaponEmptyText == null ||
                armorSlot == null ||
                armorEmptyText == null ||
                accessorySlot == null ||
                accessoryEmptyText == null)
            {
                Debug.LogError(
                    "[InventoryCharacterUI] Thiếu reference " +
                    "trong Inspector.",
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

        private const string EquipmentFolder =
            "Assets/_Project/Data/Items/Equipment/";

        private PlayerRuntime testPlayer;

        private bool CanRunTest()
        {
            if (!Application.isPlaying ||
                !isActiveAndEnabled ||
                !ValidateReferences())
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode và CharacterPanel.",
                    this
                );

                return false;
            }

            return true;
        }

        [ContextMenu("Test/01 - Bind Session Player")]
        private void TestBindSession()
        {
            if (!CanRunTest())
            {
                return;
            }

            testPlayer = null;

            BindSessionPlayer();
        }

        [ContextMenu("Test/02 - Create Test Player")]
        private void TestCreatePlayer()
        {
            if (!CanRunTest() ||
                !playerSession.Initialize())
            {
                return;
            }

            testPlayer = new PlayerRuntime(
                playerSession.Player.BaseData
            );

            Bind(testPlayer);
        }

        [ContextMenu("Test/03 - Equip Common Set")]
        private void TestCommonSet()
        {
            if (!HasTestPlayer())
            {
                return;
            }

            EquipTestItem("Item_ThanhPhongKiem", 0);
            EquipTestItem("Item_BoY", 0);
            EquipTestItem("Item_ThanhNgocBoi", 0);
        }

        [ContextMenu("Test/04 - Equip Advanced Set")]
        private void TestAdvancedSet()
        {
            if (!HasTestPlayer())
            {
                return;
            }

            EquipTestItem("Item_XichDiemKiem", 3);
            EquipTestItem("Item_HuyenThietGiap", 2);
            EquipTestItem("Item_ThienLinhChau", 5);
        }

        [ContextMenu("Test/05 - Take Damage And Spend MP")]
        private void TestResources()
        {
            if (!HasTestPlayer())
            {
                return;
            }

            testPlayer.Stats.TakeDamage(20);
            testPlayer.Stats.TrySpendMP(15);
        }

        [ContextMenu("Test/06 - Restore Full")]
        private void TestRestoreFull()
        {
            if (!HasTestPlayer())
            {
                return;
            }

            testPlayer.Stats.RestoreFull();
        }

        [ContextMenu("Test/07 - Unequip All")]
        private void TestUnequipAll()
        {
            if (!HasTestPlayer())
            {
                return;
            }

            EquipmentSystem equipment =
                testPlayer.Equipment;

            UnequipTestItem(
                equipment,
                EquipmentSlot.Weapon
            );

            UnequipTestItem(
                equipment,
                EquipmentSlot.Armor
            );

            UnequipTestItem(
                equipment,
                EquipmentSlot.Accessory
            );
        }

        [ContextMenu("Test/08 - Refresh UI")]
        private void TestRefresh()
        {
            if (!CanRunTest())
            {
                return;
            }

            RefreshAll();
        }

        private bool HasTestPlayer()
        {
            if (!CanRunTest())
            {
                return false;
            }

            if (testPlayer != null &&
                ReferenceEquals(player, testPlayer))
            {
                return true;
            }

            Debug.LogWarning(
                "Hãy chạy Test 02 - Create Test Player trước.",
                this
            );

            return false;
        }

        // Tạo và mặc trang bị trên nhân vật kiểm thử riêng.
        private void EquipTestItem(
            string assetName,
            int level)
        {
            EquipmentDataSO data =
                AssetDatabase.LoadAssetAtPath<EquipmentDataSO>(
                    EquipmentFolder + assetName + ".asset"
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

            InventoryResult result =
                testPlayer.Inventory.TryAddEquipment(
                    equipment
                );

            if (result == InventoryResult.Success)
            {
                result = testPlayer.Equipment.TryEquip(
                    equipment.InstanceId
                );
            }

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không mặc được {assetName}: {result}",
                    this
                );
            }
        }

        private void UnequipTestItem(
            EquipmentSystem equipment,
            EquipmentSlot slot)
        {
            if (!equipment.HasEquipment(slot))
            {
                return;
            }

            InventoryResult result =
                equipment.TryUnequip(slot);

            if (result != InventoryResult.Success)
            {
                Debug.LogError(
                    $"Không tháo được {slot}: {result}",
                    this
                );
            }
        }

#endif
    }
}