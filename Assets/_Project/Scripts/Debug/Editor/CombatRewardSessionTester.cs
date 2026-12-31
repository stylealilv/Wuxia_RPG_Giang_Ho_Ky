// [NEW] CombatRewardSessionTester.cs

using System;
using UnityEditor;
using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;

namespace GiangHoKy.Testing
{
    public static class CombatRewardSessionTester
    {
        private const string Root = "Assets/_Project/Data/";

        private static CharacterDataSO playerData;
        private static EnemyDataSO wolf;
        private static EnemyDataSO golem;
        private static CombatConfigSO config;
        private static MaterialDataSO flower;

        private static int passed;
        private static int failed;

        // Random có thể kiểm soát để test hai biên.
        private sealed class TestRandom : System.Random
        {
            private readonly bool maximum;

            public int Calls { get; private set; }

            public TestRandom(bool maximum)
            {
                this.maximum = maximum;
            }

            public override int Next(int minValue, int maxValue)
            {
                Calls++;

                return maximum ? maxValue - 1 : minValue;
            }
        }

        [MenuItem("Giang Ho Ky/Testing/Run Combat Reward Session Tests")]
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

                golem = Load<EnemyDataSO>(
                    "Enemies/Enemy_ThachYeu.asset"
                );

                config = Load<CombatConfigSO>(
                    "Configs/CombatConfig.asset"
                );

                flower = Load<MaterialDataSO>(
                    "Items/Materials/Item_LinhHoa.asset"
                );

                TestConfiguration();
                TestVictory();
                TestMaximumRoll();
                TestEscape();
                TestDefeat();
                TestPendingReward();
                TestNewBattle();
                TestWalletOverflow();
                TestDispose();
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogException(exception);
            }

            string result =
                $"[CombatRewardSessionTester] PASS " +
                $"{passed}/{passed + failed} | FAIL {failed}";

            if (failed == 0)
            {
                Debug.Log(result);
            }
            else
            {
                Debug.LogError(result);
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

        // Kiểm tra cấu hình hai Enemy.
        private static void TestConfiguration()
        {
            Check(
                wolf.HasValidRewards() &&
                wolf.SilverReward == 30 &&
                wolf.OrbReward == 15 &&
                wolf.LootCount == 3,
                "01. Cấu hình Huyết Lang"
            );

            Check(
                golem.HasValidRewards() &&
                golem.SilverReward == 50 &&
                golem.OrbReward == 25 &&
                golem.LootCount == 3,
                "02. Cấu hình Thạch Yêu"
            );

            Check(
                Match(wolf, 0, "Item_LinhThao", 100, 1, 3) &&
                Match(wolf, 1, "Item_LinhHoa", 20, 1, 1) &&
                Match(wolf, 2, "Item_ThanhPhongKiem", 10, 1, 1),
                "03. Loot Table Huyết Lang"
            );

            Check(
                Match(golem, 0, "Item_HuyenThiet", 100, 1, 3) &&
                Match(golem, 1, "Item_TinhThach", 20, 1, 1) &&
                Match(golem, 2, "Item_BoY", 10, 1, 1),
                "04. Loot Table Thạch Yêu"
            );
        }

        private static bool Match(
            EnemyDataSO enemy,
            int index,
            string assetName,
            int chance,
            int min,
            int max)
        {
            EnemyLootEntry entry = enemy.GetLoot(index);

            return entry != null &&
                   entry.Item != null &&
                   entry.Item.name == assetName &&
                   entry.DropChance == chance &&
                   entry.MinQuantity == min &&
                   entry.MaxQuantity == max;
        }

        // Chiến đấu tự động bằng CombatSystem hiện tại.
        private static void WinBattle(CombatSystem combat)
        {
            for (int i = 0;
                 i < 100 && combat.IsCombatActive;
                 i++)
            {
                if (combat.State == CombatState.PlayerTurn)
                {
                    CombatActionResult result =
                        combat.TryPerformPlayerAction(
                            PlayerActionType.Skill
                        );

                    if (result == CombatActionResult.NotEnoughMP)
                    {
                        result = combat.TryPerformPlayerAction(
                            PlayerActionType.NormalAttack
                        );
                    }

                    if (result != CombatActionResult.Success)
                    {
                        throw new InvalidOperationException(
                            $"Hành động thất bại: {result}"
                        );
                    }
                }
                else
                {
                    combat.ResolveEnemyTurn();
                }
            }

            if (combat.State != CombatState.Victory)
            {
                throw new InvalidOperationException(
                    $"Không thể thắng trận: {combat.State}"
                );
            }
        }

        // Tất cả vật phẩm đều rơi với random nhỏ nhất.
        private static void TestVictory()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);
            var random = new TestRandom(false);

