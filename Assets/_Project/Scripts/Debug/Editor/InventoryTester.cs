// [NEW] InventoryTester.cs

using System;
using GiangHoKy.Items;
using UnityEditor;
using UnityEngine;

namespace GiangHoKy.Testing
{
    // Kiểm thử Inventory và InventorySlot trong Unity Editor.
    public static class InventoryTester
    {
        // ==============================
        // TEST DATA
        // ==============================

        private const string ItemsFolder =
            "Assets/_Project/Data/Items/";

        private static MaterialDataSO herb;

        private static MaterialDataSO flower;

        private static ConsumableDataSO potion;

        private static EquipmentDataSO sword;

        private static EquipmentDataSO armor;

        // ==============================
        // TEST RESULTS
        // ==============================

        private static int passedTests;

        private static int totalTests;

        // ==============================
        // RUN ALL TESTS
        // ==============================

        // Chạy toàn bộ kiểm thử hành trang.
        [MenuItem("Giang Ho Ky/Testing/Run Inventory Tests")]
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

            Debug.Log("===== INVENTORY TEST START =====");

            if (!LoadTestData())
            {
                Debug.LogError(
                    "Không thể tải dữ liệu kiểm thử Inventory."
                );

                return;
            }

            RunGroup("A", TestInitialization);
            RunGroup("B", TestAddItems);
            RunGroup("C", TestRemoveItems);
            RunGroup("D", TestCapacity);
            RunGroup("E", TestEquipment);
            RunGroup("F", TestEvents);

            PrintSummary();
        }

        // Tự động tải các asset phục vụ kiểm thử.
        private static bool LoadTestData()
        {
            herb = LoadAsset<MaterialDataSO>(
                "Materials/Item_LinhThao.asset"
            );

            flower = LoadAsset<MaterialDataSO>(
                "Materials/Item_LinhHoa.asset"
            );

            potion = LoadAsset<ConsumableDataSO>(
                "Consumables/Item_HoiHuyetDan.asset"
            );

            sword = LoadAsset<EquipmentDataSO>(
                "Equipment/Item_ThanhPhongKiem.asset"
            );

            armor = LoadAsset<EquipmentDataSO>(
                "Equipment/Item_HuyenThietGiap.asset"
            );

            return herb != null &&
                   flower != null &&
                   potion != null &&
                   sword != null &&
                   armor != null;
        }

        // Kiểm tra asset tồn tại và có cấu hình hợp lệ.
        private static T LoadAsset<T>(string relativePath)
            where T : ItemDataSO
        {
            string path = ItemsFolder + relativePath;

            T data = AssetDatabase.LoadAssetAtPath<T>(path);

            if (data == null || !data.IsValid())
            {
                Debug.LogError(
                    $"Asset không hợp lệ: {path}"
                );

                return null;
            }

            return data;
        }

        // ==============================
        // GROUP A - INITIALIZATION
        // ==============================

