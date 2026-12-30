// [NEW] ItemDataTester.cs

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using GiangHoKy.Items;
using UnityEditor;
using UnityEngine;

namespace GiangHoKy.Testing
{
    // Công cụ kiểm thử dữ liệu vật phẩm trong Unity Editor.
    public static class ItemDataTester
    {
        // ==============================
        // CONSTANTS
        // ==============================

        private const string ItemsFolder =
            "Assets/_Project/Data/Items";

        private const string MaterialsFolder =
            ItemsFolder + "/Materials";

        private const string ConsumablesFolder =
            ItemsFolder + "/Consumables";

        private const string EquipmentFolder =
            ItemsFolder + "/Equipment";

        private const int ExpectedMaterialCount = 5;

        private const int ExpectedConsumableCount = 5;

        private const int ExpectedEquipmentCount = 6;

        private const int ExpectedTotalCount = 16;

        // ==============================
        // TEST RESULTS
        // ==============================

        private static int passedTests;

        private static int totalTests;

        private static readonly Dictionary<string, ItemDataSO>
            itemsById =
                new Dictionary<string, ItemDataSO>(
                    StringComparer.Ordinal
                );

        // ==============================
        // RUN ALL TESTS
        // ==============================

        // Chạy toàn bộ kiểm thử dữ liệu vật phẩm.
        [MenuItem("Giang Ho Ky/Testing/Run Item Data Tests")]
        private static void RunAllTests()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning(
                    "Hãy thoát Play Mode trước khi kiểm thử."
                );

                return;
            }

            passedTests = 0;

            totalTests = 0;

            itemsById.Clear();

            Debug.Log(
                "===== ITEM DATA TEST START ====="
            );

