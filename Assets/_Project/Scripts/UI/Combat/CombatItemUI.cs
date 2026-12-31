// [NEW] CombatItemUI.cs

using System;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Combat
{
    public sealed class CombatItemUI : MonoBehaviour
    {
        [Serializable]
        private sealed class ItemRow
        {
            [SerializeField] private ConsumableDataSO item;
            [SerializeField] private Button button;
            [SerializeField] private TMP_Text itemNameText;
            [SerializeField] private TMP_Text quantityText;
            [SerializeField] private TMP_Text descriptionText;
            [SerializeField] private TMP_Text previewText;

            public ConsumableDataSO Item => item;
            public Button Button => button;

            // Kiểm tra reference của từng dòng thuốc.
            public bool IsValid()
            {
                return item != null &&
                       item.IsValid() &&
                       item.ConsumableType == ConsumableType.Recovery &&
                       item.CanUseInCombat &&
                       button != null &&
                       itemNameText != null &&
                       quantityText != null &&
                       descriptionText != null &&
                       previewText != null;
            }

            // Hiển thị số lượng, hiệu quả và lý do bị khóa.
            public void Refresh(
                PlayerRuntime player,
                CombatSystem combat,
                bool isProcessing)
            {
                int quantity = player.Inventory.GetQuantity(
                    item.ItemId
                );

                CombatActionResult result =
                    combat.GetItemRecoveryPreview(
                        player,
                        item,
                        out int hpRecovery,
                        out int mpRecovery
                    );

                bool available =
                    result == CombatActionResult.Success &&
                    !isProcessing;

                button.interactable = available;

                itemNameText.text = item.ItemName;
                quantityText.text = $"×{quantity}";

                quantityText.color = quantity > 0
                    ? new Color32(240, 204, 117, 255)
                    : new Color32(255, 145, 125, 255);

                bool isHP = item.HPRecoveryPercent > 0;

                descriptionText.text = isHP
                    ? $"Hồi {item.HPRecoveryPercent}% HP tối đa"
                    : $"Hồi {item.MPRecoveryPercent}% MP tối đa";

                if (result == CombatActionResult.Success)
                {
                    previewText.text = isHP
                        ? $"+{hpRecovery} HP"
                        : $"+{mpRecovery} MP";

                    previewText.color = isHP
                        ? new Color32(131, 214, 154, 255)
                        : new Color32(131, 199, 245, 255);

                    return;
                }

                previewText.color =
                    new Color32(255, 145, 125, 255);

                switch (result)
                {
                    case CombatActionResult.ItemNotFound:
                        previewText.text = "Đã hết";
                        break;

                    case CombatActionResult.NoRecoveryNeeded:
                        previewText.text = isHP
                            ? "HP đã đầy"
                            : "MP đã đầy";
                        break;

                    case CombatActionResult.InvalidState:
                        previewText.text = "Chờ lượt";
                        break;

                    default:
                        previewText.text = "Không thể dùng";
                        break;
                }
            }
        }

        [Header("Cửa sổ đan dược")]
        [SerializeField] private GameObject itemPanel;
        [SerializeField] private TMP_Text playerStatusText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private Button cancelButton;

        [Header("Đan dược hồi phục")]
        [SerializeField] private ItemRow hpPill = new ItemRow();
        [SerializeField] private ItemRow mpPill = new ItemRow();

        private CombatSystem combat;
        private PlayerRuntime player;

        private bool isInitialized;
        private bool isVisible;
        private bool isProcessing;
        private bool isSubscribed;

        public bool IsVisible => isVisible;

        // Controller sẽ tiếp nhận yêu cầu sử dụng và hủy.
        public event Action<ConsumableDataSO> OnItemRequested;
        public event Action OnCancelRequested;

        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            isInitialized = true;

            Hide();
        }

        private void OnEnable()
        {
            if (!isInitialized)
            {
                return;
            }

            hpPill.Button.onClick.AddListener(HandleHPClicked);
            mpPill.Button.onClick.AddListener(HandleMPClicked);
            cancelButton.onClick.AddListener(HandleCancelClicked);
        }

        private void OnDisable()
        {
            if (!isInitialized)
            {
                return;
            }

            if (hpPill.Button != null)
            {
                hpPill.Button.onClick.RemoveListener(HandleHPClicked);
            }

            if (mpPill.Button != null)
            {
                mpPill.Button.onClick.RemoveListener(HandleMPClicked);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(
                    HandleCancelClicked
                );
            }

            Hide();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private bool ValidateReferences()
        {
            if (itemPanel == null ||
                playerStatusText == null ||
                feedbackText == null ||
                cancelButton == null ||
                hpPill == null ||
                mpPill == null ||
                !hpPill.IsValid() ||
                !mpPill.IsValid())
            {
                Debug.LogError(
                    "[CombatItemUI] Thiếu reference hoặc dữ liệu đan dược.",
                    this
                );

                return false;
            }

            if (itemPanel == gameObject ||
                transform.IsChildOf(itemPanel.transform))
            {
                Debug.LogError(
                    "[CombatItemUI] Hãy gắn script trên CombatPanel.",
                    this
                );

                return false;
            }

            if (hpPill.Button == mpPill.Button ||
                hpPill.Button == cancelButton ||
                mpPill.Button == cancelButton ||
                hpPill.Item == mpPill.Item)
            {
                Debug.LogError(
                    "[CombatItemUI] Các Button hoặc Item bị gán trùng.",
                    this
                );

                return false;
            }

            if (hpPill.Item.HPRecoveryPercent <= 0 ||
                hpPill.Item.MPRecoveryPercent != 0 ||
                mpPill.Item.MPRecoveryPercent <= 0 ||
                mpPill.Item.HPRecoveryPercent != 0)
            {
                Debug.LogError(
                    "[CombatItemUI] Gán sai loại đan hồi HP hoặc MP.",
                    this
                );

                return false;
            }

            return true;
        }

        // Mở cửa sổ với Player và CombatSystem dùng chung.
        public bool Show(
            CombatSystem activeCombat,
            PlayerRuntime activePlayer)
        {
            if (!isInitialized ||
                !isActiveAndEnabled ||
                isVisible ||
                activeCombat == null ||
                activePlayer == null ||
                activeCombat.State != CombatState.PlayerTurn ||
                activePlayer.Stats.IsDead ||
                !ReferenceEquals(
                    activeCombat.Player,
                    activePlayer.Stats))
            {
                return false;
            }

            combat = activeCombat;
            player = activePlayer;

            isProcessing = false;
            isVisible = true;

            Subscribe();

            itemPanel.SetActive(true);

            ShowFeedback(
                "Sử dụng đan dược sẽ tốn một lượt.",
                false
            );

            Refresh();

            return true;
        }

        // Đóng cửa sổ và giải phóng các reference runtime.
        public void Hide()
        {
            Unsubscribe();

            isVisible = false;
            isProcessing = false;

            combat = null;
            player = null;

            if (itemPanel != null)
            {
                itemPanel.SetActive(false);
            }

#if UNITY_EDITOR
            isTesting = false;
#endif
        }

        private void Subscribe()
        {
            if (isSubscribed)
            {
                return;
            }

            player.Inventory.OnInventoryChanged +=
                HandleInventoryChanged;

            player.Stats.OnHPChanged += HandleStatChanged;
            player.Stats.OnMPChanged += HandleStatChanged;

            combat.OnStateChanged += HandleCombatStateChanged;

            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed)
            {
                return;
            }

            if (player != null)
            {
                player.Inventory.OnInventoryChanged -=
                    HandleInventoryChanged;

                player.Stats.OnHPChanged -= HandleStatChanged;
                player.Stats.OnMPChanged -= HandleStatChanged;
            }

            if (combat != null)
            {
                combat.OnStateChanged -= HandleCombatStateChanged;
            }

            isSubscribed = false;
        }

        private void HandleInventoryChanged()
        {
            if (!isProcessing)
            {
                Refresh();
            }
        }

        private void HandleStatChanged(int current, int maximum)
        {
            if (!isProcessing)
            {
                Refresh();
            }
        }

        private void HandleCombatStateChanged(CombatState state)
        {
            if (isProcessing)
            {
                return;
            }

            if (state != CombatState.PlayerTurn)
            {
                Hide();
                return;
            }

            Refresh();
        }

        // Cập nhật giao diện theo dữ liệu runtime.
        public void Refresh()
        {
            if (!isVisible || player == null || combat == null)
            {
                return;
            }

            CharacterStats stats = player.Stats;

            playerStatusText.text =
                $"<color=#FF917D>Sinh lực " +
                $"{stats.CurrentHP}/{stats.MaxHP}</color>" +
                $"     <color=#83C7F5>Nội lực " +
                $"{stats.CurrentMP}/{stats.MaxMP}</color>";

            hpPill.Refresh(player, combat, isProcessing);
            mpPill.Refresh(player, combat, isProcessing);

            cancelButton.interactable = !isProcessing;
        }

        // Controller gọi khi CombatSystem từ chối yêu cầu.
        public void ShowError(CombatActionResult result)
        {
            if (!isVisible)
            {
                return;
            }

            isProcessing = false;

            string message;

            switch (result)
            {
                case CombatActionResult.ItemNotFound:
                    message = "Bạn đã hết loại đan dược này.";
                    break;

                case CombatActionResult.NoRecoveryNeeded:
                    message = "Chỉ số đã đầy, không cần hồi phục.";
                    break;

                case CombatActionResult.ItemNotAllowed:
                    message = "Không thể sử dụng loại đan này trong trận.";
                    break;

                case CombatActionResult.InvalidState:
                    message = "Hiện chưa đến lượt của bạn.";
                    break;

                case CombatActionResult.ItemConsumptionFailed:
                    message = "Không thể tiêu hao vật phẩm.";
                    break;

                default:
                    message = "Không thể sử dụng vật phẩm.";
                    break;
            }

            ShowFeedback(message, true);

            Refresh();
        }

        private void ShowFeedback(string message, bool warning)
        {
            feedbackText.text = message;

            feedbackText.color = warning
                ? new Color32(255, 145, 125, 255)
                : new Color32(216, 198, 167, 255);
        }

        private void HandleHPClicked()
        {
            RequestItem(hpPill);
        }

        private void HandleMPClicked()
        {
            RequestItem(mpPill);
        }

        // Chuyển yêu cầu cho Controller, không tự tiêu hao.
        private void RequestItem(ItemRow row)
        {
            if (!isVisible ||
                isProcessing ||
                !row.Button.IsInteractable())
            {
                return;
            }

            CombatActionResult validation =
                combat.CanUseItem(player, row.Item);

            if (validation != CombatActionResult.Success)
            {
                ShowError(validation);
                return;
            }

            isProcessing = true;

            hpPill.Button.interactable = false;
            mpPill.Button.interactable = false;
            cancelButton.interactable = false;

#if UNITY_EDITOR
            if (isTesting)
            {
                HandleTestItem(row.Item);
                return;
            }
#endif

            if (OnItemRequested == null)
            {
                ShowError(CombatActionResult.InvalidState);
                return;
            }

            OnItemRequested.Invoke(row.Item);
        }

        private void HandleCancelClicked()
        {
            if (!isVisible || isProcessing)
            {
                return;
            }

#if UNITY_EDITOR
            if (isTesting)
            {
                Hide();
                return;
            }
#endif

            Hide();

            OnCancelRequested?.Invoke();
        }

#if UNITY_EDITOR

        // Dữ liệu kiểm thử tách biệt PlayerSession thật.
        private bool isTesting;

        private void OpenTest(
            int damage,
            int spentMP,
            int hpQuantity,
            int mpQuantity)
        {
            if (!Application.isPlaying ||
                !isInitialized ||
                !isActiveAndEnabled)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this
                );

                return;
            }

            if (isVisible && !isTesting)
            {
                Debug.LogWarning(
                    "Hãy đóng cửa sổ vật phẩm thật trước khi test.",
                    this
                );

                return;
            }

            Hide();

            const string root = "Assets/_Project/Data/";

            CharacterDataSO baseData =
                UnityEditor.AssetDatabase
                    .LoadAssetAtPath<CharacterDataSO>(
                        root + "Characters/Player_BaseData.asset"
                    );

            EnemyDataSO enemy =
                UnityEditor.AssetDatabase
                    .LoadAssetAtPath<EnemyDataSO>(
                        root + "Enemies/Enemy_HuyetLang.asset"
                    );

            CombatConfigSO config =
                UnityEditor.AssetDatabase
                    .LoadAssetAtPath<CombatConfigSO>(
                        root + "Configs/CombatConfig.asset"
                    );

            if (baseData == null || enemy == null || config == null)
            {
                Debug.LogError(
                    "[CombatItemUI] Không tìm thấy asset kiểm thử.",
                    this
                );

                return;
            }

            PlayerRuntime testPlayer = new PlayerRuntime(baseData);

            CombatSystem testCombat = new CombatSystem(config);

            if (hpQuantity > 0)
            {
                testPlayer.Inventory.TryAddItem(
                    hpPill.Item,
                    hpQuantity
                );
            }

            if (mpQuantity > 0)
            {
                testPlayer.Inventory.TryAddItem(
                    mpPill.Item,
                    mpQuantity
                );
            }

            testPlayer.Stats.TakeDamage(damage);
            testPlayer.Stats.TrySpendMP(spentMP);

            if (!testCombat.StartCombat(testPlayer.Stats, enemy))
            {
                Debug.LogError(
                    "[CombatItemUI] Không thể tạo trận kiểm thử.",
                    this
                );

                return;
            }

            if (Show(testCombat, testPlayer))
            {
                isTesting = true;
            }
        }

        // Kiểm tra click bằng CombatSystem độc lập.
        private void HandleTestItem(ConsumableDataSO item)
        {
            CombatSystem testCombat = combat;
            PlayerRuntime testPlayer = player;

            CombatActionResult result =
                testCombat.TryUseItem(testPlayer, item);

            if (result != CombatActionResult.Success)
            {
                ShowError(result);
                return;
            }

            Debug.Log(
                $"[CombatItemUI Test]\n" +
                $"Item: {item.ItemName}\n" +
                $"HP Recovered: {testCombat.LastHPRecovered}\n" +
                $"MP Recovered: {testCombat.LastMPRecovered}\n" +
                $"HP: {testPlayer.Stats.CurrentHP}\n" +
                $"MP: {testPlayer.Stats.CurrentMP}\n" +
                $"Remaining: " +
                $"{testPlayer.Inventory.GetQuantity(item.ItemId)}\n" +
                $"State: {testCombat.State}",
                this
            );

            Hide();
        }

        [ContextMenu("Test/01 - Both Pills Available")]
        private void TestBothAvailable()
        {
            OpenTest(35, 40, 5, 3);
        }

        [ContextMenu("Test/02 - Full HP And MP")]
        private void TestFullResources()
        {
            OpenTest(0, 0, 5, 3);
        }

        [ContextMenu("Test/03 - Empty Inventory")]
        private void TestEmptyInventory()
        {
            OpenTest(50, 30, 0, 0);
        }

        [ContextMenu("Test/04 - Partial Recovery")]
        private void TestPartialRecovery()
        {
            OpenTest(5, 2, 2, 2);
        }

        [ContextMenu("Test/05 - Only HP Pill")]
        private void TestOnlyHP()
        {
            OpenTest(60, 30, 1, 0);
        }

        [ContextMenu("Test/06 - Only MP Pill")]
        private void TestOnlyMP()
        {
            OpenTest(30, 40, 0, 1);
        }

        [ContextMenu("Test/07 - Multiple Stacks")]
        private void TestMultipleStacks()
        {
            OpenTest(50, 40, 150, 120);
        }

        [ContextMenu("Test/08 - Refresh Runtime Data")]
        private void TestRefreshRuntimeData()
        {
            if (!Application.isPlaying ||
                !isTesting ||
                !isVisible)
            {
                return;
            }

            player.Stats.TakeDamage(10);
            player.Stats.TrySpendMP(5);

            player.Inventory.TryAddItem(hpPill.Item, 1);
            player.Inventory.TryAddItem(mpPill.Item, 1);
        }

        [ContextMenu("Test/09 - Hide")]
        private void TestHide()
        {
            if (Application.isPlaying && isTesting)
            {
                Hide();
            }
        }

#endif
    }
}