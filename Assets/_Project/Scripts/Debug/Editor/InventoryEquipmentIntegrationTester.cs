// [NEW] InventoryEquipmentIntegrationTester.cs

using System;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;
using UnityEditor;
using UnityEngine;

namespace GiangHoKy.Testing
{
    // Kiểm thử tích hợp hành trang, trang bị và nhân vật.
    public static class InventoryEquipmentIntegrationTester
    {
        private const string DataFolder =
            "Assets/_Project/Data/";

        private const string EquipmentFolder =
            "Items/Equipment/Item_";

        private const int ExpectedTests = 25;

        private static CharacterDataSO playerData;
        private static EnemyDataSO enemyData;
        private static CombatConfigSO combatConfig;

        private static EquipmentDataSO sword;
        private static EquipmentDataSO rareSword;
        private static EquipmentDataSO armor;
        private static EquipmentDataSO rareArmor;
        private static EquipmentDataSO accessory;
        private static EquipmentDataSO rareAccessory;

        private static int passedTests;
        private static int totalTests;

        // ==============================
        // RUN ALL TESTS
        // ==============================

        [MenuItem("Giang Ho Ky/Testing/Run Inventory Equipment Integration Tests")]
        private static void RunAllTests()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Hãy thoát Play Mode.");
                return;
            }

            passedTests = 0;
            totalTests = 0;

            Debug.Log("===== INTEGRATION TEST START =====");

            try
            {
                LoadAssets();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return;
            }

            RunGroup("A", TestInitialization);
            RunGroup("B", TestStats);
            RunGroup("C", TestResources);
            RunGroup("D", TestEvents);
            RunGroup("E", TestCombat);

            int failedTests = totalTests - passedTests;

            string summary =
                "===== INTEGRATION TEST RESULT =====\n" +
                $"Passed: {passedTests}/{totalTests}\n" +
                $"Failed: {failedTests}";

