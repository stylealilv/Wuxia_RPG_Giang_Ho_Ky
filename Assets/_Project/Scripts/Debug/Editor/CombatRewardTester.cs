// [NEW] CombatRewardTester.cs

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;

namespace GiangHoKy.Testing
{
    public static class CombatRewardTester
    {
        private const string DataPath =
            "Assets/_Project/Data/";

        private static CharacterDataSO playerData;
        private static MaterialDataSO herb;
        private static MaterialDataSO flower;
        private static EquipmentDataSO sword;

        private static int passed;
        private static int failed;

        [MenuItem("Giang Ho Ky/Testing/Run Combat Reward Tests")]
        public static void RunTests()
        {
            passed = 0;
            failed = 0;

            if (!LoadAssets())
            {
                return;
            }

            try
            {
                TestNormalReward();
                TestFullInventory();
                TestExistingStack();
                TestMultipleItems();
                TestWalletOverflow();
                TestInvalidReward();
                TestDuplicateEquipment();
                TestCurrencyOnly();
                TestRepeatedCallback();
                TestCopiedReward();
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogException(exception);
            }

            string summary =
                $"[CombatRewardTester] PASS {passed}/" +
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

        // Đọc asset trực tiếp từ Project.
        private static bool LoadAssets()
        {
            playerData = Load<CharacterDataSO>(
                "Characters/Player_BaseData.asset"
            );

            herb = Load<MaterialDataSO>(
                "Items/Materials/Item_LinhThao.asset"
            );

            flower = Load<MaterialDataSO>(
                "Items/Materials/Item_LinhHoa.asset"
            );

            sword = Load<EquipmentDataSO>(
                "Items/Equipment/Item_ThanhPhongKiem.asset"
            );

            return playerData != null &&
                   herb != null &&
                   flower != null &&
                   sword != null;
        }

        private static T Load<T>(string path)
            where T : UnityEngine.Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(
                DataPath + path
            );

            if (asset == null)
            {
                Debug.LogError(
                    $"[FAIL] Không tìm thấy {DataPath}{path}"
                );
            }

            return asset;
        }

        private static PlayerRuntime NewPlayer()
        {
            return new PlayerRuntime(playerData);
        }

        private static EquipmentInstance NewSword()
        {
            if (!EquipmentInstance.TryCreate(
                    sword,
                    out EquipmentInstance instance))
            {
                throw new InvalidOperationException(
                    "Không thể tạo Thanh Phong Kiếm."
                );
            }

            return instance;
        }

        private static CombatReward NewReward(
            EquipmentInstance weapon)
        {
            return new CombatReward(
                50,
                15,
                new (ItemDataSO, int)[] { (herb, 5) },
                new[] { weapon }
            );
        }

        private static void FillSlots(
            PlayerRuntime player,
            int count)
        {
            InventoryResult result =
                player.Inventory.TryAddItem(
                    flower,
                    count * flower.MaxStack
                );

            if (result != InventoryResult.Success)
            {
                throw new InvalidOperationException(
                    $"Không thể chuẩn bị hành trang: {result}"
                );
            }
        }

        // Nhận thành công và thử nhận lại.
        private static void TestNormalReward()
        {
            PlayerRuntime player = NewPlayer();
            EquipmentInstance weapon = NewSword();
            CombatReward reward = NewReward(weapon);

            int walletEvents = 0;
            int inventoryEvents = 0;

            player.Wallet.OnBalanceChanged +=
                (silver, orb) => walletEvents++;

            player.Inventory.OnInventoryChanged +=
                () => inventoryEvents++;

            Check(!reward.IsClaimed, "01. Chưa nhận thưởng");

            Check(
                reward.TryClaim(player) == RewardClaimResult.Success,
                "02. Nhận toàn bộ gói"
            );

            Check(reward.IsClaimed, "03. Đã nhận thưởng");

            Check(
                player.Wallet.Silver == 50 &&
                player.Wallet.Orb == 15,
                "04. Tiền đúng"
            );

            Check(
                player.Inventory.GetQuantity(herb.ItemId) == 5,
                "05. Nhận đủ 5 Linh Thảo"
            );

            Check(
                ReferenceEquals(
                    player.Inventory.GetEquipment(weapon.InstanceId),
                    weapon
                ),
                "06. Giữ nguyên instance trang bị"
            );

            Check(
                player.Inventory.UsedSlots == 2,
                "07. Sử dụng đúng 2 ô"
            );

            Check(
                walletEvents == 1 && inventoryEvents == 1,
                "08. Mỗi hệ thống phát một event"
            );

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.AlreadyClaimed,
                "09. Chặn nhận lần hai"
            );

