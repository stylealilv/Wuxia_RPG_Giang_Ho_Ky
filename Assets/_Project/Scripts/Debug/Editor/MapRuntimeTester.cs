// [NEW] MapRuntimeTester.cs

using System;
using UnityEditor;
using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Items;
using GiangHoKy.World;

namespace GiangHoKy.Testing
{
    public static class MapRuntimeTester
    {
        private const string Root = "Assets/_Project/Data/";

        private static CharacterDataSO playerData;

        private static MapDataSO tutorial;
        private static MapDataSO hub;
        private static MapDataSO forest;
        private static MapDataSO valley;
        private static MapDataSO boss;

        private static MaterialDataSO herb;
        private static EquipmentDataSO sword;

        private static MapDataSO[] catalog;

        private static int passed;
        private static int failed;

        [MenuItem("Giang Ho Ky/Testing/Run Map Runtime Tests")]
        public static void RunTests()
        {
            passed = 0;
            failed = 0;

            try
            {
                LoadAssets();

                TestInitialization();
                TestTutorial();
                TestExploration();
                TestBossRequirements();
                TestEliteFirst();
                TestPlayerPersistence();
                TestEvents();
                TestDeadPlayer();
                TestInvalidCatalog();
                TestForeignMap();
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogException(exception);
            }

            string summary =
                $"[MapRuntimeTester] PASS {passed}/" +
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

        private static void LoadAssets()
        {
            playerData = Load<CharacterDataSO>(
                "Characters/Player_BaseData.asset"
            );

            tutorial = LoadMap("Map_ThienDiaGioi");
            hub = LoadMap("Map_CuuThienCac");
            forest = LoadMap("Map_LuuQuynhVu");
            valley = LoadMap("Map_TuyetTinhCoc");
            boss = LoadMap("Map_LoiVanAmGioi");

            herb = Load<MaterialDataSO>(
                "Items/Materials/Item_LinhThao.asset"
            );

            sword = Load<EquipmentDataSO>(
                "Items/Equipment/Item_ThanhPhongKiem.asset"
            );

            catalog = new[]
            {
                tutorial,
                hub,
                forest,
                valley,
                boss
            };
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

        private static MapDataSO LoadMap(string name)
        {
            return Load<MapDataSO>(
                $"Maps/{name}.asset"
            );
        }

        private static MapRuntime NewWorld()
        {
            return new MapRuntime(
                new PlayerRuntime(playerData),
                catalog
            );
        }

        private static MapRuntime NewWorldAtHub()
        {
            MapRuntime world = NewWorld();

            if (!world.CompleteTutorial() ||
                world.TryTravelTo(hub) != MapTravelResult.Success)
            {
                throw new InvalidOperationException(
                    "Không thể chuẩn bị Map thành chính."
                );
            }

            return world;
        }

        // Kiểm tra trạng thái ban đầu.
        private static void TestInitialization()
        {
            MapRuntime world = NewWorld();

            Check(
                world.MapCount == 5,
                "01. Khởi tạo đủ năm Map"
            );

            Check(
                world.CurrentMap == tutorial,
                "02. Bắt đầu tại Thiên Địa Giới"
            );

            Check(
                world.PreviousMap == null,
                "03. Chưa có Map trước đó"
            );

            Check(
                world.CurrentMapId == "map_thien_dia_gioi",
                "04. CurrentMapId chính xác"
            );

            Check(
                world.GetMap(hub.MapId) == hub,
                "05. Tìm Map bằng ID"
            );

            Check(
                world.GetMap(null) == null &&
                world.GetMap("") == null &&
                world.GetMap("map_unknown") == null,
                "06. ID không hợp lệ trả về null"
            );

            Check(
                !world.TutorialCompleted &&
                !world.HasDefeatedElite &&
                !world.HasReachedGoldenCore &&
                !world.CanEnterBoss,
                "07. Tiến trình ban đầu chưa mở khóa"
            );

            Check(
                !world.IsTraveling,
                "08. Không còn trạng thái di chuyển"
            );
        }

        // Kiểm tra cổng hướng dẫn.
        private static void TestTutorial()
        {
            MapRuntime world = NewWorld();

            Check(
                world.HasPortalTo(hub),
                "09. Có cổng đến Cửu Thiên Các"
            );

            Check(
                world.CanTravelTo(hub) ==
                MapTravelResult.TutorialRequired,
                "10. Cổng hướng dẫn đang khóa"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.TutorialRequired &&
                world.CurrentMap == tutorial &&
                world.PreviousMap == null,
                "11. Đi qua cổng khóa không thay đổi Map"
            );

            Check(
                world.TryTravelTo(forest) ==
                MapTravelResult.NoPortal,
                "12. Không đi thẳng từ Tutorial đến vùng farm"
            );

            Check(
                world.TryTravelTo(boss) ==
                MapTravelResult.NoPortal,
                "13. Không đi thẳng từ Tutorial đến Boss"
            );

            Check(
                world.CompleteTutorial() &&
                world.TutorialCompleted,
                "14. Hoàn thành hướng dẫn"
            );

            Check(
                !world.CompleteTutorial(),
                "15. Không hoàn thành hướng dẫn hai lần"
            );

            Check(
                world.CanTravelTo(hub) ==
                MapTravelResult.Success,
                "16. Cổng hướng dẫn đã mở"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.Success &&
                world.CurrentMap == hub &&
                world.PreviousMap == tutorial,
                "17. Di chuyển đến thành chính"
            );

            Check(
                !world.HasPortalTo(tutorial) &&
                world.TryTravelTo(tutorial) ==
                MapTravelResult.NoPortal,
                "18. Không quay lại Tutorial"
            );
        }

        // Kiểm tra di chuyển giữa hai vùng farm.
        private static void TestExploration()
        {
            MapRuntime world = NewWorldAtHub();

            Check(
                world.HasPortalTo(forest) &&
                world.HasPortalTo(valley) &&
                world.HasPortalTo(boss),
                "19. Thành chính có ba cổng"
            );

            Check(
                world.TryTravelTo(null) ==
                MapTravelResult.InvalidMap,
                "20. Từ chối Map null"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.SameMap,
                "21. Từ chối Map hiện tại"
            );

            Check(
                world.TryTravelTo(forest) ==
                MapTravelResult.Success &&
                world.CurrentMap == forest,
                "22. Đến Lưu Quỳnh Vũ"
            );

            Check(
                world.TryTravelTo(valley) ==
                MapTravelResult.NoPortal &&
                world.CurrentMap == forest &&
                world.PreviousMap == hub,
                "23. Không đổi trực tiếp giữa hai vùng farm"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.Success &&
                world.PreviousMap == forest,
                "24. Trở về từ Lưu Quỳnh Vũ"
            );

            Check(
                world.TryTravelTo(valley) ==
                MapTravelResult.Success &&
                world.CurrentMap == valley,
                "25. Đến Tuyệt Tình Cốc"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.Success &&
                world.PreviousMap == valley,
                "26. Trở về từ Tuyệt Tình Cốc"
            );
        }

        // Kiểm tra điều kiện Boss khi đạt Kim Đan trước.
        private static void TestBossRequirements()
        {
            MapRuntime world = NewWorldAtHub();

            Check(
                world.TryTravelTo(boss) ==
                MapTravelResult.GoldenCoreRequired,
                "27. Chưa đạt Kim Đan"
            );

            Check(
                world.MarkGoldenCoreReached() &&
                world.HasReachedGoldenCore,
                "28. Ghi nhận đạt Kim Đan"
            );

            Check(
                !world.MarkGoldenCoreReached(),
                "29. Không đánh dấu Kim Đan trùng"
            );

            Check(
                world.TryTravelTo(boss) ==
                MapTravelResult.EliteRequired,
                "30. Kim Đan nhưng chưa thắng Elite"
            );

            Check(
                !world.MarkEliteDefeated(),
                "31. Không ghi nhận Elite tại thành chính"
            );

            world.TryTravelTo(valley);

            Check(
                world.MarkEliteDefeated() &&
                world.HasDefeatedElite,
                "32. Ghi nhận chiến thắng Elite"
            );

            Check(
                !world.MarkEliteDefeated(),
                "33. Không đánh dấu Elite trùng"
            );

            Check(
                world.CanEnterBoss &&
                world.TryTravelTo(boss) ==
                MapTravelResult.NoPortal,
                "34. Đủ điều kiện vẫn cần đúng cổng"
            );

            world.TryTravelTo(hub);

            Check(
                world.TryTravelTo(boss) ==
                MapTravelResult.Success &&
                world.CurrentMap == boss,
                "35. Vào Lôi Vân Âm Giới"
            );

            Check(
                world.TryTravelTo(hub) ==
                MapTravelResult.Success &&
                world.PreviousMap == boss,
                "36. Trở về từ khu vực Boss"
            );
        }

        // Kiểm tra thứ tự mở khóa ngược lại.
        private static void TestEliteFirst()
        {
            MapRuntime world = NewWorldAtHub();

            world.TryTravelTo(forest);
            world.MarkEliteDefeated();
            world.TryTravelTo(hub);

            Check(
                world.HasDefeatedElite &&
                !world.CanEnterBoss,
                "37. Thắng Elite trước khi đạt Kim Đan"
            );

            Check(
                world.TryTravelTo(boss) ==
                MapTravelResult.GoldenCoreRequired,
                "38. Elite không thay thế điều kiện Kim Đan"
            );

            world.MarkGoldenCoreReached();

            Check(
                world.CanEnterBoss &&
                world.TryTravelTo(boss) ==
                MapTravelResult.Success,
                "39. Mở khóa đúng với thứ tự ngược lại"
            );
        }

        // Kiểm tra bảo toàn dữ liệu sau nhiều lần di chuyển.
        private static void TestPlayerPersistence()
        {
            MapRuntime world = NewWorldAtHub();

            PlayerRuntime player = world.Player;

            CharacterStats stats = player.Stats;
            Wallet wallet = player.Wallet;
            Inventory inventory = player.Inventory;
            EquipmentSystem equipment = player.Equipment;

            if (!EquipmentInstance.TryCreate(
                    sword,
                    out EquipmentInstance weapon))
            {
                throw new InvalidOperationException(
                    "Không thể tạo Thanh Phong Kiếm."
                );
            }

            inventory.TryAddEquipment(weapon);
            equipment.TryEquip(weapon.InstanceId);

            inventory.TryAddItem(herb, 135);
            wallet.TryAdd(500, 25);

            stats.TakeDamage(35);
            stats.TrySpendMP(20);

            int hp = stats.CurrentHP;
            int mp = stats.CurrentMP;
            int attack = stats.Attack;
            int defense = stats.Defense;

            bool allTripsSuccessful = true;

            for (int i = 0; i < 10; i++)
            {
                if (world.TryTravelTo(forest) !=
                        MapTravelResult.Success ||
                    world.TryTravelTo(hub) !=
                        MapTravelResult.Success ||
                    world.TryTravelTo(valley) !=
                        MapTravelResult.Success ||
                    world.TryTravelTo(hub) !=
                        MapTravelResult.Success)
                {
                    allTripsSuccessful = false;
                    break;
                }
            }

            Check(
                allTripsSuccessful && world.CurrentMap == hub,
                "40. Hoàn thành 40 lần chuyển Map"
            );

            Check(
                ReferenceEquals(world.Player, player) &&
                ReferenceEquals(world.Player.Stats, stats),
                "41. Giữ nguyên PlayerRuntime và CharacterStats"
            );

            Check(
                stats.CurrentHP == hp &&
                stats.CurrentMP == mp,
                "42. Không hồi hoặc mất HP/MP khi chuyển Map"
            );

            Check(
                ReferenceEquals(world.Player.Wallet, wallet) &&
                wallet.Silver == 500 &&
                wallet.Orb == 25,
                "43. Bảo toàn Wallet"
            );

            Check(
                ReferenceEquals(world.Player.Inventory, inventory) &&
                inventory.GetQuantity(herb.ItemId) == 135 &&
                inventory.UsedSlots == 2,
                "44. Bảo toàn hai stack nguyên liệu"
            );

            Check(
                ReferenceEquals(world.Player.Equipment, equipment) &&
                ReferenceEquals(equipment.Weapon, weapon),
                "45. Bảo toàn instance trang bị"
            );

            Check(
                stats.Attack == attack &&
                stats.Defense == defense,
                "46. Không cộng trùng chỉ số trang bị"
            );
        }

        // Kiểm tra số lần phát event và chống callback lặp.
        private static void TestEvents()
        {
            MapRuntime world = NewWorld();

            int mapEvents = 0;
            int progressEvents = 0;

            MapDataSO previous = null;
            MapDataSO current = null;

            MapTravelResult nestedResult =
                MapTravelResult.Success;

            world.OnProgressChanged += () => progressEvents++;

            world.OnMapChanged += (oldMap, newMap) =>
            {
                mapEvents++;

                previous = oldMap;
                current = newMap;

                if (mapEvents == 1)
                {
                    nestedResult = world.TryTravelTo(forest);
                }
            };

            world.TryTravelTo(hub);

            Check(
                mapEvents == 0 && progressEvents == 0,
                "47. Yêu cầu thất bại không phát event"
            );

            world.CompleteTutorial();
            world.CompleteTutorial();

            Check(
                progressEvents == 1,
                "48. Tiến trình chỉ phát event khi thay đổi"
            );

            world.TryTravelTo(hub);

            Check(
                mapEvents == 1 &&
                previous == tutorial &&
                current == hub,
                "49. OnMapChanged truyền đúng Map cũ và mới"
            );

            Check(
                nestedResult == MapTravelResult.TravelInProgress &&
                world.CurrentMap == hub,
                "50. Chặn chuyển Map lặp từ callback"
            );

            Check(
                !world.IsTraveling,
                "51. Giải phóng khóa sau khi chuyển Map"
            );

            world.TryTravelTo(forest);

            Check(
                mapEvents == 2 &&
                previous == hub &&
                current == forest,
                "52. Event tiếp tục hoạt động ở lần di chuyển sau"
            );
        }

        private static void TestDeadPlayer()
        {
            MapRuntime world = NewWorldAtHub();

            world.Player.Stats.TakeDamage(
                world.Player.Stats.CurrentHP
            );

            Check(
                world.TryTravelTo(forest) ==
                MapTravelResult.PlayerDead &&
                world.CurrentMap == hub,
                "53. Player tử trận không tự di chuyển"
            );

            Check(
                !world.MarkGoldenCoreReached(),
                "54. Player tử trận không mở khóa tiến trình"
            );
        }

        private static void TestInvalidCatalog()
        {
            Check(
                RejectCatalog(null),
                "55. Từ chối danh mục null"
            );

            Check(
                RejectCatalog(
                    new[] { tutorial, hub, null }
                ),
                "56. Từ chối Map null trong danh mục"
            );

            Check(
                RejectCatalog(
                    new[] { tutorial, hub, forest, forest }
                ),
                "57. Từ chối MapId trùng"
            );

            Check(
                RejectCatalog(
                    new[] { hub, forest, valley, boss }
                ),
                "58. Từ chối danh mục thiếu Tutorial"
            );

            Check(
                RejectCatalog(
                    new[] { tutorial, forest, valley, boss }
                ),
                "59. Từ chối danh mục thiếu Hub"
            );
        }

        private static bool RejectCatalog(MapDataSO[] maps)
        {
            try
            {
                _ = new MapRuntime(
                    new PlayerRuntime(playerData),
                    maps
                );

                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }

        // Asset khác có cùng ID vẫn không được phép sử dụng.
        private static void TestForeignMap()
        {
            MapRuntime world = NewWorldAtHub();

            MapDataSO copy = UnityEngine.Object.Instantiate(forest);

            try
            {
                Check(
                    copy.MapId == forest.MapId &&
                    world.TryTravelTo(copy) ==
                    MapTravelResult.InvalidMap &&
                    world.CurrentMap == hub,
                    "60. Từ chối asset ngoài danh mục dù cùng ID"
                );
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(copy);
            }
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