        private static void TestInitialization()
        {
            Inventory inventory = new Inventory();

            Check(
                inventory.Capacity == 30,
                "A01 - Sức chứa mặc định bằng 30"
            );

            Check(
                inventory.UsedSlots == 0 &&
                inventory.FreeSlots == 30 &&
                inventory.Slots.Count == 0 &&
                !inventory.IsFull,
                "A02 - Hành trang ban đầu trống"
            );

            bool rejected = false;

            try
            {
                new Inventory(0);
            }
            catch (ArgumentOutOfRangeException)
            {
                rejected = true;
            }

            Check(
                rejected,
                "A03 - Từ chối sức chứa bằng 0"
            );

            InventoryResult result =
                InventorySlot.TryCreateItem(
                    herb,
                    20,
                    out InventorySlot slot
                );

            Check(
                result == InventoryResult.Success &&
                slot != null &&
                slot.Quantity == 20,
                "A04 - Tạo slot nguyên liệu"
            );

            Check(
                slot.Data == herb &&
                slot.ItemId == herb.ItemId &&
                slot.Type == ItemType.Material &&
                slot.Equipment == null,
                "A05 - Dữ liệu slot chính xác"
            );

            Check(
                slot.IsStackable &&
                !slot.IsEquipment &&
                !slot.IsFull &&
                slot.RemainingSpace == 79,
                "A06 - Trạng thái stack chính xác"
            );

            Check(
                slot.CanStackWith(herb) &&
                !slot.CanStackWith(flower) &&
                !slot.CanStackWith(potion) &&
                !slot.CanStackWith(null),
                "A07 - Kiểm tra tương thích stack"
            );

            Check(
                InventorySlot.TryCreateItem(
                    herb,
                    100,
                    out InventorySlot invalidSlot
                ) == InventoryResult.InvalidQuantity &&
                invalidSlot == null,
                "A08 - Từ chối slot vượt MaxStack"
            );

            Check(
                InventorySlot.TryCreateItem(
                    sword,
                    1,
                    out InventorySlot wrongTypeSlot
                ) == InventoryResult.InvalidItemType &&
                wrongTypeSlot == null,
                "A09 - Từ chối tạo item slot từ trang bị"
            );

            Check(
                InventorySlot.TryCreateEquipment(
                    null,
                    out InventorySlot emptyEquipment
                ) == InventoryResult.InvalidItem &&
                emptyEquipment == null,
                "A10 - Từ chối trang bị null"
            );
        }

        // ==============================
        // GROUP B - ADD ITEMS
        // ==============================

        private static void TestAddItems()
        {
            Inventory inventory = new Inventory();

            Check(
                inventory.TryAddItem(herb, 20) ==
                    InventoryResult.Success,
                "B01 - Thêm 20 Linh Thảo"
            );

            Check(
                inventory.GetQuantity(herb.ItemId) == 20 &&
                inventory.UsedSlots == 1,
                "B02 - Tổng số lượng và số ô chính xác"
            );

            Check(
                inventory.TryAddItem(herb, 79) ==
                    InventoryResult.Success &&
                inventory.Slots[0].Quantity == 99 &&
                inventory.Slots[0].IsFull,
                "B03 - Gộp stack đến 99"
            );

            Check(
                inventory.TryAddItem(herb, 1) ==
                    InventoryResult.Success &&
                inventory.UsedSlots == 2 &&
                inventory.Slots[1].Quantity == 1,
                "B04 - Tạo ô mới khi stack đầy"
            );

            Check(
                inventory.TryAddItem(herb, 150) ==
                    InventoryResult.Success &&
                inventory.GetQuantity(herb.ItemId) == 250,
                "B05 - Tổng số lượng đạt 250"
            );

            Check(
                inventory.UsedSlots == 3 &&
                inventory.Slots[0].Quantity == 99 &&
                inventory.Slots[1].Quantity == 99 &&
                inventory.Slots[2].Quantity == 52,
                "B06 - Chia stack thành 99, 99, 52"
            );

            Check(
                inventory.TryAddItem(flower, 5) ==
                    InventoryResult.Success &&
                inventory.UsedSlots == 4 &&
                inventory.GetQuantity(flower.ItemId) == 5,
                "B07 - Nguyên liệu khác có ô riêng"
            );

            Check(
                inventory.TryAddItem(potion, 10) ==
                    InventoryResult.Success &&
                inventory.UsedSlots == 5 &&
                inventory.Slots[4].Type ==
                    ItemType.Consumable,
                "B08 - Thêm đan dược"
            );

            Check(
                inventory.HasItem(herb.ItemId, 250) &&
                !inventory.HasItem(herb.ItemId, 251),
                "B09 - Kiểm tra điều kiện đủ số lượng"
            );

            Check(
                inventory.FreeSlots == 25 &&
                !inventory.IsFull,
                "B10 - Cập nhật số ô trống"
            );
        }

        // ==============================
        // GROUP C - REMOVE ITEMS
        // ==============================

