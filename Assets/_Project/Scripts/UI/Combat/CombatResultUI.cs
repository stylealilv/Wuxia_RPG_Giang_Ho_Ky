// [MODIFIED] CombatResultUI.cs

using System;
using GiangHoKy.Combat;
using GiangHoKy.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Combat
{
    public class CombatResultUI : MonoBehaviour
    {
        [Header("Cửa sổ kết quả")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultDescriptionText;
        [SerializeField] private Image centerDiamond;

        [Header("Thống kê trận đấu")]
        [SerializeField] private TMP_Text turnValueText;
        [SerializeField] private TMP_Text hpValueText;
        [SerializeField] private TMP_Text mpValueText;
        [SerializeField] private TMP_Text resultRecoveryText;

        [Header("Phần thưởng")]
        [SerializeField] private GameObject rewardPanel;
        [SerializeField] private GameObject silverReward;
        [SerializeField] private TMP_Text silverValueText;
        [SerializeField] private GameObject orbReward;
        [SerializeField] private TMP_Text orbValueText;
        [SerializeField] private GameObject rewardItemGroup;

        [Header("Thao tác")]
        [SerializeField] private Button continueButton;

        // [NEW] Đổi nội dung nút khi chưa nhận thưởng.
        [SerializeField] private TMP_Text continueButtonText;

        [Header("Màu kết quả")]
        [SerializeField]
        private Color victoryColor =
            new Color32(240, 204, 117, 255);

        [SerializeField]
        private Color defeatColor =
            new Color32(255, 85, 85, 255);

        [SerializeField]
        private Color escapeColor =
            new Color32(131, 199, 245, 255);

        [Header("Màu nội dung")]
        [SerializeField]
        private Color enemyColor =
            new Color32(233, 162, 59, 255);

        [SerializeField]
        private Color recoveryColor =
            new Color32(131, 214, 154, 255);

        [SerializeField]
        private Color silverColor =
            new Color32(240, 199, 94, 255);

        [SerializeField]
        private Color orbColor =
            new Color32(195, 160, 255, 255);

        private bool isInitialized;
        private bool isVisible;

        private CombatState currentResult = CombatState.None;

        // [NEW] Cache các slot có sẵn trong RewardItemGroup.
        private GameObject[] rewardSlots;
        private TMP_Text[] rewardTexts;
        private Image[] rewardIcons;

        public bool IsVisible => isVisible;
        public CombatState CurrentResult => currentResult;

        // Giữ cơ chế khôi phục khi CombatPanel bật lại.
        private bool CanDisplay =>
            isInitialized &&
            enabled &&
            gameObject.activeInHierarchy;

        public event Action<CombatState> OnContinueRequested;

        private void Awake()
        {
            if (!ValidateReferences() ||
                !InitializeRewardSlots())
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

            continueButton.onClick.AddListener(
                HandleContinueClicked
            );
        }

        private void OnDisable()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(
                    HandleContinueClicked
                );
            }

            if (isInitialized)
            {
                Hide();
            }
        }

        private bool ValidateReferences()
        {
            if (resultPanel == null ||
                resultTitleText == null ||
                resultDescriptionText == null ||
                centerDiamond == null)
            {
                Debug.LogError(
                    "[CombatResultUI] Thiếu cửa sổ kết quả.",
                    this
                );

                return false;
            }

            if (resultPanel == gameObject ||
                transform.IsChildOf(resultPanel.transform))
            {
                Debug.LogError(
                    "[CombatResultUI] Script phải nằm ngoài CombatResultPanel.",
                    this
                );

                return false;
            }

            if (turnValueText == null ||
                hpValueText == null ||
                mpValueText == null ||
                resultRecoveryText == null)
            {
                Debug.LogError(
                    "[CombatResultUI] Thiếu thống kê trận đấu.",
                    this
                );

                return false;
            }

            if (rewardPanel == null ||
                silverReward == null ||
                silverValueText == null ||
                orbReward == null ||
                orbValueText == null ||
                rewardItemGroup == null)
            {
                Debug.LogError(
                    "[CombatResultUI] Thiếu tham chiếu phần thưởng.",
                    this
                );

                return false;
            }

            // [MODIFIED] Kiểm tra cả text nút.
            if (continueButton == null ||
                continueButtonText == null)
            {
                Debug.LogError(
                    "[CombatResultUI] Thiếu Continue Button hoặc Button Text.",
                    this
                );

                return false;
            }

            return true;
        }

        // [NEW] Cache các component một lần khi khởi tạo.
        private bool InitializeRewardSlots()
        {
            Transform group = rewardItemGroup.transform;

            int count = group.childCount;

            if (count < 3)
            {
                Debug.LogError(
                    "[CombatResultUI] Cần ít nhất 3 RewardItemSlot.",
                    this
                );

                return false;
            }

            rewardSlots = new GameObject[count];
            rewardTexts = new TMP_Text[count];
            rewardIcons = new Image[count];

            for (int i = 0; i < count; i++)
            {
                Transform slot = group.GetChild(i);

                Transform quantity = slot.Find("QuantityText");
                Transform icon = slot.Find("ItemIcon");

                LayoutElement layout =
                    slot.GetComponent<LayoutElement>();

                if (quantity == null ||
                    icon == null ||
                    layout == null)
                {
                    Debug.LogError(
                        $"[CombatResultUI] RewardItemSlot {i} thiếu component.",
                        this
                    );

                    return false;
                }

                rewardSlots[i] = slot.gameObject;
                rewardTexts[i] = quantity.GetComponent<TMP_Text>();
                rewardIcons[i] = icon.GetComponent<Image>();

                if (rewardTexts[i] == null ||
                    rewardIcons[i] == null)
                {
                    Debug.LogError(
                        $"[CombatResultUI] RewardItemSlot {i} thiếu TMP hoặc Image.",
                        this
                    );

                    return false;
                }

                // [NEW] Đủ chỗ hiển thị tên vật phẩm placeholder.
                layout.preferredWidth = 190f;
                layout.preferredHeight = 76f;
                layout.flexibleWidth = 0f;

                RectTransform iconRect = rewardIcons[i].rectTransform;

                iconRect.anchorMin = new Vector2(0f, 0.5f);
                iconRect.anchorMax = new Vector2(0f, 0.5f);
                iconRect.pivot = new Vector2(0.5f, 0.5f);
                iconRect.anchoredPosition = new Vector2(25f, 0f);
                iconRect.sizeDelta = new Vector2(30f, 30f);

                rewardIcons[i].preserveAspect = true;
                rewardIcons[i].raycastTarget = false;

                TMP_Text text = rewardTexts[i];

                RectTransform textRect = text.rectTransform;

                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.pivot = new Vector2(0.5f, 0.5f);
                textRect.offsetMin = new Vector2(47f, 5f);
                textRect.offsetMax = new Vector2(-7f, -5f);

                text.alignment = TextAlignmentOptions.MidlineLeft;
                text.enableAutoSizing = true;
                text.fontSizeMin = 14f;
                text.fontSizeMax = 18f;
                text.raycastTarget = false;
                text.richText = true;

                rewardSlots[i].SetActive(false);
            }

            return true;
        }

        // [MODIFIED] Nhận phần thưởng thực tế từ Controller.
        public void ShowResult(
            CombatSystem combat,
            CombatReward reward,
            RewardClaimResult claimResult)
        {
            if (!CanDisplay)
            {
                return;
            }

            if (combat == null ||
                combat.Player == null ||
                combat.Enemy == null ||
                !combat.IsCombatFinished)
            {
                Debug.LogWarning(
                    "[CombatResultUI] Chưa có kết quả trận đấu hợp lệ.",
                    this
                );

                return;
            }

            bool victory = combat.State == CombatState.Victory;

            DisplayResult(
                combat.State,
                combat.Enemy.CharacterName,
                combat.TurnCount,
                combat.Player.CurrentHP,
                combat.Player.MaxHP,
                combat.Player.CurrentMP,
                combat.Player.MaxMP,
                combat.VictoryMPRecovered,
                victory && reward != null ? reward.Silver : 0,
                victory && reward != null ? reward.Orb : 0
            );

            if (!victory)
            {
                return;
            }

            if (reward != null)
            {
                DisplayItemRewards(reward);
            }

            // [NEW] Phản hồi trường hợp chưa nhận được thưởng.
            if (reward == null || !reward.IsClaimed)
            {
                DisplayPendingReward(claimResult);
            }
        }

        // Giữ API hiển thị tiền phục vụ các lời gọi cũ.
        public void ShowResult(
            CombatSystem combat,
            int earnedSilver = 0,
            int earnedOrb = 0)
        {
            if (!CanDisplay ||
                combat == null ||
                combat.Player == null ||
                combat.Enemy == null ||
                !combat.IsCombatFinished)
            {
                return;
            }

            DisplayResult(
                combat.State,
                combat.Enemy.CharacterName,
                combat.TurnCount,
                combat.Player.CurrentHP,
                combat.Player.MaxHP,
                combat.Player.CurrentMP,
                combat.Player.MaxMP,
                combat.VictoryMPRecovered,
                earnedSilver,
                earnedOrb
            );
        }

        public void Hide()
        {
            if (!isInitialized)
            {
                return;
            }

            isVisible = false;
            currentResult = CombatState.None;

            continueButton.interactable = false;
            resultPanel.SetActive(false);
        }

        private void DisplayResult(
            CombatState result,
            string enemyName,
            int turnCount,
            int currentHP,
            int maxHP,
            int currentMP,
            int maxMP,
            int recoveredMP,
            int earnedSilver,
            int earnedOrb)
        {
            if (!CanDisplay)
            {
                return;
            }

            if (result != CombatState.Victory &&
                result != CombatState.Defeat &&
                result != CombatState.Escaped)
            {
                return;
            }

            currentResult = result;

            ResetRewardDisplay();

            UpdateStatistics(
                turnCount,
                currentHP,
                maxHP,
                currentMP,
                maxMP
            );

            switch (result)
            {
                case CombatState.Victory:
                    DisplayVictory(
                        enemyName,
                        recoveredMP,
                        earnedSilver,
                        earnedOrb
                    );
                    break;

                case CombatState.Defeat:
                    DisplayDefeat(enemyName);
                    break;

                case CombatState.Escaped:
                    DisplayEscape();
                    break;
            }

            isVisible = true;
            continueButton.interactable = true;

            resultPanel.SetActive(true);
        }

        private void DisplayVictory(
            string enemyName,
            int recoveredMP,
            int earnedSilver,
            int earnedOrb)
        {
            SetTitle("CHIẾN THẮNG", victoryColor);

            string enemy = Colorize(enemyName, enemyColor);

            resultDescriptionText.text =
                $"Bạn đã đánh bại <b>{enemy}</b>";

            resultRecoveryText.color = recoveryColor;

            resultRecoveryText.text = recoveredMP > 0
                ? $"Hồi phục <b>{recoveredMP} MP</b> sau chiến thắng"
                : "Không hồi thêm nội lực";

            DisplayCurrencyRewards(earnedSilver, earnedOrb);
        }

        // [NEW] Hiển thị trạng thái thưởng chưa nhận.
        private void DisplayPendingReward(
            RewardClaimResult claimResult)
        {
            continueButtonText.text = "Nhận lại";

            string message;

            switch (claimResult)
            {
                case RewardClaimResult.InventoryFull:
                    message = "Hành trang không đủ chỗ. Thưởng đang được giữ.";
                    break;

                case RewardClaimResult.WalletOverflow:
                    message = "Ví đã đạt giới hạn. Thưởng đang được giữ.";
                    break;

                case RewardClaimResult.DuplicateEquipment:
                    message = "Trang bị trùng mã. Chưa thể nhận thưởng.";
                    break;

                default:
                    message = "Chưa thể nhận phần thưởng.";
                    break;
            }

            resultDescriptionText.text =
                Colorize(message, defeatColor);
        }

        private void DisplayDefeat(string enemyName)
        {
            SetTitle("THẤT BẠI", defeatColor);

            string enemy = Colorize(enemyName, enemyColor);

            resultDescriptionText.text =
                $"Bạn đã bại dưới tay <b>{enemy}</b>";

            resultRecoveryText.color = defeatColor;
            resultRecoveryText.text = "Bạn đã kiệt sức";
        }

        private void DisplayEscape()
        {
            SetTitle("RÚT LUI", escapeColor);

            resultDescriptionText.text =
                "Bạn đã rời khỏi trận chiến";

            resultRecoveryText.color = escapeColor;
            resultRecoveryText.text =
                "Sinh lực và nội lực được giữ lại";
        }

        private void UpdateStatistics(
            int turnCount,
            int currentHP,
            int maxHP,
            int currentMP,
            int maxMP)
        {
            turnValueText.text = turnCount.ToString("D2");
            hpValueText.text = $"{currentHP} / {maxHP}";
            mpValueText.text = $"{currentMP} / {maxMP}";
        }

        // [MODIFIED] Xóa cả vật phẩm và trạng thái nút cũ.
        private void ResetRewardDisplay()
        {
            rewardPanel.SetActive(false);
            silverReward.SetActive(false);
            orbReward.SetActive(false);
            rewardItemGroup.SetActive(false);

            silverValueText.text = string.Empty;
            orbValueText.text = string.Empty;

            continueButtonText.text = "Tiếp tục";

            for (int i = 0; i < rewardSlots.Length; i++)
            {
                rewardSlots[i].SetActive(false);

                rewardTexts[i].text = string.Empty;
                rewardIcons[i].sprite = null;
            }
        }

        private void DisplayCurrencyRewards(
            int earnedSilver,
            int earnedOrb)
        {
            bool hasSilver = earnedSilver > 0;
            bool hasOrb = earnedOrb > 0;

            rewardPanel.SetActive(hasSilver || hasOrb);

            silverReward.SetActive(hasSilver);
            orbReward.SetActive(hasOrb);

            if (hasSilver)
            {
                string amount = Colorize(
                    $"+{earnedSilver}",
                    silverColor
                );

                silverValueText.text =
                    $"<b>{amount}</b> Ngân lượng";
            }

            if (hasOrb)
            {
                string amount = Colorize(
                    $"+{earnedOrb}",
                    orbColor
                );

                orbValueText.text =
                    $"<b>{amount}</b> Linh Châu";
            }
        }

        // [NEW] Hiển thị các vật phẩm đã random.
        private void DisplayItemRewards(CombatReward reward)
        {
            if (!reward.HasItems)
            {
                return;
            }

            rewardPanel.SetActive(true);
            rewardItemGroup.SetActive(true);

            int index = 0;

            foreach (var item in reward.Items)
            {
                ShowRewardSlot(
                    index++,
                    item.Data,
                    $"×{item.Quantity}"
                );
            }

            foreach (EquipmentInstance equipment in reward.Equipment)
            {
                ShowRewardSlot(
                    index++,
                    equipment.Data,
                    $"+{equipment.EnhancementLevel}"
                );
            }

            if (index > rewardSlots.Length)
            {
                Debug.LogWarning(
                    "[CombatResultUI] Số vật phẩm vượt số slot hiển thị.",
                    this
                );
            }
        }

        // [NEW] Chỉ hiển thị, không tạo EquipmentInstance mới.
        private void ShowRewardSlot(
            int index,
            ItemDataSO item,
            string amount)
        {
            if (index >= rewardSlots.Length || item == null)
            {
                return;
            }

            Color color = GetRarityColor(item.Rarity);

            rewardSlots[index].SetActive(true);

            rewardIcons[index].sprite = item.Icon;
            rewardIcons[index].color = color;
            rewardIcons[index].enabled = item.Icon != null;

            rewardTexts[index].color = Color.white;

            rewardTexts[index].text =
                $"{Colorize(item.ItemName, color)}\n<b>{amount}</b>";
        }

        private static Color GetRarityColor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare:
                    return new Color32(131, 199, 245, 255);

                case ItemRarity.Epic:
                    return new Color32(195, 160, 255, 255);

                default:
                    return new Color32(225, 225, 225, 255);
            }
        }

        private void SetTitle(string title, Color color)
        {
            resultTitleText.text = title;
            resultTitleText.color = color;
            centerDiamond.color = color;
        }

        private string Colorize(string content, Color color)
        {
            string hex = ColorUtility.ToHtmlStringRGB(color);

            return $"<color=#{hex}>{content}</color>";
        }

        // [MODIFIED] Controller quyết định đóng hoặc hiển thị lại.
        private void HandleContinueClicked()
        {
            if (!isVisible ||
                !continueButton.IsInteractable())
            {
                return;
            }

            continueButton.interactable = false;

            CombatState result = currentResult;

            if (OnContinueRequested == null)
            {
                Hide();
                return;
            }

            OnContinueRequested.Invoke(result);

            // Bảo đảm UI test độc lập không bị khóa vĩnh viễn.
            if (isVisible && CanDisplay)
            {
                continueButton.interactable = true;
            }
        }