            using var session =
                new CombatRewardSession(combat, random);

            Check(
                session.StartCombat(player, wolf),
                "05. Bắt đầu trận thành công"
            );

            Check(
                session.CurrentReward == null &&
                !session.HasPendingReward,
                "06. Chưa thắng chưa có thưởng"
            );

            Check(
                session.TryClaim() ==
                RewardClaimResult.InvalidReward,
                "07. Chặn nhận thưởng trước Victory"
            );

            WinBattle(combat);

            CombatReward reward = session.CurrentReward;

            Check(
                reward != null && session.HasPendingReward,
                "08. Victory tạo phần thưởng"
            );

            Check(
                reward.Silver == 30 && reward.Orb == 15,
                "09. Giá trị tiền chính xác"
            );

            Check(
                reward.Items.Count == 2 &&
                reward.Items[0].Quantity == 1 &&
                reward.Items[1].Quantity == 1,
                "10. Hai nguyên liệu rơi, số lượng nhỏ nhất"
            );

            Check(
                reward.Equipment.Count == 1 &&
                reward.Equipment[0].Data == wolf.GetLoot(2).Item &&
                reward.Equipment[0].EnhancementLevel == 0,
                "11. Tạo Thanh Phong Kiếm +0"
            );

            Check(
                player.Wallet.Silver == 0 &&
                player.Inventory.UsedSlots == 0,
                "12. Chưa nhận thì dữ liệu Player giữ nguyên"
            );

            int calls = random.Calls;

            Check(
                session.TryClaim() == RewardClaimResult.Success,
                "13. Nhận thưởng thành công"
            );

            Check(
                player.Wallet.Silver == 30 &&
                player.Wallet.Orb == 15 &&
                player.Inventory.UsedSlots == 3 &&
                !session.HasPendingReward,
                "14. Wallet và Inventory cập nhật đúng"
            );

