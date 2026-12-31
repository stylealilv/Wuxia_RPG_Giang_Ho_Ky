// [NEW] DialogueTester.cs

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.World;

namespace GiangHoKy.Testing
{
    public static class DialogueTester
    {
        private const string Root = "Assets/_Project/Data/";

        private static CharacterDataSO playerData;

        private static MapDataSO tutorial;
        private static MapDataSO hub;
        private static MapDataSO forest;

        private static MapDataSO[] maps;

        private static NPCDataSO[] npcs;

        private static int passed;
        private static int failed;

        private static readonly (
            string File,
            string Id,
            string Name,
            NPCService Service
        )[] Expected =
        {
            (
                "NPC_VanKim",
                "npc_van_kim",
                "Vạn Kim",
                NPCService.Shop
            ),
            (
                "NPC_MocThanh",
                "npc_moc_thanh",
                "Mộc Thanh",
                NPCService.Inventory
            ),
            (
                "NPC_DanTam",
                "npc_dan_tam",
                "Đan Tâm",
                NPCService.Alchemy
            ),
            (
                "NPC_LangPhong",
                "npc_lang_phong",
                "Lăng Phong",
                NPCService.Rest
            ),
            (
                "NPC_HuyenChan",
                "npc_huyen_chan",
                "Huyền Chân",
                NPCService.Cultivation
            )
        };

