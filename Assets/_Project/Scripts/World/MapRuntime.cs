// [NEW] MapRuntime.cs

using System;
using System.Collections.Generic;
using GiangHoKy.Character;

namespace GiangHoKy.World
{
    // Kết quả yêu cầu di chuyển qua cổng.
    public enum MapTravelResult
    {
        Success = 0,
        InvalidMap = 1,
        SameMap = 2,
        NoPortal = 3,
        TutorialRequired = 4,
        GoldenCoreRequired = 5,
        EliteRequired = 6,
        PlayerDead = 7,
        TravelInProgress = 8
    }

    // Quản lý khu vực và điều kiện di chuyển trong phiên chơi.
    public sealed class MapRuntime
    {
        private readonly Dictionary<string, MapDataSO> maps =
            new Dictionary<string, MapDataSO>(
                StringComparer.Ordinal
            );

        private bool isTraveling;

        // Player dùng chung trong phiên chơi.
        public PlayerRuntime Player { get; }

        public MapDataSO CurrentMap { get; private set; }

        public MapDataSO PreviousMap { get; private set; }

        public string CurrentMapId => CurrentMap.MapId;

        public int MapCount => maps.Count;

        public bool IsTraveling => isTraveling;

        // Tiến trình mở khóa.
        public bool TutorialCompleted { get; private set; }

        public bool HasDefeatedElite { get; private set; }

        public bool HasReachedGoldenCore { get; private set; }

        public bool CanEnterBoss =>
            HasReachedGoldenCore && HasDefeatedElite;

        // Truyền Map cũ và Map mới sau khi di chuyển thành công.
        public event Action<MapDataSO, MapDataSO> OnMapChanged;

        // Thông báo khi điều kiện mở cổng thay đổi.
        public event Action OnProgressChanged;

        // Khởi tạo danh mục Map và khu vực bắt đầu.
        public MapRuntime(
            PlayerRuntime player,
            IEnumerable<MapDataSO> mapCatalog)
        {
            Player = player ??
                throw new ArgumentNullException(nameof(player));

            if (mapCatalog == null)
            {
                throw new ArgumentNullException(nameof(mapCatalog));
            }

            MapDataSO tutorialMap = null;
            MapDataSO hubMap = null;

            foreach (MapDataSO map in mapCatalog)
            {
                if (map == null || !map.IsValid())
                {
                    throw new ArgumentException(
                        "Danh mục chứa Map không hợp lệ.",
                        nameof(mapCatalog)
                    );
                }

                if (maps.ContainsKey(map.MapId))
                {
                    throw new ArgumentException(
                        $"MapId bị trùng: {map.MapId}",
                        nameof(mapCatalog)
                    );
                }

                maps.Add(map.MapId, map);

                if (map.Type == MapType.Tutorial)
                {
                    if (tutorialMap != null)
                    {
                        throw new ArgumentException(
                            "Chỉ được có một Map hướng dẫn.",
                            nameof(mapCatalog)
                        );
                    }

                    tutorialMap = map;
                }

                if (map.Type == MapType.Hub)
                {
                    if (hubMap != null)
                    {
                        throw new ArgumentException(
                            "Chỉ được có một thành chính.",
                            nameof(mapCatalog)
                        );
                    }

                    hubMap = map;
                }
            }

            if (tutorialMap == null || hubMap == null)
            {
                throw new ArgumentException(
                    "Danh mục phải có Map hướng dẫn và thành chính.",
                    nameof(mapCatalog)
                );
            }

            CurrentMap = tutorialMap;
            PreviousMap = null;
        }

        // Tìm Map theo ID ổn định.
        public MapDataSO GetMap(string mapId)
        {
            if (string.IsNullOrWhiteSpace(mapId))
            {
                return null;
            }

            return maps.TryGetValue(mapId, out MapDataSO map)
                ? map
                : null;
        }

