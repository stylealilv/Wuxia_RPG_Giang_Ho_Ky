// [NEW] MapUIController.cs

using System;
using System.Collections.Generic;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.World;
using GiangHoKy.UI.Combat;
using GiangHoKy.UI.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GiangHoKy.UI.World
{
    public sealed class MapUIController : MonoBehaviour
    {
        [Serializable]
        private sealed class PortalView
        {
            [SerializeField] private MapDataSO destination;
            [SerializeField] private Button button;
            [SerializeField] private TMP_Text buttonText;

            public MapDataSO Destination => destination;
            public Button Button => button;

            private UnityAction clickHandler;

            public bool IsValid()
            {
                return destination != null &&
                       destination.IsValid() &&
                       button != null &&
                       buttonText != null &&
                       buttonText.transform.IsChildOf(button.transform);
            }

            // Đăng ký click một lần cho mỗi cổng.
            public void Bind(Action<MapDataSO> callback)
            {
                Unbind();

                clickHandler = () => callback(destination);

                button.onClick.AddListener(clickHandler);
            }

            public void Unbind()
            {
                if (button != null && clickHandler != null)
                {
                    button.onClick.RemoveListener(clickHandler);
                }

                clickHandler = null;
            }

            // Cổng bị khóa vẫn nhận click để giải thích điều kiện.
            public void Refresh(MapRuntime runtime)
            {
                bool visible = runtime.HasPortalTo(destination);

                button.gameObject.SetActive(visible);

                if (!visible)
                {
                    return;
                }

                MapTravelResult result =
                    runtime.CanTravelTo(destination);

                bool unlocked =
                    result == MapTravelResult.Success;

                string status = unlocked
                    ? "<color=#83D69A>Di chuyển</color>"
                    : "<color=#FF917D>Đã khóa</color>";

                buttonText.text =
                    $"{destination.MapName}\n<size=19>{status}</size>";

                button.interactable = true;
            }
        }

        [Header("Hệ thống")]
        [SerializeField] private PlayerSession playerSession;
        [SerializeField] private CombatUIController combatUI;
        [SerializeField] private InventoryUIController inventoryUI;

        [Header("Dữ liệu bản đồ")]
        [SerializeField] private MapDataSO tutorialMap;

        [SerializeField]
        private PortalView[] portals = new PortalView[4];

        [Header("Nền bản đồ")]
        [SerializeField] private Image mapBackground;
        [SerializeField] private Sprite placeholderBackground;

        [Header("Thông tin khu vực")]
        [SerializeField] private TMP_Text mapNameText;
        [SerializeField] private TMP_Text mapDescriptionText;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Thông tin người chơi")]
        [SerializeField] private TMP_Text playerNameText;
        [SerializeField] private TMP_Text playerStatsText;
        [SerializeField] private TMP_Text silverText;
        [SerializeField] private TMP_Text orbText;

        [Header("Thao tác")]
        [SerializeField] private Button inventoryButton;

        private MapRuntime runtime;
        private PlayerRuntime player;

        private bool isInitialized;
        private bool isBound;

        public MapRuntime Runtime => runtime;

        public MapDataSO CurrentMap =>
            runtime != null ? runtime.CurrentMap : null;

        private void OnEnable()
        {
            if (!Initialize())
            {
                return;
            }

            Bind();

            RefreshAll();
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // Khởi tạo MapRuntime một lần trong phiên chơi.
        private bool Initialize()
        {
            if (isInitialized)
            {
                if (!ReferenceEquals(playerSession.Player, player))
                {
                    Debug.LogError(
                        "[MapUIController] PlayerRuntime đã thay đổi.",
                        this
                    );

                    return false;
                }

                return true;
            }

            if (!ValidateReferences())
            {
                return false;
            }

            if (!playerSession.Initialize())
            {
                return false;
            }

            player = playerSession.Player;

            var catalog = new List<MapDataSO>
            {
                tutorialMap
            };

            foreach (PortalView portal in portals)
            {
                catalog.Add(portal.Destination);
            }

            try
            {
                runtime = new MapRuntime(player, catalog);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError(
                    $"[MapUIController] {exception.Message}",
                    this
                );

                return false;
            }

            isInitialized = true;

            return true;
        }

        // Kiểm tra reference và cấu hình bốn cổng MVP.
        private bool ValidateReferences()
        {
            if (playerSession == null ||
                combatUI == null ||
                inventoryUI == null ||
                tutorialMap == null ||
                mapBackground == null ||
                placeholderBackground == null ||
                mapNameText == null ||
                mapDescriptionText == null ||
                feedbackText == null ||
                playerNameText == null ||
                playerStatsText == null ||
                silverText == null ||
                orbText == null ||
                inventoryButton == null)
            {
                Debug.LogError(
                    "[MapUIController] Thiếu reference trong Inspector.",
                    this
                );

                return false;
            }

            if (!tutorialMap.IsValid() ||
                tutorialMap.Type != MapType.Tutorial)
            {
                Debug.LogError(
                    "[MapUIController] Tutorial Map không hợp lệ.",
                    this
                );

                return false;
            }

            if (portals == null || portals.Length != 4)
            {
                Debug.LogError(
                    "[MapUIController] MVP cần đúng bốn cổng.",
                    this
                );

                return false;
            }

            var buttons = new HashSet<Button>();
            var ids = new HashSet<string>(StringComparer.Ordinal);

            buttons.Add(inventoryButton);
            ids.Add(tutorialMap.MapId);

            int hubCount = 0;
            int explorationCount = 0;
            int bossCount = 0;

            for (int i = 0; i < portals.Length; i++)
            {
                PortalView portal = portals[i];

                if (portal == null || !portal.IsValid())
                {
                    Debug.LogError(
                        $"[MapUIController] Portal {i} không hợp lệ.",
                        this
                    );

                    return false;
                }

                if (!buttons.Add(portal.Button) ||
                    !ids.Add(portal.Destination.MapId))
                {
                    Debug.LogError(
                        $"[MapUIController] Portal {i} trùng Button hoặc MapId.",
                        this
                    );

                    return false;
                }

                switch (portal.Destination.Type)
                {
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

            if (hubCount != 1 ||
                explorationCount != 2 ||
                bossCount != 1)
            {
                Debug.LogError(
                    "[MapUIController] Cần một Hub, hai vùng khám phá và một Boss.",
                    this
                );

                return false;
            }

            return true;
        }

        // Kết nối event runtime với giao diện.
        private void Bind()
        {
            if (isBound)
            {
                return;
            }

            runtime.OnMapChanged += HandleMapChanged;
            runtime.OnProgressChanged += HandleProgressChanged;

            player.Stats.OnHPChanged += HandleStatsChanged;
            player.Stats.OnMPChanged += HandleStatsChanged;

            player.Wallet.OnBalanceChanged += HandleBalanceChanged;

            inventoryButton.onClick.AddListener(OpenInventory);

            foreach (PortalView portal in portals)
            {
                portal.Bind(HandlePortalClicked);
            }

            isBound = true;
        }

        private void Unbind()
        {
            if (!isBound)
            {
                return;
            }

            runtime.OnMapChanged -= HandleMapChanged;
            runtime.OnProgressChanged -= HandleProgressChanged;

            player.Stats.OnHPChanged -= HandleStatsChanged;
            player.Stats.OnMPChanged -= HandleStatsChanged;

            player.Wallet.OnBalanceChanged -= HandleBalanceChanged;

            if (inventoryButton != null)
            {
                inventoryButton.onClick.RemoveListener(OpenInventory);
            }

            foreach (PortalView portal in portals)
            {
                portal.Unbind();
            }

            isBound = false;
        }

        // Đồng bộ toàn bộ giao diện khi mở MapPanel.
        public void RefreshAll()
        {
            if (!isInitialized || !isBound)
            {
                return;
            }

            RefreshMap();
            RefreshPlayer();
            RefreshWallet();
            RefreshPortals();

            ShowMapHint();
        }

        // Cập nhật nền, tên và mô tả Map.
        private void RefreshMap()
        {
            MapDataSO map = runtime.CurrentMap;

            mapNameText.text = map.MapName.ToUpperInvariant();

            mapDescriptionText.text = map.Description;

            mapBackground.sprite = map.HasBackground
                ? map.Background
                : placeholderBackground;

            mapBackground.color = map.HasBackground
                ? Color.white
                : map.BackgroundColor;
        }

        private void RefreshPlayer()
        {
            CharacterStats stats = player.Stats;

            playerNameText.text = stats.CharacterName;

            playerStatsText.text =
                $"<color=#FF917D>HP {stats.CurrentHP}/{stats.MaxHP}</color>" +
                "     " +
                $"<color=#83C7F5>MP {stats.CurrentMP}/{stats.MaxMP}</color>";
        }

        private void RefreshWallet()
        {
            silverText.text =
                $"Ngân lượng: {player.Wallet.Silver}";

            orbText.text =
                $"Linh Châu: {player.Wallet.Orb}";
        }

        private void RefreshPortals()
        {
            if (runtime.IsTraveling)
            {
                return;
            }

            foreach (PortalView portal in portals)
            {
                portal.Refresh(runtime);
            }
        }

        private void HandleStatsChanged(int current, int maximum)
        {
            RefreshPlayer();

            if (!runtime.IsTraveling)
            {
                RefreshPortals();
            }
        }

        private void HandleBalanceChanged(int silver, int orb)
        {
            RefreshWallet();
        }

        // Event chạy khi MapRuntime vẫn đang khóa chuyển Map.
        private void HandleMapChanged(
            MapDataSO previousMap,
            MapDataSO currentMap)
        {
            RefreshMap();

            ShowFeedback(
                $"Bạn đã đến {currentMap.MapName}.",
                false
            );
        }

        private void HandleProgressChanged()
        {
            RefreshPortals();
            ShowMapHint();
        }

        // Kiểm tra trạng thái màn hình trước khi tương tác.
        private bool CanInteract()
        {
            if (!isInitialized ||
                !isBound ||
                !isActiveAndEnabled ||
                runtime.IsTraveling)
            {
                return false;
            }

            if (!ReferenceEquals(playerSession.Player, player))
            {
                ShowFeedback(
                    "Dữ liệu nhân vật đã thay đổi.",
                    true
                );

                return false;
            }

            if (inventoryUI.IsOpen)
            {
                return false;
            }

            if (combatUI.gameObject.activeInHierarchy ||
                combatUI.IsProcessing ||
                combatUI.State == CombatState.PlayerTurn ||
                combatUI.State == CombatState.EnemyTurn)
            {
                ShowFeedback(
                    "Không thể tương tác khi đang chiến đấu.",
                    true
                );

                return false;
            }

            return true;
        }

        // Yêu cầu MapRuntime quyết định có được di chuyển.
        private void HandlePortalClicked(MapDataSO destination)
        {
            if (!CanInteract())
            {
                return;
            }

            MapTravelResult result =
                runtime.TryTravelTo(destination);

            // TryTravelTo đã giải phóng khóa tại thời điểm này.
            RefreshPortals();

            if (result != MapTravelResult.Success)
            {
                ShowFeedback(
                    GetTravelError(result),
                    true
                );
            }
        }

        // Chuyển mã lỗi thành thông báo cho người chơi.
        private static string GetTravelError(
            MapTravelResult result)
        {
            switch (result)
            {
                case MapTravelResult.TutorialRequired:
                    return "Hãy đánh bại yêu thú hướng dẫn để mở cổng.";

                case MapTravelResult.GoldenCoreRequired:
                    return "Bạn cần đạt cảnh giới Kim Đan để vào khu vực này.";

                case MapTravelResult.EliteRequired:
                    return "Bạn cần đánh bại ít nhất một yêu thú Tinh Anh.";

                case MapTravelResult.PlayerDead:
                    return "Bạn đã kiệt sức, không thể di chuyển.";

                case MapTravelResult.NoPortal:
                    return "Không có cổng dẫn đến khu vực này.";

                case MapTravelResult.SameMap:
                    return "Bạn đang ở khu vực này.";

                case MapTravelResult.TravelInProgress:
                    return "Đang di chuyển.";

                default:
                    return "Không thể di chuyển đến khu vực này.";
            }
        }

        // Mở hành trang hiện có của PlayerSession.
        private void OpenInventory()
        {
            if (!CanInteract())
            {
                return;
            }

            inventoryUI.Open();
        }

        private void ShowMapHint()
        {
            string message;

            switch (runtime.CurrentMap.Type)
            {
                case MapType.Tutorial:

                    message = runtime.TutorialCompleted
                        ? "Cổng đến Cửu Thiên Các đã mở."
                        : "Đánh bại yêu thú hướng dẫn để mở cổng.";

                    break;

                case MapType.Hub:

                    message = "Chọn cổng để di chuyển đến khu vực khác.";

                    break;

                case MapType.Exploration:

                    message = "Khám phá khu vực hoặc trở về Cửu Thiên Các.";

                    break;

                case MapType.Boss:

                    message = "Ma khí dày đặc. Hãy chuẩn bị kỹ trước khi giao chiến.";

                    break;

                default:

                    message = string.Empty;

                    break;
            }

            ShowFeedback(message, false);
        }

        private void ShowFeedback(string message, bool warning)
        {
            feedbackText.text = message;

            feedbackText.color = warning
                ? new Color32(255, 145, 125, 255)
                : new Color32(216, 182, 117, 255);
        }

#if UNITY_EDITOR

        private bool CanRunTest()
        {
            if (!Application.isPlaying ||
                !isInitialized ||
                !isBound)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode và MapPanel trước khi test.",
                    this
                );

                return false;
            }

            return CanInteract();
        }

        // Mô phỏng chiến thắng quái hướng dẫn.
        [ContextMenu("Test/01 - Complete Tutorial")]
        private void TestCompleteTutorial()
        {
            if (!CanRunTest())
            {
                return;
            }

            bool success = runtime.CompleteTutorial();

            ShowFeedback(
                success
                    ? "Đã mở cổng đến Cửu Thiên Các."
                    : "Không thể hoàn thành hướng dẫn tại đây.",
                !success
            );
        }

        // Mô phỏng đạt cảnh giới Kim Đan.
        [ContextMenu("Test/02 - Reach Golden Core")]
        private void TestReachGoldenCore()
        {
            if (!CanRunTest())
            {
                return;
            }

            bool success = runtime.MarkGoldenCoreReached();

            ShowFeedback(
                success
                    ? "Đã ghi nhận cảnh giới Kim Đan."
                    : "Không thể cập nhật cảnh giới.",
                !success
            );
        }

        // Mô phỏng chiến thắng Elite tại vùng khám phá.
        [ContextMenu("Test/03 - Defeat Elite")]
        private void TestDefeatElite()
        {
            if (!CanRunTest())
            {
                return;
            }

            bool success = runtime.MarkEliteDefeated();

            ShowFeedback(
                success
                    ? "Đã ghi nhận chiến thắng yêu thú Tinh Anh."
                    : "Hãy thực hiện tại khu vực khám phá.",
                !success
            );
        }

        [ContextMenu("Test/04 - Print Map Status")]
        private void TestPrintMapStatus()
        {
            if (!Application.isPlaying || !isInitialized)
            {
                return;
            }

            Debug.Log(
                $"[MapUIController]\n" +
                $"Current Map: {runtime.CurrentMap.MapName}\n" +
                $"Map ID: {runtime.CurrentMapId}\n" +
                $"Previous Map: {runtime.PreviousMap?.MapName ?? "None"}\n" +
                $"Tutorial: {runtime.TutorialCompleted}\n" +
                $"Golden Core: {runtime.HasReachedGoldenCore}\n" +
                $"Elite: {runtime.HasDefeatedElite}\n" +
                $"Boss Unlocked: {runtime.CanEnterBoss}\n" +
                $"Shared Player: {ReferenceEquals(runtime.Player, playerSession.Player)}\n" +
                $"HP: {player.Stats.CurrentHP}/{player.Stats.MaxHP}\n" +
                $"MP: {player.Stats.CurrentMP}/{player.Stats.MaxMP}\n" +
                $"Silver: {player.Wallet.Silver}\n" +
                $"Orb: {player.Wallet.Orb}\n" +
                $"Inventory: {player.Inventory.UsedSlots}/{player.Inventory.Capacity}",
                this
            );
        }

        [ContextMenu("Test/05 - Refresh Map UI")]
        private void TestRefreshMapUI()
        {
            if (CanRunTest())
            {
                RefreshAll();
            }
        }

#endif
    }
}