        private static void TestRemoveItems()
        {
            Inventory inventory = new Inventory();

            inventory.TryAddItem(herb, 120);
            inventory.TryAddItem(flower, 5);

            Check(
                inventory.TryRemoveItem(
                    herb.ItemId,
                    30
                ) == InventoryResult.Success,
                "C01 - Tiêu hao vật phẩm qua nhiều stack"
            );

            Check(
                inventory.GetQuantity(herb.ItemId) == 90 &&
                inventory.UsedSlots == 2 &&
                inventory.Slots[0].Quantity == 90,
                "C02 - Ưu tiên tiêu hao stack cuối"
            );

            Check(
                inventory.Slots[1].Data == flower &&
                inventory.Slots[1].Quantity == 5,
                "C03 - Không ảnh hưởng vật phẩm khác"
            );

            Check(
                inventory.TryRemoveItem(
                    herb.ItemId,
                    91
                ) == InventoryResult.NotEnoughQuantity,
                "C04 - Từ chối tiêu hao quá số lượng"
            );

            Check(
                inventory.GetQuantity(herb.ItemId) == 90,
                "C05 - Bảo toàn số lượng khi thất bại"
            );

            Check(
                inventory.TryRemoveItem(
                    herb.ItemId,
                    90
                ) == InventoryResult.Success &&
                inventory.UsedSlots == 1 &&
                inventory.Slots[0].Data == flower,
                "C06 - Xóa hết và tự dồn ô"
            );

            Check(
                inventory.TryRemoveItem(
                    herb.ItemId,
                    1
                ) == InventoryResult.ItemNotFound,
                "C07 - Từ chối vật phẩm không tồn tại"
            );

            Check(
                inventory.TryRemoveItem(
                    flower.ItemId,
                    0
                ) == InventoryResult.InvalidQuantity &&
                inventory.TryRemoveItem(
                    flower.ItemId,
                    -1
                ) == InventoryResult.InvalidQuantity,
                "C08 - Từ chối số lượng không dương"
            );

            Check(
                inventory.TryRemoveItem(
                    null,
                    1
                ) == InventoryResult.InvalidItem &&
                inventory.GetQuantity("   ") == 0,
                "C09 - Kiểm tra ItemId không hợp lệ"
            );

            Check(
                inventory.TryRemoveItem(
                    flower.ItemId,
                    5
                ) == InventoryResult.Success &&
                inventory.UsedSlots == 0 &&
                inventory.FreeSlots == 30,
                "C10 - Hành trang trở về trạng thái trống"
            );
        }

        // ==============================
        // GROUP D - CAPACITY
        // ==============================

        private static void TestCapacity()
        {
            Inventory inventory = new Inventory(2);

            inventory.TryAddItem(herb, 95);
            inventory.TryAddItem(flower, 1);

            Check(
                inventory.IsFull &&
                inventory.FreeSlots == 0,
                "D01 - Hành trang đã đầy ô"
            );

            Check(
                inventory.CanAddItem(herb, 4) ==
                    InventoryResult.Success,
                "D02 - Stack hiện có vẫn còn chỗ"
            );

            Check(
                inventory.TryAddItem(herb, 5) ==
                    InventoryResult.InventoryFull,
                "D03 - Từ chối khi thiếu một chỗ"
            );

            Check(
                inventory.GetQuantity(herb.ItemId) == 95 &&
                inventory.GetQuantity(flower.ItemId) == 1 &&
                inventory.UsedSlots == 2,
                "D04 - Không nhận một phần khi thất bại"
            );

            Check(
                inventory.TryAddItem(herb, 4) ==
                    InventoryResult.Success &&
                inventory.GetQuantity(herb.ItemId) == 99,
                "D05 - Nhận vừa đủ sức chứa còn lại"
            );

            Check(
                inventory.TryAddItem(potion, 1) ==
                    InventoryResult.InventoryFull,
                "D06 - Từ chối vật phẩm cần ô mới"
            );

            Check(
                inventory.TryAddItem(null, 1) ==
                    InventoryResult.InvalidItem,
                "D07 - Từ chối dữ liệu null"
            );

            Check(
                inventory.TryAddItem(herb, 0) ==
                    InventoryResult.InvalidQuantity &&
                inventory.TryAddItem(herb, -1) ==
                    InventoryResult.InvalidQuantity,
                "D08 - Từ chối số lượng không dương"
            );

            Check(
                inventory.TryAddItem(sword, 1) ==
                    InventoryResult.InvalidItemType,
                "D09 - Từ chối dùng API item cho trang bị"
            );

            Inventory emptyInventory = new Inventory();

            Check(
                emptyInventory.TryAddItem(
                    herb,
                    int.MaxValue
                ) == InventoryResult.InventoryFull &&
                emptyInventory.UsedSlots == 0,
                "D10 - Xử lý int.MaxValue an toàn"
            );
        }

