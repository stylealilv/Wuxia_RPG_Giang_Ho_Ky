// [NEW] EquipmentSystemTester.cs

using System;
using GiangHoKy.Items;
using UnityEditor;
using UnityEngine;

namespace GiangHoKy.Testing
{
    // Kiểm thử mặc, tháo và hoán đổi trang bị.
    public static class EquipmentSystemTester
    {
        private const string Folder =
            "Assets/_Project/Data/Items/Equipment/";

        private static EquipmentDataSO sword;
        private static EquipmentDataSO rareSword;
        private static EquipmentDataSO armor;
        private static EquipmentDataSO accessory;

        private static int passedTests;
        private static int totalTests;

        // ==============================
        // RUN ALL TESTS
        // ==============================

        [MenuItem("Giang Ho Ky/Testing/Run Equipment System Tests")]
        private static void RunAllTests()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Hãy thoát Play Mode.");

                return;
            }

            passedTests = 0;
            totalTests = 0;

            Debug.Log("===== EQUIPMENT SYSTEM TEST START =====");

            sword = Load("Item_ThanhPhongKiem");
            rareSword = Load("Item_XichDiemKiem");
            armor = Load("Item_HuyenThietGiap");
            accessory = Load("Item_ThanhNgocBoi");

            if (sword == null ||
                rareSword == null ||
                armor == null ||
                accessory == null)
            {
                return;
            }

            RunGroup("A", TestEquip);
            RunGroup("B", TestExchange);
            RunGroup("C", TestFailures);
            RunGroup("D", TestEvents);

            int failedTests = totalTests - passedTests;

            string summary =
                "===== EQUIPMENT SYSTEM TEST RESULT =====\n" +
                $"Passed: {passedTests}/{totalTests}\n" +
                $"Failed: {failedTests}";

