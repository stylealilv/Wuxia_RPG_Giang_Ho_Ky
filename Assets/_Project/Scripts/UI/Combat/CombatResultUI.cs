using System;
using GiangHoKy.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Combat
{
    public class CombatResultUI : MonoBehaviour
    {
        // ==============================
        // RESULT PANEL
        // ==============================

        [Header("Cửa sổ kết quả")]

        [SerializeField]
        private GameObject resultPanel;

        [SerializeField]
        private TMP_Text resultTitleText;

        [SerializeField]
        private TMP_Text resultDescriptionText;

        [SerializeField]
        private Image centerDiamond;

        // ==============================
        // BATTLE STATISTICS
        // ==============================

        [Header("Thống kê trận đấu")]

        [SerializeField]
        private TMP_Text turnValueText;

        [SerializeField]
        private TMP_Text hpValueText;

        [SerializeField]
        private TMP_Text mpValueText;

        [SerializeField]
        private TMP_Text resultRecoveryText;

        // ==============================
        // REWARDS
        // ==============================

        [Header("Phần thưởng")]

        [SerializeField]
        private GameObject rewardPanel;

        [SerializeField]
        private GameObject silverReward;

        [SerializeField]
        private TMP_Text silverValueText;

        [SerializeField]
        private GameObject orbReward;

        [SerializeField]
        private TMP_Text orbValueText;

        [SerializeField]
        private GameObject rewardItemGroup;

        // ==============================
        // BUTTON
        // ==============================

        [Header("Thao tác")]

        [SerializeField]
        private Button continueButton;

        // ==============================
        // RESULT COLORS
        // ==============================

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

        // ==============================
        // RUNTIME DATA
        // ==============================

        private bool isInitialized;
        private bool isVisible;

        private CombatState currentResult =
            CombatState.None;

        public bool IsVisible => isVisible;

        public CombatState CurrentResult => currentResult;

        // [NEW] Cho phép khôi phục kết quả trong quá trình
        // bật lại CombatPanel, không phụ thuộc thứ tự OnEnable.
        private bool CanDisplay =>
            isInitialized &&
            enabled &&
            gameObject.activeInHierarchy;

        // Thông báo khi người chơi nhấn Tiếp tục.
        public event Action<CombatState> OnContinueRequested;

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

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

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra các tham chiếu bắt buộc.
        private bool ValidateReferences()
        {
            if (resultPanel == null ||
                resultTitleText == null ||
                resultDescriptionText == null ||
                centerDiamond == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatResultUI)}] " +
                    "Thiếu tham chiếu cửa sổ kết quả.",
                    this
                );

                return false;
            }

            if (resultPanel == gameObject ||
                transform.IsChildOf(resultPanel.transform))
            {
                Debug.LogError(
                    $"[{nameof(CombatResultUI)}] " +
                    "Hãy gắn script lên CombatPanel, " +
                    "bên ngoài CombatResultPanel.",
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
                    $"[{nameof(CombatResultUI)}] " +
                    "Thiếu tham chiếu thống kê trận đấu.",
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
                    $"[{nameof(CombatResultUI)}] " +
                    "Thiếu tham chiếu phần thưởng.",
                    this
                );

                return false;
            }

            if (continueButton == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatResultUI)}] " +
                    "Chưa gán Continue Button.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // PUBLIC METHODS
        // ==============================

        // Hiển thị kết quả từ dữ liệu combat thực tế.
        public void ShowResult(
            CombatSystem combat,
            int earnedSilver = 0,
            int earnedOrb = 0)
        {
            // [MODIFIED] Kiểm tra trạng thái hiển thị.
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
                    $"[{nameof(CombatResultUI)}] " +
                    "Chưa có kết quả trận đấu hợp lệ.",
                    this
                );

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

        // Ẩn cửa sổ kết quả.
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

        // ==============================
        // DISPLAY RESULT
        // ==============================

        // Cập nhật toàn bộ giao diện kết quả.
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
            // [MODIFIED] Sử dụng chung điều kiện CanDisplay.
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

        // ==============================
        // VICTORY
        // ==============================

        private void DisplayVictory(
            string enemyName,
            int recoveredMP,
            int earnedSilver,
            int earnedOrb)
        {
            SetTitle(
                "CHIẾN THẮNG",
                victoryColor
            );

            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            resultDescriptionText.text =
                $"Bạn đã đánh bại <b>{enemy}</b>";

            resultRecoveryText.color = recoveryColor;

            if (recoveredMP > 0)
            {
                resultRecoveryText.text =
                    $"Hồi phục <b>{recoveredMP} MP</b> " +
                    "sau chiến thắng";
            }
            else
            {
                resultRecoveryText.text =
                    "Không hồi thêm nội lực";
            }

            DisplayCurrencyRewards(
                earnedSilver,
                earnedOrb
            );
        }

        // ==============================
        // DEFEAT
        // ==============================

        private void DisplayDefeat(string enemyName)
        {
            SetTitle(
                "THẤT BẠI",
                defeatColor
            );

            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            resultDescriptionText.text =
                $"Bạn đã bại dưới tay <b>{enemy}</b>";

            resultRecoveryText.color = defeatColor;

            resultRecoveryText.text =
                "Bạn đã kiệt sức";
        }

        // ==============================
        // ESCAPE
        // ==============================

        private void DisplayEscape()
        {
            SetTitle(
                "RÚT LUI",
                escapeColor
            );

            resultDescriptionText.text =
                "Bạn đã rời khỏi trận chiến";

            resultRecoveryText.color = escapeColor;

            resultRecoveryText.text =
                "Sinh lực và nội lực được giữ lại";
        }

        // ==============================
        // STATISTICS
        // ==============================

        // Hiển thị chỉ số tại thời điểm kết thúc trận.
        private void UpdateStatistics(
            int turnCount,
            int currentHP,
            int maxHP,
            int currentMP,
            int maxMP)
        {
            turnValueText.text =
                turnCount.ToString("D2");

            hpValueText.text =
                $"{currentHP} / {maxHP}";

            mpValueText.text =
                $"{currentMP} / {maxMP}";
        }

        // ==============================
        // REWARD DISPLAY
        // ==============================

        // Xóa trạng thái phần thưởng của lần hiển thị trước.
        private void ResetRewardDisplay()
        {
            rewardPanel.SetActive(false);

            silverReward.SetActive(false);

            orbReward.SetActive(false);

            rewardItemGroup.SetActive(false);

            silverValueText.text = string.Empty;

            orbValueText.text = string.Empty;
        }

        // Chỉ hiển thị tiền tệ thực sự được cung cấp.
        private void DisplayCurrencyRewards(
            int earnedSilver,
            int earnedOrb)
        {
            bool hasSilver = earnedSilver > 0;

            bool hasOrb = earnedOrb > 0;

            rewardPanel.SetActive(
                hasSilver || hasOrb
            );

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

        // ==============================
        // VISUAL HELPERS
        // ==============================

        // Đồng bộ màu tiêu đề và hình thoi trang trí.
        private void SetTitle(
            string title,
            Color color)
        {
            resultTitleText.text = title;

            resultTitleText.color = color;

            centerDiamond.color = color;
        }

        // Tạo chuỗi màu cho TMP Rich Text.
        private string Colorize(
            string content,
            Color color)
        {
            string hex =
                ColorUtility.ToHtmlStringRGB(color);

            return $"<color=#{hex}>{content}</color>";
        }

        // ==============================
        // BUTTON HANDLER
        // ==============================

        // Khóa click lặp và gửi thông báo cho Controller.
        private void HandleContinueClicked()
        {
            if (!isVisible ||
                !continueButton.IsInteractable())
            {
                return;
            }

            CombatState result = currentResult;

            Hide();

            OnContinueRequested?.Invoke(result);
        }

#if UNITY_EDITOR

        // ==============================
        // EDITOR TEST
        // ==============================

        // Chỉ cho phép test khi đang chạy game.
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

            return isInitialized &&
                   isActiveAndEnabled;
        }

        // Chiến thắng với đầy đủ phần thưởng mẫu.
        [ContextMenu("Test/01 - Victory Full Rewards")]
        private void TestVictoryFullRewards()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                2,
                89,
                100,
                25,
                50,
                15,
                30,
                15
            );

            rewardItemGroup.SetActive(true);
        }

        // Chiến thắng khi chỉ hồi một phần MP.
        [ContextMenu("Test/02 - Victory Partial MP")]
        private void TestVictoryPartialMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Victory,
                "Thạch Yêu",
                4,
                72,
                100,
                50,
                50,
                5,
                50,
                25
            );
        }

        // Chiến thắng khi MP đã đầy.
        [ContextMenu("Test/03 - Victory Full MP")]
        private void TestVictoryFullMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                4,
                65,
                100,
                50,
                50,
                0,
                30,
                15
            );
        }

        // Chiến thắng chưa có dữ liệu phần thưởng.
        [ContextMenu("Test/04 - Victory No Rewards")]
        private void TestVictoryNoRewards()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Victory,
                "Huyết Lang",
                2,
                89,
                100,
                25,
                50,
                15,
                0,
                0
            );
        }

        // Kiểm tra thất bại.
        [ContextMenu("Test/05 - Defeat")]
        private void TestDefeat()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Defeat,
                "Thạch Yêu",
                8,
                0,
                100,
                10,
                50,
                0,
                0,
                0
            );
        }

        // Kiểm tra rút lui.
        [ContextMenu("Test/06 - Escape")]
        private void TestEscape()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Escaped,
                "Huyết Lang",
                3,
                78,
                100,
                30,
                50,
                0,
                0,
                0
            );
        }

        // Kiểm tra tên dài và chỉ số lớn.
        [ContextMenu("Test/07 - Boss Victory")]
        private void TestBossVictory()
        {
            if (!CanRunTest())
            {
                return;
            }

            DisplayResult(
                CombatState.Victory,
                "Lôi Vân Ma Tôn",
                15,
                185,
                300,
                120,
                150,
                45,
                500,
                150
            );

            rewardItemGroup.SetActive(true);
        }

        // Kiểm tra đóng cửa sổ bằng code.
        [ContextMenu("Test/08 - Hide Result")]
        private void TestHideResult()
        {
            if (!CanRunTest())
            {
                return;
            }

            Hide();
        }

#endif
    }
}