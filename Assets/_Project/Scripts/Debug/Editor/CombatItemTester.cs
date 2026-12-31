// [NEW] CombatItemTester.cs

using System;
using UnityEditor;
using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;

namespace GiangHoKy.Testing
{
    public static class CombatItemTester
    {
        private const string Root = "Assets/_Project/Data/";

        private static CharacterDataSO playerData;
        private static EnemyDataSO wolf;
        private static CombatConfigSO config;

        private static ConsumableDataSO hpPill;
        private static ConsumableDataSO mpPill;
        private static ConsumableDataSO attackPill;
        private static ConsumableDataSO defensePill;
        private static ConsumableDataSO breakthroughPill;

        private static int passed;
        private static int failed;

        [MenuItem("Giang Ho Ky/Testing/Run Combat Item Tests")]
        public static void RunTests()
        {
            passed = 0;
            failed = 0;

            try
            {
                playerData = Load<CharacterDataSO>(
                    "Characters/Player_BaseData.asset"
                );

                wolf = Load<EnemyDataSO>(
                    "Enemies/Enemy_HuyetLang.asset"
                );

                config = Load<CombatConfigSO>(
                    "Configs/CombatConfig.asset"
                );

                hpPill = LoadPill("Item_HoiHuyetDan");
                mpPill = LoadPill("Item_HoiLinhDan");
                attackPill = LoadPill("Item_CuongLucDan");
                defensePill = LoadPill("Item_HoTheDan");
                breakthroughPill = LoadPill("Item_PhaCanhDan");

                TestConfiguration();
                TestHPRecovery();
                TestMPRecovery();
                TestRecoveryClamp();
                TestFullResources();
                TestInvalidItems();
                TestInvalidPlayer();
                TestTurnRestrictions();
                TestStackConsumption();
                TestRepeatedCallback();
                TestFinishedCombat();
                TestRewardCompatibility();
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogException(exception);
            }

            string summary =
                $"[CombatItemTester] PASS {passed}/" +
                $"{passed + failed} | FAIL {failed}";

            if (failed == 0)
            {
                Debug.Log(summary);
            }
            else
            {
                Debug.LogError(summary);
            }
        }

        private static T Load<T>(string path)
            where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(
                Root + path
            );

            if (asset == null)
            {
                throw new InvalidOperationException(
                    $"Không tìm thấy {Root}{path}"
                );
            }

            return asset;
        }

        private static ConsumableDataSO LoadPill(string name)
        {
            return Load<ConsumableDataSO>(
                $"Items/Consumables/{name}.asset"
            );
        }

        // Tạo trận độc lập cho mỗi nhóm test.
        private static CombatSystem NewBattle(
            out PlayerRuntime player)
        {
            player = new PlayerRuntime(playerData);

            CombatSystem combat = new CombatSystem(config);

            if (!combat.StartCombat(player.Stats, wolf))
            {
                throw new InvalidOperationException(
                    "Không thể tạo trận kiểm thử."
                );
            }

            return combat;
        }

        private static void Add(
            PlayerRuntime player,
            ConsumableDataSO item,
            int quantity = 1)
        {
            InventoryResult result =
                player.Inventory.TryAddItem(item, quantity);

            if (result != InventoryResult.Success)
            {
                throw new InvalidOperationException(
                    $"Không thể thêm {item.ItemName}: {result}"
                );
            }
        }

        private static int Count(
            PlayerRuntime player,
            ConsumableDataSO item)
        {
            return player.Inventory.GetQuantity(item.ItemId);
        }

        private static void TestConfiguration()
        {
            Check(
                hpPill.IsValid() &&
                hpPill.CanUseInCombat &&
                hpPill.HPRecoveryPercent == 30 &&
                hpPill.MPRecoveryPercent == 0,
                "01. Cấu hình Hồi Huyết Đan"
            );

            Check(
                mpPill.IsValid() &&
                mpPill.CanUseInCombat &&
                mpPill.MPRecoveryPercent == 40 &&
                mpPill.HPRecoveryPercent == 0,
                "02. Cấu hình Hồi Linh Đan"
            );

            Check(
                (int)PlayerActionType.Escape == 3 &&
                (int)PlayerActionType.Item == 4,
                "03. Bảo toàn giá trị enum"
            );
        }