            if (failedTests == 0 &&
                totalTests == ExpectedTests)
            {
                Debug.Log(summary);
            }
            else
            {
                Debug.LogError(summary);
            }
        }

        // ==============================
        // LOAD ASSETS
        // ==============================

        // Đọc trực tiếp cấu hình hiện có trong project.
        private static void LoadAssets()
        {
            playerData = Load<CharacterDataSO>(
                "Characters/Player_BaseData"
            );

            enemyData = Load<EnemyDataSO>(
                "Enemies/Enemy_HuyetLang"
            );

            combatConfig = Load<CombatConfigSO>(
                "Configs/CombatConfig"
            );

            sword = LoadEquipment("ThanhPhongKiem");
            rareSword = LoadEquipment("XichDiemKiem");

            armor = LoadEquipment("BoY");
            rareArmor = LoadEquipment("HuyenThietGiap");

            accessory = LoadEquipment("ThanhNgocBoi");
            rareAccessory = LoadEquipment("ThienLinhChau");
        }

        private static T Load<T>(string path)
            where T : ScriptableObject
        {
            string fullPath = DataFolder + path + ".asset";

            T asset = AssetDatabase.LoadAssetAtPath<T>(
                fullPath
            );

            if (asset == null)
            {
                throw new InvalidOperationException(
                    $"Không tìm thấy asset: {fullPath}"
                );
            }

            return asset;
        }

        private static EquipmentDataSO LoadEquipment(
            string name)
        {
            EquipmentDataSO data =
                Load<EquipmentDataSO>(
                    EquipmentFolder + name
                );

            if (!data.IsValid())
            {
                throw new InvalidOperationException(
                    $"Trang bị không hợp lệ: {name}"
                );
            }

            return data;
        }

        // ==============================
        // GROUP A - INITIALIZATION
        // ==============================

        private static void TestInitialization()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            Check(
                player.Inventory != null &&
                player.Inventory.Capacity == 30 &&
                player.Inventory.UsedSlots == 0,
                "A01 - Hành trang mặc định 30 ô"
            );

            Check(
                player.Equipment != null &&
                ReferenceEquals(
                    player.Equipment,
                    player.Inventory.Equipment
                ),
                "A02 - Dùng chung EquipmentSystem"
            );

            Check(
                player.Equipment.Weapon == null &&
                player.Equipment.Armor == null &&
                player.Equipment.Accessory == null,
                "A03 - Ba vị trí trang bị ban đầu trống"
            );

            Check(
                HasStats(player, 100, 50, 15, 5) &&
                player.Stats.CurrentHP == 100 &&
                player.Stats.CurrentMP == 50,
                "A04 - Chỉ số ban đầu chính xác"
            );

            Check(
                player.Wallet != null &&
                player.Wallet.Silver == 0 &&
                player.Wallet.Orb == 0,
                "A05 - Ví tiền khởi tạo chính xác"
            );
        }

        // ==============================
        // GROUP B - EQUIPMENT STATS
        // ==============================

        private static void TestStats()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            CharacterStats originalStats = player.Stats;

            EquipmentInstance first = Equip(player, sword);

            Check(
                HasStats(player, 100, 50, 20, 5),
                "B01 - Thanh Phong Kiếm cộng 5 ATK"
            );

            Equip(player, armor);
            Equip(player, accessory);

            Check(
                HasStats(player, 115, 65, 22, 8),
                "B02 - Tổng chỉ số bộ trang bị thứ nhất"
            );

            EquipmentInstance second = Equip(player, rareSword);

            Equip(player, rareArmor);
            Equip(player, rareAccessory);

            Check(
                HasStats(player, 160, 75, 31, 15) &&
                ReferenceEquals(originalStats, player.Stats),
                "B03 - Đổi đủ bộ và giữ instance Stats"
            );

            // Đổi liên tục để phát hiện lỗi cộng dồn.
            bool consistent = true;

            for (int i = 0; i < 20; i++)
            {
                RequireSuccess(
                    player.Equipment.TryEquip(first.InstanceId)
                );

                consistent &= HasStats(
                    player, 160, 75, 24, 15
                );

                RequireSuccess(
                    player.Equipment.TryEquip(second.InstanceId)
                );

                consistent &= HasStats(
                    player, 160, 75, 31, 15
                );
            }

            Check(
                consistent &&
                player.Inventory.UsedSlots == 3,
                "B04 - Đổi 40 lần không cộng dồn hoặc mất đồ"
            );

            Unequip(player, EquipmentSlot.Weapon);
            Unequip(player, EquipmentSlot.Armor);
            Unequip(player, EquipmentSlot.Accessory);

            Check(
                HasStats(player, 100, 50, 15, 5) &&
                player.Inventory.UsedSlots == 6,
                "B05 - Tháo toàn bộ trở về chỉ số gốc"
            );
        }

        // ==============================
        // GROUP C - HP AND MP
        // ==============================

        private static void TestResources()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            CharacterStats stats = player.Stats;

            stats.TakeDamage(20);
            stats.TrySpendMP(15);

            Equip(player, rareArmor);
            Equip(player, rareAccessory);

            Check(
                stats.CurrentHP == 80 &&
                stats.MaxHP == 160 &&
                stats.CurrentMP == 35 &&
                stats.MaxMP == 75,
                "C01 - Tăng giới hạn không hồi miễn phí"
            );

            stats.RestoreFull();

            Check(
                stats.CurrentHP == 160 &&
                stats.CurrentMP == 75,
                "C02 - Hồi đầy theo giới hạn mới"
            );

            Unequip(player, EquipmentSlot.Accessory);

            Check(
                stats.CurrentHP == 135 &&
                stats.MaxHP == 135 &&
                stats.CurrentMP == 50 &&
                stats.MaxMP == 50,
                "C03 - Giảm giới hạn và clamp HP/MP"
            );

            stats.TakeDamage(100);
            stats.TrySpendMP(20);

            Unequip(player, EquipmentSlot.Armor);

            Check(
                stats.CurrentHP == 35 &&
                stats.CurrentMP == 30 &&
                stats.MaxHP == 100,
                "C04 - Giữ tài nguyên dưới giới hạn mới"
            );

            stats.TakeDamage(999);

            Equip(player, armor);
            Equip(player, accessory);

            Check(
                stats.IsDead &&
                stats.CurrentHP == 0 &&
                stats.CurrentMP == 30 &&
                stats.MaxHP == 115 &&
                stats.MaxMP == 65,
                "C05 - Đổi trang bị không hồi sinh"
            );
        }

        // ==============================
        // GROUP D - EVENTS AND DATA
        // ==============================

        private static void TestEvents()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            CharacterStats stats = player.Stats;
            Wallet wallet = player.Wallet;

            if (!wallet.TryAdd(500, 20))
            {
                throw new InvalidOperationException(
                    "Không khởi tạo được ví kiểm thử."
                );
            }

            EquipmentInstance weapon = Add(player, sword);
            EquipmentInstance body = Add(player, rareArmor);
            EquipmentInstance ring = Add(player, rareAccessory);

            int hpEvents = 0;
            int mpEvents = 0;
            int equipmentEvents = 0;
            int inventoryEvents = 0;

            string order = "";

            bool validPayload = true;
            bool consistent = true;

            void HandleHP(int current, int max)
            {
                hpEvents++;

                validPayload &=
                    current == stats.CurrentHP &&
                    max == stats.MaxHP;
            }

            void HandleMP(int current, int max)
            {
                mpEvents++;

                validPayload &=
                    current == stats.CurrentMP &&
                    max == stats.MaxMP;
            }

            void HandleEquipment()
            {
                equipmentEvents++;
                order += "E";

                if (player.Equipment.Accessory == ring)
                {
                    consistent &= HasStats(
                        player, 160, 75, 24, 15
                    );

                    consistent &=
                        !player.Inventory.ContainsEquipment(
                            ring.InstanceId
                        );
                }
            }

            void HandleInventory()
            {
                inventoryEvents++;
                order += "I";
            }

            stats.OnHPChanged += HandleHP;
            stats.OnMPChanged += HandleMP;

            player.Equipment.OnEquipmentChanged +=
                HandleEquipment;

            player.Inventory.OnInventoryChanged +=
                HandleInventory;

            try
            {
                RequireSuccess(
                    player.Equipment.TryEquip(weapon.InstanceId)
                );

                Check(
                    hpEvents == 0 &&
                    mpEvents == 0 &&
                    stats.Attack == 20,
                    "D01 - Đổi ATK không phát event HP/MP"
                );

                RequireSuccess(
                    player.Equipment.TryEquip(body.InstanceId)
                );

                Check(
                    hpEvents == 1 &&
                    mpEvents == 0 &&
                    stats.MaxHP == 135,
                    "D02 - Tăng MaxHP phát đúng một event"
                );

                RequireSuccess(
                    player.Equipment.TryEquip(ring.InstanceId)
                );

                Check(
                    hpEvents == 2 &&
                    mpEvents == 1 &&
                    validPayload &&
                    consistent &&
                    order == "EIEIEI",
                    "D03 - Event đúng dữ liệu và thứ tự"
                );

                InventoryResult result =
                    player.Equipment.TryEquip(ring.InstanceId);

                Check(
                    result == InventoryResult.DuplicateEquipment &&
                    hpEvents == 2 &&
                    mpEvents == 1 &&
                    equipmentEvents == 3 &&
                    inventoryEvents == 3 &&
                    HasStats(player, 160, 75, 24, 15),
                    "D04 - Giao dịch lỗi giữ nguyên trạng thái"
                );

                Check(
                    ReferenceEquals(player.Wallet, wallet) &&
                    wallet.Silver == 500 &&
                    wallet.Orb == 20 &&
                    playerData.MaxHP == 100 &&
                    playerData.MaxMP == 50 &&
                    playerData.Attack == 15 &&
                    playerData.Defense == 5,
                    "D05 - Bảo toàn ví và dữ liệu gốc"
                );
            }
            finally
            {
                stats.OnHPChanged -= HandleHP;
                stats.OnMPChanged -= HandleMP;

                player.Equipment.OnEquipmentChanged -=
                    HandleEquipment;

                player.Inventory.OnInventoryChanged -=
                    HandleInventory;
            }
        }

        // ==============================
        // GROUP E - COMBAT INTEGRATION
        // ==============================

        private static void TestCombat()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            CharacterStats originalStats = player.Stats;

            Equip(player, rareSword);
            Equip(player, rareArmor);
            Equip(player, rareAccessory);

            player.Stats.RestoreFull();

            CombatSystem combat = new CombatSystem(combatConfig);

            bool started = combat.StartCombat(
                player.Stats,
                enemyData
            );

            Check(
                started &&
                ReferenceEquals(combat.Player, originalStats) &&
                ReferenceEquals(combat.Player, player.Stats),
                "E01 - Combat dùng chung CharacterStats"
            );

            Check(
                combat.Player.MaxHP == 160 &&
                combat.Player.MaxMP == 75 &&
                combat.Player.Attack == 31 &&
                combat.Player.Defense == 15,
                "E02 - Combat nhận đủ bonus trang bị"
            );

            int enemyHP = combat.Enemy.CurrentHP;

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.NormalAttack
                );

            Check(
                result == CombatActionResult.Success &&
                combat.LastPlayerDamage == 30 &&
                combat.Enemy.CurrentHP == enemyHP - 30,
                "E03 - Đánh Huyết Lang gây 30 sát thương"
            );

            bool resolved = combat.ResolveEnemyTurn();

            Check(
                resolved &&
                combat.LastEnemyDamage == 9 &&
                player.Stats.CurrentHP == 151,
                "E04 - DEF trang bị giảm sát thương nhận"
            );

            CombatSystem nextCombat =
                new CombatSystem(combatConfig);

            bool nextStarted = nextCombat.StartCombat(
                player.Stats,
                enemyData
            );

            Check(
                nextStarted &&
                ReferenceEquals(nextCombat.Player, originalStats) &&
                nextCombat.Player.CurrentHP == 151 &&
                HasStats(player, 160, 75, 31, 15) &&
                player.Inventory.UsedSlots == 0 &&
                player.Equipment.Weapon != null &&
                player.Equipment.Armor != null &&
                player.Equipment.Accessory != null,
                "E05 - Trận mới giữ HP và trang bị"
            );
        }

        // ==============================
        // HELPERS
        // ==============================

        // Kiểm tra chỉ số tổng của nhân vật.
        private static bool HasStats(
            PlayerRuntime player,
            int maxHP,
            int maxMP,
            int attack,
            int defense)
        {
            CharacterStats stats = player.Stats;

            return stats.MaxHP == maxHP &&
                   stats.MaxMP == maxMP &&
                   stats.Attack == attack &&
                   stats.Defense == defense;
        }

        // Tạo trang bị +0 và thêm vào hành trang.
        private static EquipmentInstance Add(
            PlayerRuntime player,
            EquipmentDataSO data)
        {
            if (!EquipmentInstance.TryCreate(
                    data,
                    out EquipmentInstance equipment))
            {
                throw new InvalidOperationException(
                    $"Không tạo được trang bị: {data.name}"
                );
            }

            RequireSuccess(
                player.Inventory.TryAddEquipment(equipment)
            );

            return equipment;
        }

        // Tạo, thêm vào hành trang và mặc trang bị.
        private static EquipmentInstance Equip(
            PlayerRuntime player,
            EquipmentDataSO data)
        {
            EquipmentInstance equipment = Add(player, data);

            RequireSuccess(
                player.Equipment.TryEquip(equipment.InstanceId)
            );

            return equipment;
        }

        // Tháo trang bị về hành trang.
        private static void Unequip(
            PlayerRuntime player,
            EquipmentSlot slot)
        {
            RequireSuccess(
                player.Equipment.TryUnequip(slot)
            );
        }

        // Dừng nhóm nếu dữ liệu chuẩn bị không hợp lệ.
        private static void RequireSuccess(
            InventoryResult result)
        {
            if (result != InventoryResult.Success)
            {
                throw new InvalidOperationException(
                    $"Giao dịch thất bại: {result}"
                );
            }
        }

        // Tách lỗi từng nhóm để tiếp tục nhóm còn lại.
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

        // Ghi nhận kết quả kiểm thử.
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