        [MenuItem("Giang Ho Ky/Testing/Run Dialogue Tests")]
        public static void RunTests()
        {
            passed = 0;
            failed = 0;

            try
            {
                LoadAssets();

                TestNPCData();
                TestStartConditions();
                TestDialogueFlow();
                TestCancel();
                TestAllServices();
                TestMapChange();
                TestRepeatedCallback();
                TestDeadPlayer();
                TestDispose();
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogException(exception);
            }

            string summary =
                $"[DialogueTester] PASS {passed}/" +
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

        private static void LoadAssets()
        {
            playerData = Load<CharacterDataSO>(
                "Characters/Player_BaseData.asset"
            );

            tutorial = Load<MapDataSO>(
                "Maps/Map_ThienDiaGioi.asset"
            );

            hub = Load<MapDataSO>(
                "Maps/Map_CuuThienCac.asset"
            );

            forest = Load<MapDataSO>(
                "Maps/Map_LuuQuynhVu.asset"
            );

            maps = new[]
            {
                tutorial,
                hub,
                forest,

                Load<MapDataSO>(
                    "Maps/Map_TuyetTinhCoc.asset"
                ),

                Load<MapDataSO>(
                    "Maps/Map_LoiVanAmGioi.asset"
                )
            };

            npcs = new NPCDataSO[Expected.Length];

            for (int i = 0; i < Expected.Length; i++)
            {
                npcs[i] = Load<NPCDataSO>(
                    $"NPCs/{Expected[i].File}.asset"
                );
            }
        }

        private static MapRuntime NewWorld(bool atHub = true)
        {
            var world = new MapRuntime(
                new PlayerRuntime(playerData),
                maps
            );

            if (atHub)
            {
                if (!world.CompleteTutorial() ||
                    world.TryTravelTo(hub) !=
                    MapTravelResult.Success)
                {
                    throw new InvalidOperationException(
                        "Không thể đến Cửu Thiên Các."
                    );
                }
            }

            return world;
        }

        private static void GoToLastLine(
            DialogueRuntime dialogue)
        {
            while (dialogue.IsOpen && !dialogue.IsLastLine)
            {
                if (dialogue.TryNext() != DialogueResult.Success)
                {
                    throw new InvalidOperationException(
                        "Không thể chuyển lời thoại."
                    );
                }
            }
        }

        // Kiểm tra năm NPC và ID duy nhất.
        private static void TestNPCData()
        {
            var ids = new HashSet<string>(
                StringComparer.Ordinal
            );

            for (int i = 0; i < npcs.Length; i++)
            {
                NPCDataSO npc = npcs[i];

                var expected = Expected[i];

                Check(
                    npc.IsValid(),
                    $"{expected.Name} có dữ liệu hợp lệ"
                );

                Check(
                    npc.NpcId == expected.Id &&
                    npc.NpcName == expected.Name,
                    $"{expected.Name} đúng ID và tên"
                );

                Check(
                    ids.Add(npc.NpcId),
                    $"{expected.Name} có ID duy nhất"
                );

                Check(
                    npc.Map == hub,
                    $"{expected.Name} thuộc Cửu Thiên Các"
                );

                Check(
                    npc.Service == expected.Service,
                    $"{expected.Name} đúng chức năng"
                );

                Check(
                    npc.LineCount == 3 &&
                    npc.GetLine(-1) == string.Empty &&
                    npc.GetLine(3) == string.Empty,
                    $"{expected.Name} có ba lời thoại hợp lệ"
                );
            }

            string[] allNPCs = AssetDatabase.FindAssets(
                "t:NPCDataSO",
                new[] { "Assets/_Project" }
            );

            Check(
                allNPCs.Length == 5,
                "Danh mục MVP có đúng năm NPC"
            );
        }

        private static void TestStartConditions()
        {
            MapRuntime world = NewWorld(false);

            using var dialogue = new DialogueRuntime(world);

            Check(
                !dialogue.IsOpen &&
                dialogue.CurrentNPC == null &&
                dialogue.CurrentLineIndex == -1 &&
                dialogue.CurrentLine == string.Empty,
                "Trạng thái hội thoại ban đầu"
            );

            Check(
                dialogue.TryStart(null) ==
                DialogueResult.InvalidNPC,
                "Từ chối NPC null"
            );

            Check(
                dialogue.TryStart(npcs[0]) ==
                DialogueResult.WrongMap,
                "Không tương tác với NPC ở Map khác"
            );

            Check(
                dialogue.TryNext() == DialogueResult.NotOpen,
                "Không chuyển lời thoại khi chưa mở"
            );

            Check(
                dialogue.TrySelectService() ==
                DialogueResult.NotOpen,
                "Không chọn chức năng khi chưa mở"
            );

            world.CompleteTutorial();
            world.TryTravelTo(hub);

            Check(
                dialogue.CanStart(npcs[0]) ==
                DialogueResult.Success &&
                !dialogue.IsOpen,
                "CanStart chỉ kiểm tra điều kiện"
            );
        }

        private static void TestDialogueFlow()
        {
            MapRuntime world = NewWorld();

            using var dialogue = new DialogueRuntime(world);

            NPCDataSO npc = npcs[0];

            int changed = 0;
            int closed = 0;
            int services = 0;

            dialogue.OnDialogueChanged += () => changed++;
            dialogue.OnDialogueClosed += () => closed++;

            dialogue.OnServiceRequested +=
                (selectedNPC, service) => services++;

            Check(
                dialogue.TryStart(npc) == DialogueResult.Success &&
                dialogue.CurrentNPC == npc &&
                dialogue.CurrentLineIndex == 0 &&
                dialogue.CurrentLine == npc.GetLine(0),
                "Mở lời thoại đầu tiên"
            );

            Check(
                dialogue.TryStart(npcs[1]) ==
                DialogueResult.AlreadyOpen &&
                dialogue.CurrentNPC == npc,
                "Không mở chồng hai NPC"
            );

            Check(
                dialogue.TrySelectService() ==
                DialogueResult.NotLastLine &&
                services == 0,
                "Không mở chức năng trước lời cuối"
            );

            Check(
                dialogue.TryNext() == DialogueResult.Success &&
                dialogue.CurrentLineIndex == 1 &&
                dialogue.CurrentLine == npc.GetLine(1),
                "Chuyển đến lời thoại thứ hai"
            );

            Check(
                dialogue.TryNext() == DialogueResult.Success &&
                dialogue.IsLastLine &&
                dialogue.CurrentLineIndex == 2,
                "Chuyển đến lời thoại cuối"
            );

            Check(
                dialogue.CanSelectService,
                "Cho phép chọn chức năng ở lời cuối"
            );

            Check(
                dialogue.TryNext() == DialogueResult.LastLine &&
                dialogue.CurrentLineIndex == 2,
                "Không vượt quá lời thoại cuối"
            );

            Check(
                changed == 3,
                "Phát đúng ba event thay đổi lời thoại"
            );

            Check(
                dialogue.TrySelectService() ==
                DialogueResult.Success &&
                services == 1 &&
                closed == 1,
                "Chọn chức năng và đóng hội thoại"
            );

            Check(
                !dialogue.IsOpen &&
                dialogue.CurrentLineIndex == -1 &&
                !dialogue.CanSelectService,
                "Xóa trạng thái sau khi kết thúc"
            );

            Check(
                dialogue.TrySelectService() ==
                DialogueResult.NotOpen &&
                services == 1,
                "Không thực hiện chức năng hai lần"
            );
        }

        private static void TestCancel()
        {
            using var dialogue =
                new DialogueRuntime(NewWorld());

            int services = 0;
            int closed = 0;

            dialogue.OnServiceRequested +=
                (npc, service) => services++;

            dialogue.OnDialogueClosed += () => closed++;

            dialogue.TryStart(npcs[0]);
            dialogue.TryNext();

            Check(
                dialogue.TryCancel() == DialogueResult.Success &&
                !dialogue.IsOpen &&
                services == 0 &&
                closed == 1,
                "Hủy giữa hội thoại không thực hiện chức năng"
            );

            Check(
                dialogue.TryCancel() == DialogueResult.NotOpen &&
                closed == 1,
                "Không đóng hai lần"
            );

            dialogue.TryStart(npcs[0]);

            Check(
                dialogue.CurrentLineIndex == 0,
                "Mở lại bắt đầu từ lời đầu"
            );

            GoToLastLine(dialogue);
            dialogue.TryCancel();

            Check(
                services == 0 && closed == 2,
                "Hủy tại lời cuối không mở chức năng"
            );
        }

        private static void TestAllServices()
        {
            MapRuntime world = NewWorld();

            using var dialogue = new DialogueRuntime(world);

            NPCDataSO receivedNPC = null;
            NPCService receivedService = NPCService.None;

            int calls = 0;

            dialogue.OnServiceRequested += (npc, service) =>
            {
                receivedNPC = npc;
                receivedService = service;
                calls++;
            };

            for (int i = 0; i < npcs.Length; i++)
            {
                dialogue.TryStart(npcs[i]);

                GoToLastLine(dialogue);

                DialogueResult result =
                    dialogue.TrySelectService();

                Check(
                    result == DialogueResult.Success &&
                    ReferenceEquals(receivedNPC, npcs[i]) &&
                    receivedService == Expected[i].Service &&
                    calls == i + 1,
                    $"Gửi đúng chức năng {Expected[i].Service}"
                );
            }

            Check(
                world.Player.Wallet.Silver == 0 &&
                world.Player.Wallet.Orb == 0 &&
                world.Player.Inventory.UsedSlots == 0,
                "DialogueRuntime không tự giao dịch"
            );
        }

        private static void TestMapChange()
        {
            MapRuntime world = NewWorld();

            using var dialogue = new DialogueRuntime(world);

            int closed = 0;

            dialogue.OnDialogueClosed += () => closed++;

            dialogue.TryStart(npcs[0]);

            world.TryTravelTo(forest);

            Check(
                !dialogue.IsOpen && closed == 1,
                "Đổi Map tự đóng hội thoại"
            );

            Check(
                dialogue.TryStart(npcs[0]) ==
                DialogueResult.WrongMap,
                "Không mở lại NPC sau khi đã rời Map"
            );

            world.TryTravelTo(hub);

            Check(
                dialogue.TryStart(npcs[0]) ==
                DialogueResult.Success &&
                dialogue.CurrentLineIndex == 0,
                "Trở về thành có thể tương tác lại"
            );
        }

        private static void TestRepeatedCallback()
        {
            using var dialogue =
                new DialogueRuntime(NewWorld());

            int calls = 0;

            DialogueResult nestedStart = DialogueResult.Success;
            DialogueResult nestedService = DialogueResult.Success;

            dialogue.OnServiceRequested += (npc, service) =>
            {
                calls++;

                if (calls == 1)
                {
                    nestedStart = dialogue.TryStart(npc);

                    nestedService =
                        dialogue.TrySelectService();
                }
            };

            dialogue.TryStart(npcs[0]);

            GoToLastLine(dialogue);

            dialogue.TrySelectService();

            Check(
                nestedStart == DialogueResult.Busy &&
                nestedService == DialogueResult.Busy,
                "Chặn callback tương tác lặp"
            );

            Check(
                calls == 1 && !dialogue.IsOpen,
                "Chỉ phát một yêu cầu chức năng"
            );
        }

        private static void TestDeadPlayer()
        {
            MapRuntime world = NewWorld();

            using var dialogue = new DialogueRuntime(world);

            dialogue.TryStart(npcs[0]);

            world.Player.Stats.TakeDamage(
                world.Player.Stats.CurrentHP
            );

            Check(
                dialogue.TryNext() == DialogueResult.PlayerDead &&
                dialogue.TrySelectService() ==
                DialogueResult.PlayerDead,
                "Player tử trận không tiếp tục hội thoại"
            );

            dialogue.TryCancel();

            Check(
                dialogue.TryStart(npcs[0]) ==
                DialogueResult.PlayerDead,
                "Player tử trận không mở hội thoại mới"
            );
        }

        private static void TestDispose()
        {
            MapRuntime world = NewWorld();

            var dialogue = new DialogueRuntime(world);

            dialogue.TryStart(npcs[0]);

            dialogue.Dispose();
            dialogue.Dispose();

            Check(
                !dialogue.IsOpen &&
                dialogue.TryStart(npcs[0]) ==
                DialogueResult.Disposed,
                "Dispose an toàn và không cho mở lại"
            );

            Check(
                dialogue.TryNext() == DialogueResult.Disposed &&
                dialogue.TryCancel() == DialogueResult.Disposed &&
                dialogue.TrySelectService() ==
                DialogueResult.Disposed,
                "Không thao tác sau Dispose"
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