            Check(
                player.Wallet.Silver == 50 &&
                player.Wallet.Orb == 15 &&
                player.Inventory.GetQuantity(herb.ItemId) == 5 &&
                player.Inventory.UsedSlots == 2 &&
                walletEvents == 1 &&
                inventoryEvents == 1,
                "10. Không nhân đôi dữ liệu hoặc event"
            );
        }

        // Túi đầy, giải phóng từng ô và nhận lại.
        private static void TestFullInventory()
        {
            PlayerRuntime player = NewPlayer();
            EquipmentInstance weapon = NewSword();
            CombatReward reward = NewReward(weapon);

            FillSlots(player, 30);

            int events = 0;

            player.Inventory.OnInventoryChanged += () => events++;
            player.Wallet.OnBalanceChanged += (s, o) => events++;

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.InventoryFull,
                "11. Từ chối khi túi đầy"
            );

            Check(
                !reward.IsClaimed &&
                player.Wallet.Silver == 0 &&
                player.Wallet.Orb == 0 &&
                player.Inventory.UsedSlots == 30 &&
                events == 0,
                "12. Thất bại không thay đổi dữ liệu"
            );

            player.Inventory.TryRemoveItem(
                flower.ItemId,
                flower.MaxStack
            );

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.InventoryFull,
                "13. Một ô trống chưa đủ nhận cả gói"
            );

            Check(
                player.Inventory.GetQuantity(herb.ItemId) == 0 &&
                player.Inventory.FreeSlots == 1 &&
                player.Wallet.Silver == 0 &&
                !reward.IsClaimed,
                "14. Không cấp một phần phần thưởng"
            );

            player.Inventory.TryRemoveItem(
                flower.ItemId,
                flower.MaxStack
            );

            Check(
                reward.TryClaim(player) == RewardClaimResult.Success,
                "15. Nhận lại khi đủ hai ô"
            );

            Check(
                player.Inventory.IsFull &&
                player.Inventory.ContainsEquipment(weapon.InstanceId) &&
                player.Inventory.GetQuantity(herb.ItemId) == 5 &&
                player.Wallet.Silver == 50 &&
                player.Wallet.Orb == 15,
                "16. Giữ nguyên tiền, số lượng và InstanceId"
            );
        }

        // Túi đầy vẫn nhận được nếu stack còn chỗ.
        private static void TestExistingStack()
        {
            PlayerRuntime player = NewPlayer();

            FillSlots(player, 29);

            player.Inventory.TryAddItem(herb, 94);

            CombatReward reward = new CombatReward(
                10,
                2,
                new (ItemDataSO, int)[] { (herb, 5) }
            );

            Check(
                player.Inventory.IsFull &&
                reward.TryClaim(player) == RewardClaimResult.Success,
                "17. Túi đầy nhưng stack còn chỗ"
            );

            Check(
                player.Inventory.GetQuantity(herb.ItemId) == 99 &&
                player.Inventory.UsedSlots == 30,
                "18. Stack đạt 99, không tạo ô mới"
            );

            CombatReward extra = new CombatReward(
                10,
                2,
                new (ItemDataSO, int)[] { (herb, 1) }
            );

            Check(
                extra.TryClaim(player) ==
                RewardClaimResult.InventoryFull &&
                player.Wallet.Silver == 10 &&
                player.Wallet.Orb == 2,
                "19. Stack đầy không cộng thêm tiền"
            );
        }

        // Nhiều dòng vật phẩm dùng chung sức chứa.
        private static void TestMultipleItems()
        {
            PlayerRuntime player = NewPlayer();

            FillSlots(player, 29);

            CombatReward reward = new CombatReward(
                20,
                5,
                new (ItemDataSO, int)[]
                {
                    (herb, 60),
                    (herb, 40)
                }
            );

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.InventoryFull,
                "20. Hai dòng tổng 100 cần hai ô"
            );

            Check(
                player.Inventory.GetQuantity(herb.ItemId) == 0 &&
                player.Wallet.Silver == 0,
                "21. Không giữ lại dòng đầu tiên"
            );

            player.Inventory.TryRemoveItem(
                flower.ItemId,
                flower.MaxStack
            );

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.Success &&
                player.Inventory.GetQuantity(herb.ItemId) == 100 &&
                player.Inventory.UsedSlots == 30,
                "22. Nhận 100 vật phẩm sau khi đủ chỗ"
            );
        }

        // Giới hạn số nguyên của cả hai loại tiền.
        private static void TestWalletOverflow()
        {
            PlayerRuntime player = NewPlayer();
            CombatReward reward = NewReward(NewSword());

            player.Wallet.TryAdd(int.MaxValue, 0);

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.WalletOverflow,
                "23. Chặn tràn Ngân lượng"
            );

            Check(
                player.Inventory.UsedSlots == 0 &&
                player.Wallet.Orb == 0 &&
                !reward.IsClaimed,
                "24. Tràn tiền không cấp vật phẩm"
            );

            player.Wallet.TrySpend(50, 0);

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.Success &&
                player.Wallet.Silver == int.MaxValue,
                "25. Nhận lại đúng giới hạn int.MaxValue"
            );

            PlayerRuntime second = NewPlayer();

            second.Wallet.TryAdd(0, int.MaxValue);

            CombatReward orbReward = NewReward(NewSword());

            Check(
                orbReward.TryClaim(second) ==
                RewardClaimResult.WalletOverflow &&
                second.Wallet.Silver == 0 &&
                second.Inventory.UsedSlots == 0,
                "26. Chặn tràn Linh Châu"
            );
        }

        // Dữ liệu phần thưởng không hợp lệ.
        private static void TestInvalidReward()
        {
            PlayerRuntime player = NewPlayer();

            Check(
                new CombatReward(-1, 5).TryClaim(player) ==
                RewardClaimResult.InvalidReward,
                "27. Từ chối tiền âm"
            );

            Check(
                new CombatReward(10, 5).TryClaim(null) ==
                RewardClaimResult.InvalidPlayer,
                "28. Từ chối Player null"
            );

            CombatReward invalid = new CombatReward(
                10,
                5,
                new (ItemDataSO, int)[]
                {
                    (herb, 10),
                    (flower, 0)
                }
            );

            Check(
                invalid.TryClaim(player) ==
                RewardClaimResult.InvalidReward &&
                player.Inventory.UsedSlots == 0 &&
                player.Wallet.Silver == 0,
                "29. Số lượng sai không cấp dòng hợp lệ"
            );

            CombatReward nullItem = new CombatReward(
                10,
                5,
                new (ItemDataSO, int)[] { (null, 1) }
            );

            Check(
                nullItem.TryClaim(player) ==
                RewardClaimResult.InvalidReward &&
                !nullItem.IsClaimed,
                "30. Từ chối Item null"
            );
        }

        // Ngăn trùng trang bị trong gói, trong túi và đang mặc.
        private static void TestDuplicateEquipment()
        {
            PlayerRuntime player = NewPlayer();
            EquipmentInstance weapon = NewSword();

            CombatReward duplicated = new CombatReward(
                50,
                15,
                equipment: new[] { weapon, weapon }
            );

            Check(
                duplicated.TryClaim(player) ==
                RewardClaimResult.DuplicateEquipment &&
                player.Inventory.UsedSlots == 0,
                "31. Chặn hai InstanceId giống nhau trong gói"
            );

            player.Inventory.TryAddEquipment(weapon);

            CombatReward reward = NewReward(weapon);

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.DuplicateEquipment &&
                player.Wallet.Silver == 0 &&
                player.Inventory.UsedSlots == 1,
                "32. Chặn trang bị đã có trong túi"
            );

            player.Equipment.TryEquip(weapon.InstanceId);

            Check(
                player.Equipment.IsEquipped(weapon.InstanceId) &&
                reward.TryClaim(player) ==
                RewardClaimResult.DuplicateEquipment &&
                player.Inventory.UsedSlots == 0,
                "33. Chặn trang bị đang mặc"
            );

            CombatReward different = new CombatReward(
                0,
                0,
                equipment: new[] { NewSword(), NewSword() }
            );

            Check(
                different.TryClaim(player) ==
                RewardClaimResult.Success &&
                player.Inventory.UsedSlots == 2,
                "34. Cho phép cùng loại nhưng khác InstanceId"
            );
        }

        // Chỉ thưởng tiền khi túi đầy.
        private static void TestCurrencyOnly()
        {
            PlayerRuntime player = NewPlayer();

            FillSlots(player, 30);

            int events = 0;

            player.Inventory.OnInventoryChanged += () => events++;

            CombatReward reward = new CombatReward(50, 15);

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.Success &&
                player.Wallet.Silver == 50 &&
                player.Wallet.Orb == 15 &&
                events == 0,
                "35. Chỉ thưởng tiền khi túi đầy"
            );

            CombatReward empty = new CombatReward(0, 0);

            Check(
                !empty.HasRewards &&
                empty.TryClaim(player) ==
                RewardClaimResult.Success &&
                empty.IsClaimed &&
                events == 0,
                "36. Gói rỗng hoàn tất an toàn"
            );
        }

        // Thử nhận lại ngay trong callback Wallet.
        private static void TestRepeatedCallback()
        {
            PlayerRuntime player = NewPlayer();
            CombatReward reward = NewReward(NewSword());

            RewardClaimResult callbackResult =
                RewardClaimResult.Success;

            bool completeData = false;

            player.Wallet.OnBalanceChanged += (silver, orb) =>
            {
                completeData =
                    reward.IsClaimed &&
                    player.Inventory.UsedSlots == 2 &&
                    silver == 50 &&
                    orb == 15;

                callbackResult = reward.TryClaim(player);
            };

            reward.TryClaim(player);

            Check(
                callbackResult == RewardClaimResult.AlreadyClaimed,
                "37. Chặn nhận lặp từ callback"
            );

            Check(
                completeData &&
                player.Wallet.Silver == 50 &&
                player.Inventory.UsedSlots == 2,
                "38. Callback đọc được dữ liệu hoàn chỉnh"
            );
        }

        // Thay đổi danh sách nguồn sau khi tạo gói thưởng.
        private static void TestCopiedReward()
        {
            PlayerRuntime player = NewPlayer();

            var items = new List<(ItemDataSO, int)>
            {
                (herb, 5)
            };

            var equipment = new List<EquipmentInstance>
            {
                NewSword()
            };

            string originalId = equipment[0].InstanceId;

            CombatReward reward = new CombatReward(
                50,
                15,
                items,
                equipment
            );

            items.Clear();
            equipment.Clear();

            Check(
                reward.Items.Count == 1 &&
                reward.Equipment.Count == 1,
                "39. Giữ danh sách phần thưởng ban đầu"
            );

            Check(
                reward.TryClaim(player) ==
                RewardClaimResult.Success &&
                player.Inventory.GetQuantity(herb.ItemId) == 5 &&
                player.Inventory.ContainsEquipment(originalId),
                "40. Nhận đúng phần thưởng đã lưu"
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