        // ==============================
        // GROUP E - EQUIPMENT
        // ==============================

        private static void TestEquipment()
        {
            Inventory inventory = new Inventory(2);

            EquipmentInstance swordA =
                CreateEquipment(sword);

            EquipmentInstance swordB =
                CreateEquipment(sword);

            EquipmentInstance armorA =
                CreateEquipment(armor);

            swordA.TryEnhance();
            swordA.TryEnhance();
            swordA.TryEnhance();

            string originalId = swordA.InstanceId;

            Check(
                inventory.TryAddEquipment(swordA) ==
                    InventoryResult.Success,
                "E01 - Thêm trang bị +3"
            );

            InventorySlot slot = inventory.Slots[0];

            Check(
                slot.IsEquipment &&
                !slot.IsStackable &&
                slot.IsFull &&
                slot.Quantity == 1 &&
                slot.RemainingSpace == 0 &&
                !slot.CanStackWith(sword),
                "E02 - Trang bị luôn chiếm một ô"
            );

            Check(
                inventory.ContainsEquipment(originalId) &&
                ReferenceEquals(slot.Equipment, swordA),
                "E03 - Giữ nguyên EquipmentInstance"
            );

            Check(
                inventory.TryAddEquipment(swordA) ==
                    InventoryResult.DuplicateEquipment &&
                inventory.UsedSlots == 1,
                "E04 - Từ chối cùng InstanceId"
            );

            Check(
                inventory.TryAddEquipment(swordB) ==
                    InventoryResult.Success &&
                inventory.UsedSlots == 2 &&
                inventory.GetQuantity(sword.ItemId) == 2,
                "E05 - Hai kiếm cùng loại có hai ô riêng"
            );

            Check(
                inventory.TryAddEquipment(armorA) ==
                    InventoryResult.InventoryFull,
                "E06 - Từ chối trang bị khi túi đầy"
            );

            Check(
                inventory.TryRemoveItem(
                    sword.ItemId,
                    1
                ) == InventoryResult.InvalidItemType,
                "E07 - Không xóa trang bị bằng ItemId"
            );

            InventoryResult result =
                inventory.TryRemoveEquipment(
                    originalId,
                    out EquipmentInstance removed
                );

            Check(
                result == InventoryResult.Success &&
                ReferenceEquals(removed, swordA) &&
                removed.InstanceId == originalId &&
                removed.EnhancementLevel == 3,
                "E08 - Lấy đúng trang bị và giữ cấp +3"
            );

            Check(
                !inventory.ContainsEquipment(originalId) &&
                inventory.ContainsEquipment(
                    swordB.InstanceId
                ) &&
                inventory.UsedSlots == 1,
                "E09 - Không ảnh hưởng trang bị còn lại"
            );

            Check(
                inventory.TryRemoveEquipment(
                    originalId,
                    out EquipmentInstance missing
                ) == InventoryResult.ItemNotFound &&
                missing == null &&
                inventory.TryAddEquipment(null) ==
                    InventoryResult.InvalidItem,
                "E10 - Từ chối trang bị không tồn tại hoặc null"
            );
        }