            Check(
                session.TryClaim() ==
                RewardClaimResult.AlreadyClaimed &&
                random.Calls == calls &&
                ReferenceEquals(reward, session.CurrentReward),
                "15. Không nhận hoặc random lại"
            );
        }

        // Random lớn nhất, chỉ còn vật phẩm 100%.
        private static void TestMaximumRoll()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);

            using var session = new CombatRewardSession(
                combat,
                new TestRandom(true)
            );

            session.StartCombat(player, golem);
            WinBattle(combat);

            CombatReward reward = session.CurrentReward;

            Check(
                reward.Silver == 50 &&
                reward.Orb == 25,
                "16. Tiền thưởng Thạch Yêu"
            );

            Check(
                reward.Items.Count == 1 &&
                reward.Items[0].Data == golem.GetLoot(0).Item &&
                reward.Items[0].Quantity == 3,
                "17. Vật phẩm 100% rơi số lượng tối đa"
            );

            Check(
                reward.Equipment.Count == 0,
                "18. Trang bị 10% không rơi"
            );
        }

        private static void TestEscape()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);
            var random = new TestRandom(false);

            using var session =
                new CombatRewardSession(combat, random);

            session.StartCombat(player, wolf);

            combat.TryPerformPlayerAction(
                PlayerActionType.Escape
            );

            Check(
                combat.State == CombatState.Escaped &&
                session.CurrentReward == null &&
                random.Calls == 0,
                "19. Rút lui không tạo hoặc random thưởng"
            );

            Check(
                session.TryClaim() ==
                RewardClaimResult.InvalidReward &&
                player.Wallet.Orb == 0 &&
                player.Inventory.UsedSlots == 0,
                "20. Rút lui không nhận tài nguyên"
            );
        }

        private static void TestDefeat()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);
            var random = new TestRandom(false);

            using var session =
                new CombatRewardSession(combat, random);

            player.Stats.TakeDamage(player.Stats.CurrentHP - 1);

            session.StartCombat(player, wolf);

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            combat.ResolveEnemyTurn();

            Check(
                combat.State == CombatState.Defeat &&
                session.CurrentReward == null &&
                random.Calls == 0,
                "21. Tử trận không tạo hoặc random thưởng"
            );

            Check(
                session.TryClaim() ==
                RewardClaimResult.InvalidReward &&
                player.Wallet.Silver == 0 &&
                player.Inventory.UsedSlots == 0,
                "22. Tử trận không nhận tài nguyên"
            );
        }

        // Kiểm tra phần thưởng chờ nhận khi túi đầy.
        private static void TestPendingReward()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);
            var random = new TestRandom(false);

            using var session =
                new CombatRewardSession(combat, random);

            player.Inventory.TryAddItem(
                flower,
                flower.MaxStack * player.Inventory.Capacity
            );

            session.StartCombat(player, wolf);
            WinBattle(combat);

            CombatReward reward = session.CurrentReward;
            string id = reward.Equipment[0].InstanceId;
            int calls = random.Calls;

            Check(
                session.TryClaim() ==
                RewardClaimResult.InventoryFull &&
                session.HasPendingReward,
                "23. Túi đầy giữ phần thưởng"
            );

            Check(
                !session.StartCombat(player, golem) &&
                combat.State == CombatState.Victory &&
                ReferenceEquals(reward, session.CurrentReward),
                "24. Chặn trận mới khi còn thưởng"
            );

            for (int i = 0; i < 5; i++)
            {
                session.TryClaim();
            }

            Check(
                random.Calls == calls &&
                session.CurrentReward.Equipment[0].InstanceId == id &&
                player.Wallet.Silver == 0,
                "25. Thử lại năm lần không random lại"
            );

            player.Inventory.TryRemoveItem(
                flower.ItemId,
                flower.MaxStack * 3
            );

            Check(
                session.TryClaim() == RewardClaimResult.Success &&
                player.Inventory.ContainsEquipment(id) &&
                player.Wallet.Silver == 30 &&
                player.Wallet.Orb == 15,
                "26. Nhận đúng thưởng sau khi giải phóng ô"
            );

            Check(
                session.TryClaim() ==
                RewardClaimResult.AlreadyClaimed &&
                random.Calls == calls,
                "27. Không nhân đôi sau khi nhận lại"
            );
        }

        // Hai trận với cùng loại Enemy vẫn có thưởng riêng.
        private static void TestNewBattle()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);

            using var session = new CombatRewardSession(
                combat,
                new TestRandom(false)
            );

            session.StartCombat(player, wolf);
            WinBattle(combat);

            CombatReward first = session.CurrentReward;
            string firstId = first.Equipment[0].InstanceId;

            session.TryClaim();

            Check(
                session.StartCombat(player, wolf) &&
                session.CurrentReward == null,
                "28. Trận mới xóa kết quả đã nhận"
            );

            WinBattle(combat);

            CombatReward second = session.CurrentReward;

            Check(
                !ReferenceEquals(first, second) &&
                firstId != second.Equipment[0].InstanceId,
                "29. Trận mới tạo gói và InstanceId mới"
            );

            session.TryClaim();

            Check(
                player.Wallet.Silver == 60 &&
                player.Wallet.Orb == 30 &&
                player.Inventory.ContainsEquipment(firstId) &&
                player.Inventory.ContainsEquipment(
                    second.Equipment[0].InstanceId
                ),
                "30. Hai trận nhận đúng hai lần thưởng"
            );
        }

        private static void TestWalletOverflow()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);

            using var session = new CombatRewardSession(
                combat,
                new TestRandom(false)
            );

            player.Wallet.TryAdd(int.MaxValue, 0);

            session.StartCombat(player, wolf);
            WinBattle(combat);

            CombatReward reward = session.CurrentReward;

            Check(
                session.TryClaim() ==
                RewardClaimResult.WalletOverflow &&
                session.HasPendingReward &&
                player.Inventory.UsedSlots == 0,
                "31. Ví đầy giữ nguyên gói thưởng"
            );

            player.Wallet.TrySpend(30, 0);

            Check(
                session.TryClaim() ==
                RewardClaimResult.Success &&
                ReferenceEquals(reward, session.CurrentReward) &&
                player.Wallet.Silver == int.MaxValue,
                "32. Nhận lại sau khi ví đủ chỗ"
            );
        }

        private static void TestDispose()
        {
            var player = new PlayerRuntime(playerData);
            var combat = new CombatSystem(config);
            var random = new TestRandom(false);

            var session = new CombatRewardSession(
                combat,
                random
            );

            session.Dispose();
            session.Dispose();

            Check(
                !session.StartCombat(player, wolf),
                "33. Session đã Dispose không mở trận"
            );

            combat.StartCombat(player.Stats, wolf);
            WinBattle(combat);

            Check(
                session.CurrentReward == null &&
                random.Calls == 0,
                "34. Dispose hủy đăng ký sự kiện"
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