#if UNITY_EDITOR

        private bool CanRunTest()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this
                );

                return false;
            }

            return isInitialized && isActiveAndEnabled;
        }

        [ContextMenu("Test/01 - Victory Full Rewards")]
        private void TestVictoryFullRewards()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                2, 89, 100, 25, 50, 15, 30, 15
            );
        }

        [ContextMenu("Test/02 - Victory Partial MP")]
        private void TestVictoryPartialMP()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Victory,
                "Thạch Yêu",
                4, 72, 100, 50, 50, 5, 50, 25
            );
        }

        [ContextMenu("Test/03 - Victory Full MP")]
        private void TestVictoryFullMP()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                4, 65, 100, 50, 50, 0, 30, 15
            );
        }

        [ContextMenu("Test/04 - Victory No Rewards")]
        private void TestVictoryNoRewards()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                2, 89, 100, 25, 50, 15, 0, 0
            );
        }

        [ContextMenu("Test/05 - Defeat")]
        private void TestDefeat()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Defeat,
                "Thạch Yêu",
                8, 0, 100, 10, 50, 0, 0, 0
            );
        }

        [ContextMenu("Test/06 - Escape")]
        private void TestEscape()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Escaped,
                "Huyết Lang",
                3, 78, 100, 30, 50, 0, 0, 0
            );
        }

        [ContextMenu("Test/07 - Boss Victory")]
        private void TestBossVictory()
        {
            if (!CanRunTest()) return;

            DisplayResult(
                CombatState.Victory,
                "Lôi Vân Ma Tôn",
                15, 185, 300, 120, 150, 45, 500, 150
            );
        }

        [ContextMenu("Test/08 - Hide Result")]
        private void TestHideResult()
        {
            if (!CanRunTest()) return;

            Hide();
        }

#endif
    }
}