        // ==============================
        // GROUP F - EVENTS
        // ==============================

        private static void TestEvents()
        {
            Inventory inventory = new Inventory(3);

            int eventCount = 0;

            int quantityAtEvent = 0;

            Action handler = () =>
            {
                eventCount++;

                quantityAtEvent =
                    inventory.GetQuantity(herb.ItemId);
            };

            inventory.OnInventoryChanged += handler;

            try
            {
                inventory.CanAddItem(herb, 250);

                inventory.HasItem(herb.ItemId);

                Check(
                    eventCount == 0,
                    "F01 - Truy vấn không phát event"
                );

                inventory.TryAddItem(herb, 250);

                Check(
                    eventCount == 1 &&
                    inventory.UsedSlots == 3,
                    "F02 - Thêm ba stack phát một event"
                );

                Check(
                    quantityAtEvent == 250,
                    "F03 - Event nhận trạng thái hoàn chỉnh"
                );

                inventory.TryAddItem(herb, 48);

                Check(
                    eventCount == 1 &&
                    inventory.GetQuantity(herb.ItemId) ==
                        250,
                    "F04 - Thêm thất bại không phát event"
                );

                inventory.TryRemoveItem(
                    herb.ItemId,
                    251
                );

                Check(
                    eventCount == 1 &&
                    inventory.GetQuantity(herb.ItemId) ==
                        250,
                    "F05 - Xóa thất bại không phát event"
                );

                inventory.TryRemoveItem(
                    herb.ItemId,
                    151
                );

                Check(
                    eventCount == 2 &&
                    quantityAtEvent == 99 &&
                    inventory.UsedSlots == 1,
                    "F06 - Xóa nhiều stack phát một event"
                );

                EquipmentInstance equipment =
                    CreateEquipment(sword);

                inventory.TryAddEquipment(equipment);

                Check(
                    eventCount == 3,
                    "F07 - Thêm trang bị phát một event"
                );

                inventory.TryAddEquipment(equipment);

                Check(
                    eventCount == 3,
                    "F08 - Trang bị trùng không phát event"
                );

                inventory.TryRemoveEquipment(
                    equipment.InstanceId,
                    out EquipmentInstance removed
                );

                Check(
                    eventCount == 4 &&
                    ReferenceEquals(removed, equipment),
                    "F09 - Lấy trang bị phát một event"
                );
            }
            finally
            {
                inventory.OnInventoryChanged -= handler;
            }

            inventory.TryAddItem(flower, 1);

            Check(
                eventCount == 4 &&
                inventory.GetQuantity(flower.ItemId) == 1,
                "F10 - Hủy đăng ký event thành công"
            );
        }

        // ==============================
        // TEST HELPERS
        // ==============================

        // Tạo trang bị runtime phục vụ kiểm thử.
        private static EquipmentInstance CreateEquipment(
            EquipmentDataSO data)
        {
            if (!EquipmentInstance.TryCreate(
                    data,
                    out EquipmentInstance equipment))
            {
                throw new InvalidOperationException(
                    $"Không thể tạo trang bị: {data.name}"
                );
            }

            return equipment;
        }

        // Tách lỗi từng nhóm để các nhóm khác vẫn tiếp tục.
        private static void RunGroup(
            string groupName,
            Action testGroup)
        {
            try
            {
                testGroup();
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

        // Ghi nhận kết quả và chỉ in những test thất bại.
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

        // In kết quả tổng hợp.
        private static void PrintSummary()
        {
            int failedTests = totalTests - passedTests;

            string summary =
                "===== INVENTORY TEST RESULT =====\n" +
                $"Passed: {passedTests}/{totalTests}\n" +
                $"Failed: {failedTests}";

            if (failedTests == 0 && totalTests == 60)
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