            try
            {
                TestItemCatalog();

                TestMaterialDefinitions();

                TestConsumableDefinitions();

                TestEquipmentDefinitions();

                TestInvalidCommonData();

                TestInvalidConsumableData();

                TestInvalidEquipmentData();

                TestDuplicateItemId();
            }
            catch (Exception exception)
            {
                Check(
                    false,
                    "Phát sinh Exception khi kiểm thử"
                );

                Debug.LogException(exception);
            }
            finally
            {
                PrintSummary();

                itemsById.Clear();
            }
        }

        // ==============================
        // GROUP A - ITEM CATALOG
        // ==============================

        // Tìm và kiểm tra toàn bộ asset trong thư mục Items.
        private static void TestItemCatalog()
        {
            Check(
                AssetDatabase.IsValidFolder(ItemsFolder),
                "A01 - Thư mục Items tồn tại"
            );

            if (!AssetDatabase.IsValidFolder(ItemsFolder))
            {
                return;
            }

            string[] guids = AssetDatabase.FindAssets(
                "t:ScriptableObject",
                new[] { ItemsFolder }
            );

            int materialCount = 0;

            int consumableCount = 0;

            int equipmentCount = 0;

            foreach (string guid in guids)
            {
                string path =
                    AssetDatabase.GUIDToAssetPath(guid);

                ItemDataSO item =
                    AssetDatabase.LoadAssetAtPath<ItemDataSO>(
                        path
                    );

                Check(
                    item != null,
                    $"A - Đọc được ItemDataSO: {path}"
                );

                if (item == null)
                {
                    continue;
                }

                if (item is MaterialDataSO)
                {
                    materialCount++;
                }
                else if (item is ConsumableDataSO)
                {
                    consumableCount++;
                }
                else if (item is EquipmentDataSO)
                {
                    equipmentCount++;
                }

                TestCommonItemData(item, path);
            }

            Check(
                materialCount == ExpectedMaterialCount,
                $"A02 - Material: {materialCount}/" +
                ExpectedMaterialCount
            );

            Check(
                consumableCount == ExpectedConsumableCount,
                $"A03 - Consumable: {consumableCount}/" +
                ExpectedConsumableCount
            );

            Check(
                equipmentCount == ExpectedEquipmentCount,
                $"A04 - Equipment: {equipmentCount}/" +
                ExpectedEquipmentCount
            );

            Check(
                guids.Length == ExpectedTotalCount,
                $"A05 - Tổng asset: {guids.Length}/" +
                ExpectedTotalCount
            );

            Check(
                itemsById.Count == ExpectedTotalCount,
                $"A06 - ID duy nhất: {itemsById.Count}/" +
                ExpectedTotalCount
            );
        }

        // ==============================
        // COMMON ITEM VALIDATION
        // ==============================

        // Kiểm tra các thuộc tính chung của từng vật phẩm.
        private static void TestCommonItemData(
            ItemDataSO item,
            string path)
        {
            string label = item.name;

            Check(
                item.IsValid(),
                $"{label} - IsValid"
            );

            Check(
                IsItemIdFormatValid(item.ItemId),
                $"{label} - Định dạng ItemId"
            );

            bool registered = TryRegisterItem(
                itemsById,
                item
            );

            Check(
                registered,
                $"{label} - ItemId duy nhất: {item.ItemId}"
            );

            Check(
                !string.IsNullOrWhiteSpace(item.ItemName),
                $"{label} - Tên hiển thị hợp lệ"
            );

            Check(
                !string.IsNullOrWhiteSpace(item.Description),
                $"{label} - Có mô tả"
            );

            Check(
                item.Icon != null,
                $"{label} - Có Icon"
            );

            Check(
                Enum.IsDefined(
                    typeof(ItemRarity),
                    item.Rarity
                ),
                $"{label} - Phẩm chất hợp lệ"
            );

            Check(
                IsItemTypeAndFolderValid(item, path),
                $"{label} - Đúng loại và thư mục"
            );

            int expectedMaxStack =
                item is EquipmentDataSO ? 1 : 99;

            Check(
                item.MaxStack == expectedMaxStack,
                $"{label} - MaxStack = {expectedMaxStack}"
            );

            Check(
                item.IsStackable ==
                    (expectedMaxStack > 1),
                $"{label} - IsStackable chính xác"
            );

            Check(
                item.BuyPrice >= 0 &&
                item.SellPrice >= 0,
                $"{label} - Giá giao dịch không âm"
            );

            Check(
                !item.CanBuy ||
                !item.CanSell ||
                item.SellPrice <= item.BuyPrice,
                $"{label} - Không bán cao hơn giá mua"
            );
        }

        // Kiểm tra quy ước ID của vật phẩm.
        private static bool IsItemIdFormatValid(
            string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return Regex.IsMatch(
                itemId,
                @"\A[a-z]+(?:_[a-z]+)*\z"
            );
        }

        // Đăng ký vật phẩm và từ chối ID đã tồn tại.
        private static bool TryRegisterItem(
            Dictionary<string, ItemDataSO> catalog,
            ItemDataSO item)
        {
            if (item == null ||
                string.IsNullOrWhiteSpace(item.ItemId))
            {
                return false;
            }

            if (catalog.ContainsKey(item.ItemId))
            {
                return false;
            }

            catalog.Add(item.ItemId, item);

            return true;
        }

        // Kiểm tra class, ItemType và vị trí lưu asset.
        private static bool IsItemTypeAndFolderValid(
            ItemDataSO item,
            string path)
        {
            if (item is MaterialDataSO)
            {
                return item.Type == ItemType.Material &&
                       path.StartsWith(
                           MaterialsFolder + "/",
                           StringComparison.Ordinal
                       );
            }

            if (item is ConsumableDataSO)
            {
                return item.Type == ItemType.Consumable &&
                       path.StartsWith(
                           ConsumablesFolder + "/",
                           StringComparison.Ordinal
                       );
            }

            if (item is EquipmentDataSO)
            {
                return item.Type == ItemType.Equipment &&
                       path.StartsWith(
                           EquipmentFolder + "/",
                           StringComparison.Ordinal
                       );
            }

            return false;
        }

        // ==============================
        // GROUP B - MATERIAL DEFINITIONS
        // ==============================

        // Đối chiếu năm nguyên liệu với thiết kế MVP.
        private static void TestMaterialDefinitions()
        {
            CheckMaterial(
                "material_spirit_herb",
                ItemRarity.Common,
                true,
                10,
                3
            );

            CheckMaterial(
                "material_spirit_flower",
                ItemRarity.Rare,
                true,
                35,
                10
            );

            CheckMaterial(
                "material_dark_iron",
                ItemRarity.Common,
                true,
                20,
                6
            );

            CheckMaterial(
                "material_crystal",
                ItemRarity.Rare,
                false,
                0,
                30
            );

            CheckMaterial(
                "material_demon_core",
                ItemRarity.Epic,
                false,
                0,
                50
            );
        }

        // Kiểm tra cấu hình một nguyên liệu.
        private static void CheckMaterial(
            string itemId,
            ItemRarity rarity,
            bool canBuy,
            int buyPrice,
            int sellPrice)
        {
            bool found = itemsById.TryGetValue(
                itemId,
                out ItemDataSO item
            );

            bool valid =
                found &&
                item is MaterialDataSO &&
                HasExpectedTradingData(
                    item,
                    rarity,
                    canBuy,
                    buyPrice,
                    sellPrice
                );

            Check(
                valid,
                $"B - Cấu hình nguyên liệu: {itemId}"
            );
        }

        // ==============================
        // GROUP C - CONSUMABLE DEFINITIONS
        // ==============================

        // Đối chiếu năm đan dược với thiết kế MVP.
        private static void TestConsumableDefinitions()
        {
            CheckConsumable(
                "consumable_blood_recovery_pill",
                ItemRarity.Common,
                true,
                30,
                10,
                ConsumableType.Recovery,
                true,
                true,
                30,
                0,
                0,
                0
            );

            CheckConsumable(
                "consumable_spirit_recovery_pill",
                ItemRarity.Common,
                true,
                35,
                12,
                ConsumableType.Recovery,
                true,
                true,
                0,
                40,
                0,
                0
            );

            CheckConsumable(
                "consumable_strength_pill",
                ItemRarity.Rare,
                true,
                80,
                25,
                ConsumableType.Buff,
                true,
                true,
                0,
                0,
                25,
                0
            );

            CheckConsumable(
                "consumable_protection_pill",
                ItemRarity.Rare,
                true,
                80,
                25,
                ConsumableType.Buff,
                true,
                true,
                0,
                0,
                0,
                30
            );

            CheckConsumable(
                "consumable_breakthrough_pill",
                ItemRarity.Epic,
                false,
                0,
                100,
                ConsumableType.Breakthrough,
                false,
                false,
                0,
                0,
                0,
                0
            );
        }

        // Kiểm tra cấu hình và hiệu quả của một đan dược.
        private static void CheckConsumable(
            string itemId,
            ItemRarity rarity,
            bool canBuy,
            int buyPrice,
            int sellPrice,
            ConsumableType type,
            bool canUseInCombat,
            bool canUseOutsideCombat,
            int hpRecovery,
            int mpRecovery,
            int attackBuff,
            int defenseBuff)
        {
            bool found = itemsById.TryGetValue(
                itemId,
                out ItemDataSO item
            );

            bool valid =
                found &&
                item is ConsumableDataSO consumable &&
                HasExpectedTradingData(
                    consumable,
                    rarity,
                    canBuy,
                    buyPrice,
                    sellPrice
                ) &&
                consumable.ConsumableType == type &&
                consumable.CanUseInCombat ==
                    canUseInCombat &&
                consumable.CanUseOutsideCombat ==
                    canUseOutsideCombat &&
                consumable.HPRecoveryPercent ==
                    hpRecovery &&
                consumable.MPRecoveryPercent ==
                    mpRecovery &&
                consumable.AttackBuffPercent ==
                    attackBuff &&
                consumable.DefenseBuffPercent ==
                    defenseBuff;

            Check(
                valid,
                $"C - Cấu hình đan dược: {itemId}"
            );
        }

        // ==============================
        // GROUP D - EQUIPMENT DEFINITIONS
        // ==============================

        // Đối chiếu sáu trang bị với thiết kế MVP.
        private static void TestEquipmentDefinitions()
        {
            CheckEquipment(
                "equipment_breeze_sword",
                ItemRarity.Common,
                true,
                100,
                30,
                EquipmentSlot.Weapon,
                0,
                0,
                5,
                0
            );

            CheckEquipment(
                "equipment_crimson_flame_sword",
                ItemRarity.Epic,
                false,
                0,
                180,
                EquipmentSlot.Weapon,
                0,
                0,
                12,
                0
            );

            CheckEquipment(
                "equipment_cloth_robe",
                ItemRarity.Common,
                true,
                100,
                30,
                EquipmentSlot.Armor,
                15,
                0,
                0,
                3
            );

            CheckEquipment(
                "equipment_dark_iron_armor",
                ItemRarity.Rare,
                true,
                280,
                85,
                EquipmentSlot.Armor,
                35,
                0,
                0,
                7
            );

            CheckEquipment(
                "equipment_jade_pendant",
                ItemRarity.Rare,
                true,
                250,
                75,
                EquipmentSlot.Accessory,
                0,
                15,
                2,
                0
            );

            CheckEquipment(
                "equipment_celestial_pearl",
                ItemRarity.Epic,
                false,
                0,
                200,
                EquipmentSlot.Accessory,
                25,
                25,
                4,
                3
            );
        }

        // Kiểm tra vị trí và chỉ số của một trang bị.
        private static void CheckEquipment(
            string itemId,
            ItemRarity rarity,
            bool canBuy,
            int buyPrice,
            int sellPrice,
            EquipmentSlot slot,
            int maxHP,
            int maxMP,
            int attack,
            int defense)
        {
            bool found = itemsById.TryGetValue(
                itemId,
                out ItemDataSO item
            );

            bool valid =
                found &&
                item is EquipmentDataSO equipment &&
                HasExpectedTradingData(
                    equipment,
                    rarity,
                    canBuy,
                    buyPrice,
                    sellPrice
                ) &&
                equipment.EquipmentSlot == slot &&
                equipment.MaxHPBonus == maxHP &&
                equipment.MaxMPBonus == maxMP &&
                equipment.AttackBonus == attack &&
                equipment.DefenseBonus == defense;

            Check(
                valid,
                $"D - Cấu hình trang bị: {itemId}"
            );
        }

        // Kiểm tra phẩm chất và cấu hình giao dịch.
        private static bool HasExpectedTradingData(
            ItemDataSO item,
            ItemRarity rarity,
            bool canBuy,
            int buyPrice,
            int sellPrice)
        {
            return item.Rarity == rarity &&
                   item.CanBuy == canBuy &&
                   item.BuyPrice == buyPrice &&
                   item.CanSell &&
                   item.SellPrice == sellPrice;
        }

        // ==============================
        // GROUP E - INVALID COMMON DATA
        // ==============================

        // Kiểm tra dữ liệu chung không hợp lệ.
        private static void TestInvalidCommonData()
        {
            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "itemId",
                "",
                "E01 - Từ chối ItemId rỗng"
            );

            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "itemName",
                "   ",
                "E02 - Từ chối tên chỉ có khoảng trắng"
            );

            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "maxStack",
                0,
                "E03 - Từ chối MaxStack bằng 0"
            );

            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "buyPrice",
                -1,
                "E04 - Từ chối giá mua âm"
            );

            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "sellPrice",
                -1,
                "E05 - Từ chối giá bán âm"
            );

            TestInvalidCopy<MaterialDataSO>(
                "material_spirit_herb",
                "sellPrice",
                11,
                "E06 - Từ chối giá bán cao hơn giá mua"
            );

            Check(
                !IsItemIdFormatValid(
                    "Item_HuyenThietGiap"
                ),
                "E07 - Phát hiện ID chứa chữ viết hoa"
            );

            Check(
                !IsItemIdFormatValid(
                    "equipment dark iron"
                ),
                "E08 - Phát hiện ID chứa khoảng trắng"
            );

            Check(
                !IsItemIdFormatValid(
                    "equipment__sword"
                ),
                "E09 - Phát hiện dấu gạch dưới liên tiếp"
            );
        }

        // ==============================
        // GROUP F - INVALID CONSUMABLE
        // ==============================

        // Kiểm tra cấu hình đan dược không hợp lệ.
        private static void TestInvalidConsumableData()
        {
            TestInvalidCopy<ConsumableDataSO>(
                "consumable_blood_recovery_pill",
                "hpRecoveryPercent",
                0,
                "F01 - Recovery không có hiệu quả"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_blood_recovery_pill",
                "hpRecoveryPercent",
                101,
                "F02 - Hồi HP vượt 100%"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_spirit_recovery_pill",
                "mpRecoveryPercent",
                -1,
                "F03 - Hồi MP âm"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_strength_pill",
                "attackBuffPercent",
                0,
                "F04 - Buff không có hiệu quả"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_protection_pill",
                "defenseBuffPercent",
                -1,
                "F05 - Buff phòng thủ âm"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_breakthrough_pill",
                "canUseInCombat",
                true,
                "F06 - Phá Cảnh Đan dùng trong trận"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_breakthrough_pill",
                "canUseOutsideCombat",
                true,
                "F07 - Phá Cảnh Đan dùng trực tiếp ngoài trận"
            );

            TestInvalidCopy<ConsumableDataSO>(
                "consumable_blood_recovery_pill",
                "consumableType",
                (ConsumableType)999,
                "F08 - ConsumableType không hợp lệ"
            );

            TestDisabledConsumable(
                "consumable_blood_recovery_pill",
                "F09 - Recovery bị khóa mọi quyền sử dụng"
            );

            TestDisabledConsumable(
                "consumable_strength_pill",
                "F10 - Buff bị khóa mọi quyền sử dụng"
            );
        }

        // Kiểm tra thuốc không được phép sử dụng ở đâu.
        private static void TestDisabledConsumable(
            string itemId,
            string testName)
        {
            if (!TryCreateTestCopy(
                    itemId,
                    out ConsumableDataSO copy))
            {
                Check(false, testName);

                return;
            }

            try
            {
                SetPrivateField(
                    copy,
                    "canUseInCombat",
                    false
                );

                SetPrivateField(
                    copy,
                    "canUseOutsideCombat",
                    false
                );

                Check(
                    !copy.IsValid(),
                    testName
                );
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(copy);
            }
        }

        // ==============================
        // GROUP G - INVALID EQUIPMENT
        // ==============================

        // Kiểm tra cấu hình trang bị không hợp lệ.
        private static void TestInvalidEquipmentData()
        {
            TestInvalidCopy<EquipmentDataSO>(
                "equipment_breeze_sword",
                "maxStack",
                99,
                "G01 - Trang bị có MaxStack khác 1"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_breeze_sword",
                "attackBonus",
                0,
                "G02 - Trang bị không có chỉ số"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_breeze_sword",
                "attackBonus",
                -1,
                "G03 - Attack Bonus âm"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_dark_iron_armor",
                "defenseBonus",
                -1,
                "G04 - Defense Bonus âm"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_dark_iron_armor",
                "maxHPBonus",
                -1,
                "G05 - Max HP Bonus âm"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_jade_pendant",
                "maxMPBonus",
                -1,
                "G06 - Max MP Bonus âm"
            );

            TestInvalidCopy<EquipmentDataSO>(
                "equipment_breeze_sword",
                "equipmentSlot",
                (EquipmentSlot)999,
                "G07 - EquipmentSlot không hợp lệ"
            );
        }

        // ==============================
        // GROUP H - DUPLICATE ITEM ID
        // ==============================

        // Kiểm tra khả năng từ chối hai vật phẩm trùng ID.
        private static void TestDuplicateItemId()
        {
            if (!TryCreateTestCopy(
                    "material_spirit_herb",
                    out MaterialDataSO first))
            {
                Check(
                    false,
                    "H - Không tạo được dữ liệu kiểm thử"
                );

                return;
            }

            MaterialDataSO second = null;

            try
            {
                second = UnityEngine.Object.Instantiate(
                    first
                );

                Dictionary<string, ItemDataSO> catalog =
                    new Dictionary<string, ItemDataSO>(
                        StringComparer.Ordinal
                    );

                Check(
                    TryRegisterItem(catalog, first),
                    "H01 - Đăng ký vật phẩm đầu tiên"
                );

                Check(
                    !TryRegisterItem(catalog, second),
                    "H02 - Từ chối vật phẩm trùng ID"
                );

                Check(
                    catalog.Count == 1,
                    "H03 - Không tăng số lượng khi trùng ID"
                );

                Check(
                    catalog.TryGetValue(
                        first.ItemId,
                        out ItemDataSO original
                    ) &&
                    original == first,
                    "H04 - Không ghi đè vật phẩm ban đầu"
                );
            }
            finally
            {
                if (second != null)
                {
                    UnityEngine.Object.DestroyImmediate(
                        second
                    );
                }

                UnityEngine.Object.DestroyImmediate(first);
            }
        }

        // ==============================
        // TEST DATA HELPERS
        // ==============================

        // Tạo bản sao thử nghiệm và thay đổi một field.
        private static void TestInvalidCopy<T>(
            string itemId,
            string fieldName,
            object invalidValue,
            string testName)
            where T : ItemDataSO
        {
            if (!TryCreateTestCopy(
                    itemId,
                    out T copy))
            {
                Check(false, testName);

                return;
            }

            try
            {
                SetPrivateField(
                    copy,
                    fieldName,
                    invalidValue
                );

                Check(
                    !copy.IsValid(),
                    testName
                );
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(copy);
            }
        }

        // Sao chép asset hợp lệ vào bộ nhớ phục vụ kiểm thử.
        private static bool TryCreateTestCopy<T>(
            string itemId,
            out T copy)
            where T : ItemDataSO
        {
            copy = null;

            if (!itemsById.TryGetValue(
                    itemId,
                    out ItemDataSO original))
            {
                return false;
            }

            if (!(original is T typedOriginal))
            {
                return false;
            }

            if (!typedOriginal.IsValid())
            {
                return false;
            }

            copy = UnityEngine.Object.Instantiate(
                typedOriginal
            );

            copy.hideFlags = HideFlags.HideAndDontSave;

            return true;
        }

        // Chỉ dùng trong Editor để tạo dữ liệu lỗi có kiểm soát.
        private static void SetPrivateField(
            ItemDataSO target,
            string fieldName,
            object value)
        {
            Type currentType = target.GetType();

            while (currentType != null)
            {
                FieldInfo field = currentType.GetField(
                    fieldName,
                    BindingFlags.Instance |
                    BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly
                );

                if (field != null)
                {
                    field.SetValue(target, value);

                    return;
                }

                currentType = currentType.BaseType;
            }

            throw new MissingFieldException(
                target.GetType().Name,
                fieldName
            );
        }

        // ==============================
        // TEST RESULTS
        // ==============================

        // Ghi nhận kết quả từng bài kiểm thử.
        private static void Check(
            bool condition,
            string testName)
        {
            totalTests++;

            if (condition)
            {
                passedTests++;

                return;
            }

            Debug.LogError(
                $"[FAIL] {testName}"
            );
        }

        // In kết quả tổng hợp.
        private static void PrintSummary()
        {
            int failedTests =
                totalTests - passedTests;

            string summary =
                "===== ITEM DATA TEST RESULT =====\n" +
                $"Unique Items: {itemsById.Count}\n" +
                $"Passed: {passedTests}/{totalTests}\n" +
                $"Failed: {failedTests}";

            if (failedTests == 0)
            {
                Debug.Log(summary);
            }
            else
            {
                Debug.LogError(summary);
            }
        }
    }
}