        private static void TestHPRecovery()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill, 2);

            player.Stats.TakeDamage(60);

            Check(
                combat.CanUseItem(player, hpPill) ==
                CombatActionResult.Success,
                "04. Cho phép sử dụng khi thiếu HP"
            );

            Check(
                player.Stats.CurrentHP == 40 &&
                Count(player, hpPill) == 2 &&
                combat.State == CombatState.PlayerTurn,
                "05. CanUseItem không thay đổi dữ liệu"
            );

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.Success,
                "06. Sử dụng Hồi Huyết Đan"
            );

            Check(
                player.Stats.CurrentHP == 70 &&
                combat.LastHPRecovered == 30,
                "07. Hồi đúng 30 HP"
            );

            Check(
                player.Stats.CurrentMP == 50 &&
                combat.LastMPRecovered == 0,
                "08. Không thay đổi MP"
            );

            Check(
                Count(player, hpPill) == 1 &&
                combat.LastUsedItem == hpPill,
                "09. Tiêu hao đúng một viên"
            );

            Check(
                combat.State == CombatState.EnemyTurn &&
                combat.TurnCount == 1 &&
                combat.LastPlayerDamage == 0 &&
                !combat.IsPlayerGuarding,
                "10. Chuyển đúng sang EnemyTurn"
            );

            combat.ResolveEnemyTurn();

            Check(
                combat.State == CombatState.PlayerTurn &&
                combat.TurnCount == 2 &&
                player.Stats.CurrentHP == 59,
                "11. Enemy phản công và chuyển lượt"
            );
        }

        private static void TestMPRecovery()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, mpPill);

            player.Stats.TrySpendMP(40);

            Check(
                combat.TryUseItem(player, mpPill) ==
                CombatActionResult.Success,
                "12. Sử dụng Hồi Linh Đan"
            );

            Check(
                player.Stats.CurrentMP == 30 &&
                combat.LastMPRecovered == 20 &&
                combat.LastHPRecovered == 0,
                "13. Hồi đúng 40% MaxMP"
            );

            Check(
                player.Stats.CurrentHP == 100 &&
                Count(player, mpPill) == 0 &&
                player.Inventory.UsedSlots == 0,
                "14. Dùng viên cuối và giải phóng ô"
            );

            Check(
                combat.LastUsedItem == mpPill &&
                combat.State == CombatState.EnemyTurn,
                "15. Hồi MP tiêu hao một lượt"
            );
        }

        private static void TestRecoveryClamp()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill);

            player.Stats.TakeDamage(5);

            combat.TryUseItem(player, hpPill);

            Check(
                player.Stats.CurrentHP == 100 &&
                combat.LastHPRecovered == 5,
                "16. Hồi đúng 5 HP còn thiếu"
            );

            combat = NewBattle(out player);

            Add(player, mpPill);

            player.Stats.TrySpendMP(3);

            combat.TryUseItem(player, mpPill);

            Check(
                player.Stats.CurrentMP == 50 &&
                combat.LastMPRecovered == 3,
                "17. Hồi đúng 3 MP còn thiếu"
            );
        }

        private static void TestFullResources()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill);
            Add(player, mpPill);

            int events = 0;

            player.Inventory.OnInventoryChanged +=
                () => events++;

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.NoRecoveryNeeded,
                "18. HP đầy từ chối Hồi Huyết Đan"
            );

            Check(
                combat.TryUseItem(player, mpPill) ==
                CombatActionResult.NoRecoveryNeeded,
                "19. MP đầy từ chối Hồi Linh Đan"
            );

            Check(
                Count(player, hpPill) == 1 &&
                Count(player, mpPill) == 1 &&
                events == 0,
                "20. Không mất thuốc hoặc phát Inventory event"
            );

            Check(
                combat.State == CombatState.PlayerTurn &&
                combat.TurnCount == 1 &&
                combat.LastUsedItem == null,
                "21. Không mất lượt khi từ chối"
            );

            player.Stats.TakeDamage(20);

            Check(
                combat.TryUseItem(player, mpPill) ==
                CombatActionResult.NoRecoveryNeeded,
                "22. Thiếu HP không cho dùng thuốc hồi MP đầy"
            );
        }

        private static void TestInvalidItems()
        {
            CombatSystem combat = NewBattle(out var player);

            player.Stats.TakeDamage(30);

            Check(
                combat.TryUseItem(player, null) ==
                CombatActionResult.InvalidItem,
                "23. Từ chối vật phẩm null"
            );

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.ItemNotFound,
                "24. Từ chối thuốc không có trong túi"
            );

            Add(player, attackPill);
            Add(player, defensePill);
            Add(player, breakthroughPill);

            Check(
                combat.TryUseItem(player, attackPill) ==
                CombatActionResult.ItemNotAllowed,
                "25. Chưa cho phép Cường Lực Đan"
            );

            Check(
                combat.TryUseItem(player, defensePill) ==
                CombatActionResult.ItemNotAllowed,
                "26. Chưa cho phép Hộ Thể Đan"
            );

            Check(
                combat.TryUseItem(player, breakthroughPill) ==
                CombatActionResult.ItemNotAllowed,
                "27. Không cho dùng Phá Cảnh Đan"
            );

            Check(
                player.Inventory.UsedSlots == 3 &&
                player.Stats.CurrentHP == 70 &&
                combat.State == CombatState.PlayerTurn,
                "28. Vật phẩm bị từ chối giữ nguyên dữ liệu"
            );

            Check(
                combat.TryPerformPlayerAction(
                    PlayerActionType.Item
                ) == CombatActionResult.InvalidItem,
                "29. Không dùng Item khi chưa chọn thuốc"
            );
        }

        private static void TestInvalidPlayer()
        {
            CombatSystem combat = NewBattle(out var player);

            PlayerRuntime other = new PlayerRuntime(playerData);

            Add(other, hpPill);

            player.Stats.TakeDamage(50);

            Check(
                combat.TryUseItem(null, hpPill) ==
                CombatActionResult.InvalidPlayer,
                "30. Từ chối Player null"
            );

            Check(
                combat.TryUseItem(other, hpPill) ==
                CombatActionResult.InvalidPlayer,
                "31. Không sử dụng Inventory của Player khác"
            );

            Check(
                Count(other, hpPill) == 1 &&
                player.Stats.CurrentHP == 50 &&
                combat.State == CombatState.PlayerTurn,
                "32. Không thay đổi dữ liệu hai Player"
            );
        }

        private static void TestTurnRestrictions()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill, 2);

            player.Stats.TakeDamage(70);

            combat.TryUseItem(player, hpPill);

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.InvalidState,
                "33. Không dùng hai thuốc trong cùng lượt"
            );

            Check(
                Count(player, hpPill) == 1 &&
                player.Stats.CurrentHP == 60 &&
                combat.LastHPRecovered == 30,
                "34. Lần bị từ chối không ghi đè kết quả"
            );

            Check(
                combat.TryPerformPlayerAction(
                    PlayerActionType.NormalAttack
                ) == CombatActionResult.InvalidState,
                "35. Không tấn công thêm sau khi dùng thuốc"
            );

            combat.ResolveEnemyTurn();

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.Success &&
                Count(player, hpPill) == 0,
                "36. Lượt tiếp theo có thể sử dụng tiếp"
            );
        }

        private static void TestStackConsumption()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill, 100);

            player.Stats.TakeDamage(40);

            Check(
                player.Inventory.UsedSlots == 2,
                "37. 100 viên sử dụng hai stack"
            );

            int events = 0;

            player.Inventory.OnInventoryChanged +=
                () => events++;

            combat.TryUseItem(player, hpPill);

            Check(
                Count(player, hpPill) == 99 &&
                player.Inventory.UsedSlots == 1 &&
                events == 1,
                "38. Tiêu hao stack cuối và phát một event"
            );
        }

        private static void TestRepeatedCallback()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill, 3);

            player.Stats.TakeDamage(80);

            CombatActionResult nestedItem =
                CombatActionResult.Success;

            CombatActionResult nestedAttack =
                CombatActionResult.Success;

            int calls = 0;

            player.Inventory.OnInventoryChanged += () =>
            {
                calls++;

                if (calls > 1)
                {
                    return;
                }

                nestedItem = combat.TryUseItem(player, hpPill);

                nestedAttack = combat.TryPerformPlayerAction(
                    PlayerActionType.NormalAttack
                );
            };

            combat.TryUseItem(player, hpPill);

            Check(
                nestedItem == CombatActionResult.InvalidState &&
                nestedAttack == CombatActionResult.InvalidState,
                "39. Chặn hành động lặp từ callback"
            );

            Check(
                calls == 1 &&
                Count(player, hpPill) == 2 &&
                player.Stats.CurrentHP == 50 &&
                combat.Enemy.CurrentHP == 45,
                "40. Không nhân đôi hiệu ứng hoặc tiêu hao"
            );
        }

        private static void TestFinishedCombat()
        {
            CombatSystem combat = NewBattle(out var player);

            Add(player, hpPill);

            player.Stats.TakeDamage(30);

            combat.TryPerformPlayerAction(
                PlayerActionType.Escape
            );

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.InvalidState &&
                Count(player, hpPill) == 1,
                "41. Không dùng thuốc sau khi rút lui"
            );

            combat = NewBattle(out player);

            Add(player, hpPill);

            player.Stats.TakeDamage(99);

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            combat.ResolveEnemyTurn();

            Check(
                combat.State == CombatState.Defeat &&
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.InvalidState &&
                player.Stats.CurrentHP == 0 &&
                Count(player, hpPill) == 1,
                "42. Không hồi sinh bằng thuốc"
            );
        }

        // Kiểm tra tương thích giữa dùng thuốc và phần thưởng.
        private static void TestRewardCompatibility()
        {
            PlayerRuntime player = new PlayerRuntime(playerData);

            CombatSystem combat = new CombatSystem(config);

            using var rewards = new CombatRewardSession(
                combat,
                new System.Random(123)
            );

            Add(player, hpPill, 2);

            rewards.StartCombat(player, wolf);

            player.Stats.TakeDamage(30);

            combat.TryUseItem(player, hpPill);

            combat.ResolveEnemyTurn();

            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            Check(
                combat.LastUsedItem == null &&
                combat.LastHPRecovered == 0,
                "43. Hành động mới xóa kết quả dùng thuốc cũ"
            );

            combat.ResolveEnemyTurn();

            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            Check(
                combat.State == CombatState.Victory &&
                rewards.HasPendingReward,
                "44. Chiến thắng sau khi dùng thuốc vẫn tạo thưởng"
            );

            Check(
                combat.TryUseItem(player, hpPill) ==
                CombatActionResult.InvalidState &&
                Count(player, hpPill) == 1,
                "45. Không dùng thuốc sau chiến thắng"
            );

            Check(
                rewards.TryClaim() == RewardClaimResult.Success &&
                player.Wallet.Silver == 30 &&
                player.Wallet.Orb == 15,
                "46. Nhận thưởng đúng sau trận dùng thuốc"
            );

            Check(
                rewards.TryClaim() ==
                RewardClaimResult.AlreadyClaimed,
                "47. Không nhận trùng thưởng"
            );

            Check(
                rewards.StartCombat(player, wolf) &&
                combat.LastUsedItem == null &&
                combat.LastHPRecovered == 0 &&
                combat.LastMPRecovered == 0 &&
                Count(player, hpPill) == 1,
                "48. Trận mới reset kết quả và giữ thuốc còn lại"
            );
        }

        private static void Check(bool condition, string name)
        {
            if (condition)
            {
                passed++;
                Debug.Log($"[PASS] {name}");
            }
            else
            {
                failed++;
                Debug.LogError($"[FAIL] {name}");
            }
        }
    }
}