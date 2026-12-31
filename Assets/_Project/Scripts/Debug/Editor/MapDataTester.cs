// [NEW] MapDataTester.cs

using System;
using System.Collections.Generic;
using GiangHoKy.World;
using UnityEditor;
using UnityEngine;

namespace GiangHoKy.Testing
{
    public static class MapDataTester
    {
        private const string Root =
            "Assets/_Project/Data/Maps/";

        private static int passed;
        private static int failed;

        // Dữ liệu mong đợi của năm khu vực MVP.
        private static readonly (
            string File,
            string Id,
            string Name,
            MapType Type
        )[] ExpectedMaps =
        {
            (
                "Map_ThienDiaGioi",
                "map_thien_dia_gioi",
                "Thiên Địa Giới",
                MapType.Tutorial
            ),
            (
                "Map_CuuThienCac",
                "map_cuu_thien_cac",
                "Cửu Thiên Các",
                MapType.Hub
            ),
            (
                "Map_LuuQuynhVu",
                "map_luu_quynh_vu",
                "Lưu Quỳnh Vũ",
                MapType.Exploration
            ),
            (
                "Map_TuyetTinhCoc",
                "map_tuyet_tinh_coc",
                "Tuyệt Tình Cốc",
                MapType.Exploration
            ),
            (
                "Map_LoiVanAmGioi",
                "map_loi_van_am_gioi",
                "Lôi Vân Âm Giới",
                MapType.Boss
            )
        };

        [MenuItem("Giang Ho Ky/Testing/Run Map Data Tests")]
        public static void RunTests()
        {
            passed = 0;
            failed = 0;

            try
            {
                TestExpectedMaps();
                TestMapCatalog();
            }
            catch (Exception exception)
            {
                failed++;

                Debug.LogException(exception);
            }

            string summary =
                $"[MapDataTester] PASS {passed}/" +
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

        // Kiểm tra từng asset theo cấu hình đã thống nhất.
        private static void TestExpectedMaps()
        {
            foreach (var expected in ExpectedMaps)
            {
                string path = Root + expected.File + ".asset";

                MapDataSO map =
                    AssetDatabase.LoadAssetAtPath<MapDataSO>(
                        path
                    );

                Check(
                    map != null,
                    $"{expected.File} tồn tại"
                );

                if (map == null)
                {
                    continue;
                }

                Check(
                    map.IsValid(),
                    $"{expected.Name} có dữ liệu hợp lệ"
                );

                Check(
                    map.MapId == expected.Id,
                    $"{expected.Name} đúng MapId"
                );

                Check(
                    map.MapName == expected.Name,
                    $"{expected.File} đúng tên hiển thị"
                );

                Check(
                    map.Type == expected.Type,
                    $"{expected.Name} đúng loại Map"
                );

                Check(
                    !string.IsNullOrWhiteSpace(map.Description),
                    $"{expected.Name} có mô tả"
                );

                Check(
                    map.BackgroundColor.a > 0f,
                    $"{expected.Name} có nền hiển thị được"
                );
            }
        }

        // Kiểm tra toàn bộ danh mục Map trong project.
        private static void TestMapCatalog()
        {
            string[] guids = AssetDatabase.FindAssets(
                "t:MapDataSO",
                new[] { "Assets/_Project" }
            );

            Check(
                guids.Length == ExpectedMaps.Length,
                "Có đúng 5 Map asset trong MVP"
            );

            var ids = new HashSet<string>(
                StringComparer.Ordinal
            );

            int tutorialCount = 0;
            int hubCount = 0;
            int explorationCount = 0;
            int bossCount = 0;

            foreach (string guid in guids)
            {
                string path =
                    AssetDatabase.GUIDToAssetPath(guid);

                MapDataSO map =
                    AssetDatabase.LoadAssetAtPath<MapDataSO>(
                        path
                    );

                if (map == null)
                {
                    Check(false, $"Không thể đọc {path}");
                    continue;
                }

                Check(
                    ids.Add(map.MapId),
                    $"MapId duy nhất: {map.MapId}"
                );

                switch (map.Type)
                {
                    case MapType.Tutorial:
                        tutorialCount++;
                        break;

                    case MapType.Hub:
                        hubCount++;
                        break;

                    case MapType.Exploration:
                        explorationCount++;
                        break;

                    case MapType.Boss:
                        bossCount++;
                        break;
                }
            }

            Check(
                tutorialCount == 1,
                "Có một khu vực hướng dẫn"
            );

            Check(
                hubCount == 1,
                "Có một thành chính"
            );

            Check(
                explorationCount == 2,
                "Có hai khu vực khám phá"
            );

            Check(
                bossCount == 1,
                "Có một khu vực Boss"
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