        // Kiểm tra Map có thuộc danh mục hiện tại hay không.
        private bool IsRegisteredMap(MapDataSO map)
        {
            if (map == null ||
                string.IsNullOrWhiteSpace(map.MapId))
            {
                return false;
            }

            return maps.TryGetValue(
                       map.MapId,
                       out MapDataSO registeredMap
                   ) &&
                   ReferenceEquals(registeredMap, map);
        }

        // Kiểm tra có cổng nối giữa hai khu vực.
        // Chưa xét điều kiện mở khóa.
        public bool HasPortalTo(MapDataSO destination)
        {
            if (!IsRegisteredMap(destination) ||
                ReferenceEquals(CurrentMap, destination))
            {
                return false;
            }

            switch (CurrentMap.Type)
            {
                case MapType.Tutorial:
                    return destination.Type == MapType.Hub;

                case MapType.Hub:
                    return destination.Type == MapType.Exploration ||
                           destination.Type == MapType.Boss;

                case MapType.Exploration:
                case MapType.Boss:
                    return destination.Type == MapType.Hub;

                default:
                    return false;
            }
        }

        // Kiểm tra toàn bộ điều kiện mà không thay đổi dữ liệu.
        public MapTravelResult CanTravelTo(MapDataSO destination)
        {
            if (isTraveling)
            {
                return MapTravelResult.TravelInProgress;
            }

            if (!IsRegisteredMap(destination))
            {
                return MapTravelResult.InvalidMap;
            }

            if (ReferenceEquals(CurrentMap, destination))
            {
                return MapTravelResult.SameMap;
            }

            if (Player.Stats.IsDead)
            {
                return MapTravelResult.PlayerDead;
            }

            if (!HasPortalTo(destination))
            {
                return MapTravelResult.NoPortal;
            }

            // Cổng hướng dẫn cần chiến thắng quái đầu tiên.
            if (CurrentMap.Type == MapType.Tutorial &&
                !TutorialCompleted)
            {
                return MapTravelResult.TutorialRequired;
            }

            // Cổng Boss yêu cầu đủ hai điều kiện.
            if (destination.Type == MapType.Boss)
            {
                if (!HasReachedGoldenCore)
                {
                    return MapTravelResult.GoldenCoreRequired;
                }

                if (!HasDefeatedElite)
                {
                    return MapTravelResult.EliteRequired;
                }
            }

            return MapTravelResult.Success;
        }

        // Thực hiện chuyển Map sau khi xác thực toàn bộ điều kiện.
        public MapTravelResult TryTravelTo(MapDataSO destination)
        {
            MapTravelResult result = CanTravelTo(destination);

            if (result != MapTravelResult.Success)
            {
                return result;
            }

            isTraveling = true;

            try
            {
                PreviousMap = CurrentMap;
                CurrentMap = destination;

                OnMapChanged?.Invoke(
                    PreviousMap,
                    CurrentMap
                );

                return MapTravelResult.Success;
            }
            finally
            {
                isTraveling = false;
            }
        }

        // Đánh dấu chiến thắng quái hướng dẫn.
        public bool CompleteTutorial()
        {
            if (isTraveling ||
                TutorialCompleted ||
                CurrentMap.Type != MapType.Tutorial ||
                Player.Stats.IsDead)
            {
                return false;
            }

            TutorialCompleted = true;

            OnProgressChanged?.Invoke();

            return true;
        }

        // Ghi nhận đã từng chiến thắng Elite.
        public bool MarkEliteDefeated()
        {
            if (isTraveling ||
                HasDefeatedElite ||
                Player.Stats.IsDead ||
                CurrentMap.Type != MapType.Exploration)
            {
                return false;
            }

            HasDefeatedElite = true;

            OnProgressChanged?.Invoke();

            return true;
        }

        // Ghi nhận đã đạt cảnh giới Kim Đan trở lên.
        public bool MarkGoldenCoreReached()
        {
            if (isTraveling ||
                HasReachedGoldenCore ||
                Player.Stats.IsDead)
            {
                return false;
            }

            HasReachedGoldenCore = true;

            OnProgressChanged?.Invoke();

            return true;
        }
    }
}