            if (failedTests == 0 && totalTests == 40)
            {
                Debug.Log(summary);
            }
            else
            {
                Debug.LogError(summary);
            }
        }

        // ==============================
        // GROUP A - EQUIP AND UNEQUIP
        // ==============================

        private static void TestEquip()
        {
            Inventory bag = new Inventory();

            EquipmentSystem equipment = bag.Equipment;

            Check(
                equipment != null &&
                equipment.Weapon == null &&
                equipment.Armor == null &&
                equipment.Accessory == null,
                "A01 - Ba vị trí ban đầu trống"
            );

            EquipmentInstance weapon = Create(sword, 3);
            EquipmentInstance body = Create(armor, 2);
            EquipmentInstance ring = Create(accessory, 1);

            Add(bag, weapon);
            Add(bag, body);
            Add(bag, ring);

            Check(
                equipment.TryEquip(weapon.InstanceId) ==
                    InventoryResult.Success,
                "A02 - Mặc vũ khí"
            );

            Check(
                ReferenceEquals(equipment.Weapon, weapon) &&
                equipment.IsEquipped(weapon.InstanceId) &&
                weapon.EnhancementLevel == 3,
                "A03 - Giữ vũ khí và cấp +3"
            );

            Check(
                bag.UsedSlots == 2 &&
                !bag.ContainsEquipment(weapon.InstanceId),
                "A04 - Vũ khí không còn chiếm ô"
            );

            Check(
                equipment.TryEquip(body.InstanceId) ==
                    InventoryResult.Success &&
                ReferenceEquals(equipment.Armor, body),
                "A05 - Mặc áo giáp"
            );

            Check(
                equipment.TryEquip(ring.InstanceId) ==
                    InventoryResult.Success &&
                ReferenceEquals(equipment.Accessory, ring),
                "A06 - Mặc phụ kiện"
            );

            Check(
                bag.UsedSlots == 0 &&
                equipment.HasEquipment(EquipmentSlot.Weapon) &&
                equipment.HasEquipment(EquipmentSlot.Armor) &&
                equipment.HasEquipment(EquipmentSlot.Accessory),
                "A07 - Mặc đủ ba vị trí"
            );

            Check(
                equipment.TryUnequip(EquipmentSlot.Weapon) ==
                    InventoryResult.Success,
                "A08 - Tháo vũ khí"
            );

            Check(
                equipment.Weapon == null &&
                ReferenceEquals(
                    bag.GetEquipment(weapon.InstanceId),
                    weapon
                ) &&
                weapon.EnhancementLevel == 3,
                "A09 - Trả đúng kiếm +3 về túi"
            );

            Check(
                ReferenceEquals(equipment.Armor, body) &&
                ReferenceEquals(equipment.Accessory, ring),
                "A10 - Không ảnh hưởng vị trí khác"
            );
        }

        // ==============================
        // GROUP B - FULL INVENTORY
        // ==============================

        private static void TestExchange()
        {
            Inventory bag = new Inventory(2);

            EquipmentSystem equipment = bag.Equipment;

            EquipmentInstance first = Create(sword, 3);
            EquipmentInstance second = Create(rareSword, 1);
            EquipmentInstance body = Create(armor, 2);

            Add(bag, first);
            Add(bag, second);

            Check(
                bag.IsFull,
                "B01 - Túi đầy trước khi mặc"
            );

            Check(
                equipment.TryEquip(first.InstanceId) ==
                    InventoryResult.Success &&
                bag.FreeSlots == 1,
                "B02 - Mặc khi túi đầy"
            );

            Add(bag, body);

            Check(
                bag.IsFull,
                "B03 - Túi đầy trở lại"
            );

            Check(
                equipment.TryUnequip(EquipmentSlot.Weapon) ==
                    InventoryResult.InventoryFull,
                "B04 - Từ chối tháo khi đầy"
            );

            Check(
                ReferenceEquals(equipment.Weapon, first) &&
                bag.UsedSlots == 2 &&
                !bag.ContainsEquipment(first.InstanceId),
                "B05 - Tháo thất bại giữ nguyên dữ liệu"
            );

            Check(
                equipment.TryEquip(second.InstanceId) ==
                    InventoryResult.Success,
                "B06 - Hoán đổi khi đầy"
            );

            Check(
                bag.IsFull &&
                bag.UsedSlots == 2,
                "B07 - Không thay đổi sức chứa khi đổi"
            );

            Check(
                ReferenceEquals(equipment.Weapon, second) &&
                second.EnhancementLevel == 1,
                "B08 - Mặc đúng kiếm mới +1"
            );

            Check(
                ReferenceEquals(
                    bag.GetEquipment(first.InstanceId),
                    first
                ) &&
                first.EnhancementLevel == 3,
                "B09 - Kiếm cũ về túi giữ cấp +3"
            );

            Check(
                !bag.ContainsEquipment(second.InstanceId) &&
                bag.ContainsEquipment(body.InstanceId),
                "B10 - Không mất hoặc nhân đôi trang bị"
            );
        }

        // ==============================
        // GROUP C - INVALID ACTIONS
        // ==============================

        private static void TestFailures()
        {
            Inventory bag = new Inventory();

            EquipmentSystem equipment = bag.Equipment;

            EquipmentInstance first = Create(sword, 2);
            EquipmentInstance second = Create(sword, 4);

            Check(
                equipment.TryEquip(null) ==
                    InventoryResult.InvalidItem,
                "C01 - Từ chối ID null"
            );

            Check(
                equipment.TryEquip("   ") ==
                    InventoryResult.InvalidItem,
                "C02 - Từ chối ID rỗng"
            );

            Check(
                equipment.TryEquip(first.InstanceId) ==
                    InventoryResult.ItemNotFound,
                "C03 - Trang bị chưa có trong túi"
            );

            Check(
                equipment.TryUnequip(EquipmentSlot.Armor) ==
                    InventoryResult.ItemNotFound,
                "C04 - Tháo vị trí trống"
            );

            Check(
                equipment.TryUnequip((EquipmentSlot)999) ==
                    InventoryResult.InvalidItemType,
                "C05 - Từ chối vị trí không hợp lệ"
            );

            Add(bag, first);

            equipment.TryEquip(first.InstanceId);

            Check(
                equipment.TryEquip(first.InstanceId) ==
                    InventoryResult.DuplicateEquipment,
                "C06 - Không mặc lại cùng một món"
            );

            Check(
                bag.TryAddEquipment(first) ==
                    InventoryResult.DuplicateEquipment,
                "C07 - Không thêm lại món đang mặc"
            );

            bool restored = EquipmentInstance.TryRestore(
                sword,
                first.InstanceId,
                2,
                out EquipmentInstance duplicate
            );

            Check(
                restored &&
                bag.TryAddEquipment(duplicate) ==
                    InventoryResult.DuplicateEquipment,
                "C08 - Từ chối object khác trùng ID"
            );

            Check(
                bag.TryAddEquipment(second) ==
                    InventoryResult.Success,
                "C09 - Cho phép cùng loại khác ID"
            );

            Check(
                equipment.TryEquip(second.InstanceId) ==
                    InventoryResult.Success &&
                ReferenceEquals(equipment.Weapon, second) &&
                bag.ContainsEquipment(first.InstanceId) &&
                first.EnhancementLevel == 2 &&
                second.EnhancementLevel == 4,
                "C10 - Đổi hai kiếm cùng loại giữ cấp riêng"
            );
        }

        // ==============================
        // GROUP D - EVENTS
        // ==============================

        private static void TestEvents()
        {
            Inventory bag = new Inventory(1);

            EquipmentSystem equipment = bag.Equipment;

            EquipmentInstance first = Create(sword, 3);
            EquipmentInstance second = Create(rareSword, 1);

            Add(bag, first);

            int inventoryEvents = 0;
            int equipmentEvents = 0;

            bool consistent = true;

            Action verifyState = () =>
            {
                bool firstInBag =
                    bag.ContainsEquipment(first.InstanceId);

                bool secondInBag =
                    bag.ContainsEquipment(second.InstanceId);

                if (firstInBag &&
                    equipment.IsEquipped(first.InstanceId))
                {
                    consistent = false;
                }

                if (secondInBag &&
                    equipment.IsEquipped(second.InstanceId))
                {
                    consistent = false;
                }

                if (!firstInBag &&
                    !equipment.IsEquipped(first.InstanceId))
                {
                    consistent = false;
                }
            };

            Action inventoryHandler = () =>
            {
                inventoryEvents++;
                verifyState();
            };

            Action equipmentHandler = () =>
            {
                equipmentEvents++;
                verifyState();
            };

            bag.OnInventoryChanged += inventoryHandler;

            equipment.OnEquipmentChanged += equipmentHandler;

            try
            {
                equipment.GetEquipped(EquipmentSlot.Weapon);

                Check(
                    inventoryEvents == 0 &&
                    equipmentEvents == 0,
                    "D01 - Truy vấn không phát event"
                );

                equipment.TryEquip(first.InstanceId);

                Check(
                    inventoryEvents == 1 &&
                    equipmentEvents == 1,
                    "D02 - Mặc phát mỗi event một lần"
                );

                Check(
                    consistent &&
                    ReferenceEquals(equipment.Weapon, first) &&
                    bag.UsedSlots == 0,
                    "D03 - Trạng thái hoàn chỉnh khi mặc"
                );

                equipment.TryEquip(first.InstanceId);

                Check(
                    inventoryEvents == 1 &&
                    equipmentEvents == 1,
                    "D04 - Mặc thất bại không phát event"
                );

                Add(bag, second);

                Check(
                    inventoryEvents == 2 &&
                    equipmentEvents == 1,
                    "D05 - Nhận đồ chỉ phát Inventory event"
                );

                equipment.TryUnequip(EquipmentSlot.Weapon);

                Check(
                    inventoryEvents == 2 &&
                    equipmentEvents == 1,
                    "D06 - Tháo thất bại không phát event"
                );

                equipment.TryEquip(second.InstanceId);

                Check(
                    inventoryEvents == 3 &&
                    equipmentEvents == 2,
                    "D07 - Đổi đồ phát mỗi event một lần"
                );

                Check(
                    consistent &&
                    ReferenceEquals(equipment.Weapon, second) &&
                    bag.ContainsEquipment(first.InstanceId),
                    "D08 - Không phát trạng thái trung gian"
                );

                equipment.TryEquip(first.InstanceId);

                bag.TryRemoveEquipment(
                    second.InstanceId,
                    out _
                );

                equipment.TryUnequip(EquipmentSlot.Weapon);

                Check(
                    inventoryEvents == 6 &&
                    equipmentEvents == 4 &&
                    consistent &&
                    bag.ContainsEquipment(first.InstanceId),
                    "D09 - Tháo thành công và event chính xác"
                );
            }
            finally
            {
                bag.OnInventoryChanged -= inventoryHandler;

                equipment.OnEquipmentChanged -=
                    equipmentHandler;
            }

            equipment.TryEquip(first.InstanceId);

            Check(
                inventoryEvents == 6 &&
                equipmentEvents == 4 &&
                equipment.IsEquipped(first.InstanceId),
                "D10 - Hủy đăng ký event thành công"
            );
        }

        // ==============================
        // HELPERS
        // ==============================

        private static EquipmentDataSO Load(string name)
        {
            string path = Folder + name + ".asset";

            EquipmentDataSO data =
                AssetDatabase.LoadAssetAtPath<EquipmentDataSO>(
                    path
                );

            if (data == null || !data.IsValid())
            {
                Debug.LogError($"Asset không hợp lệ: {path}");

                return null;
            }

            return data;
        }

        // Tạo trang bị runtime ở cấp cường hóa yêu cầu.
        private static EquipmentInstance Create(
            EquipmentDataSO data,
            int level)
        {
            if (!EquipmentInstance.TryRestore(
                    data,
                    Guid.NewGuid().ToString("N"),
                    level,
                    out EquipmentInstance equipment))
            {
                throw new InvalidOperationException(
                    $"Không tạo được trang bị: {data.name}"
                );
            }

            return equipment;
        }

        // Chuẩn bị trang bị cho từng trường hợp kiểm thử.
        private static void Add(
            Inventory bag,
            EquipmentInstance equipment)
        {
            InventoryResult result =
                bag.TryAddEquipment(equipment);

            if (result != InventoryResult.Success)
            {
                throw new InvalidOperationException(
                    $"Không thêm được trang bị: {result}"
                );
            }
        }

        private static void RunGroup(
            string groupName,
            Action group)
        {
            try
            {
                group();
            }
            catch (Exception exception)
            {
                Check(
                    false,
                    $"Nhóm {groupName} phát sinh Exception"
                );

                Debug.LogException(exception);
            }
        }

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

            Debug.LogError($"[FAIL] {testName}");
        }
    }
}