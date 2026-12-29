// [NEW] CombatActionButtonUI.cs

using System;
using GiangHoKy.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Combat
{
    [RequireComponent(typeof(Button))]
    [RequireComponent(typeof(CanvasGroup))]
    public class CombatActionButtonUI : MonoBehaviour
    {
        // [NEW] Phân loại nút dành riêng cho giao diện.
        // Item chưa phải hành động hợp lệ trong CombatSystem.
        private enum ButtonType
        {
            NormalAttack = 0,
            Skill = 1,
            Guard = 2,
            Item = 3,
            Escape = 4
        }

        [Header("Action Settings")]
        [SerializeField]
        private ButtonType buttonType;

        [Header("UI References")]
        [SerializeField]
        private Button actionButton;

        [SerializeField]
        private CanvasGroup canvasGroup;

        [SerializeField]
        private TMP_Text actionDetailText;

        [Header("Disabled Appearance")]
        [SerializeField]
        [Range(0f, 1f)]
        private float disabledAlpha = 0.65f;

        [SerializeField]
        private Color warningColor =
            new Color32(255, 145, 125, 255);

        private CombatConfigSO config;

        private Action<PlayerActionType> onActionRequested;

        private Color defaultDetailColor;
        private string defaultDetailText;

        private CombatState currentState = CombatState.None;

        private int currentMP;
        private bool canEscape;
        private bool isProcessing;
        private bool isBound;
        private bool isInitialized;

        // [NEW] Khởi tạo và lưu giao diện gốc của từng instance.
        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            if (actionButton == null)
            {
                actionButton = GetComponent<Button>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (actionButton == null ||
                canvasGroup == null ||
                actionDetailText == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatActionButtonUI)}] " +
                    $"{name} thiếu UI References.",
                    this);

                enabled = false;
                return;
            }

            defaultDetailColor = actionDetailText.color;
            defaultDetailText = actionDetailText.text;

            isInitialized = true;
        }

        // [NEW] Đăng ký click khi component được bật.
        private void OnEnable()
        {
            Initialize();

            if (!isInitialized)
            {
                return;
            }

            actionButton.onClick.AddListener(HandleClick);

            Refresh();
        }

        // [NEW] Hủy listener để tránh đăng ký trùng.
        private void OnDisable()
        {
            if (actionButton != null)
            {
                actionButton.onClick.RemoveListener(HandleClick);
                actionButton.interactable = false;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // [NEW] Kết nối với Controller.
        public void Bind(
            CombatConfigSO combatConfig,
            Action<PlayerActionType> actionRequested)
        {
            Initialize();

            if (!isInitialized)
            {
                return;
            }

            Unbind();

            if (combatConfig == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatActionButtonUI)}] " +
                    $"{name} chưa được cung cấp CombatConfig.",
                    this);

                return;
            }

            if (actionRequested == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatActionButtonUI)}] " +
                    $"{name} chưa được cung cấp callback.",
                    this);

                return;
            }

            config = combatConfig;
            onActionRequested = actionRequested;

            isBound = true;

            Refresh();
        }

        // [NEW] Ngắt kết nối và khóa nút.
        public void Unbind()
        {
            config = null;
            onActionRequested = null;

            currentState = CombatState.None;
            currentMP = 0;
            canEscape = false;
            isProcessing = false;
            isBound = false;

            if (isInitialized && actionButton != null &&
                canvasGroup != null && actionDetailText != null)
            {
                Refresh();
            }
        }

        // [NEW] Nhận trạng thái hiện tại từ Controller.
        public void SetState(
            CombatState state,
            int playerMP,
            bool allowEscape,
            bool processing)
        {
            currentState = state;
            currentMP = Mathf.Max(0, playerMP);
            canEscape = allowEscape;
            isProcessing = processing;

            if (isInitialized)
            {
                Refresh();
            }
        }

        // [NEW] Cập nhật trạng thái hiển thị của nút.
        private void Refresh()
        {
            if (buttonType == ButtonType.Item)
            {
                SetAppearance(false, "Chưa mở");
                return;
            }

            if (!isBound ||
                config == null ||
                currentState == CombatState.None)
            {
                SetAppearance(false, "Chưa vào trận");
                return;
            }

            if (currentState == CombatState.Victory ||
                currentState == CombatState.Defeat ||
                currentState == CombatState.Escaped)
            {
                SetAppearance(false, "Đã kết thúc");
                return;
            }

            if (isProcessing)
            {
                SetAppearance(false, "Đang xử lý");
                return;
            }

            if (currentState != CombatState.PlayerTurn)
            {
                SetAppearance(false, "Chờ lượt");
                return;
            }

            switch (buttonType)
            {
                case ButtonType.NormalAttack:

                    SetAppearance(
                        true,
                        $"+{config.NormalAttackMPRecovery} MP");

                    break;

                case ButtonType.Skill:

                    if (currentMP < config.SkillMPCost)
                    {
                        SetAppearance(
                            false,
                            $"Cần {config.SkillMPCost} MP",
                            true);

                        return;
                    }

                    SetAppearance(
                        true,
                        $"-{config.SkillMPCost} MP");

                    break;

                case ButtonType.Guard:

                    int reductionPercent = Mathf.RoundToInt(
                        config.GuardDamageReduction * 100f);

                    SetAppearance(
                        true,
                        $"Giảm {reductionPercent}%");

                    break;

                case ButtonType.Escape:

                    if (!canEscape)
                    {
                        SetAppearance(
                            false,
                            "Không thể rút",
                            true);

                        return;
                    }

                    SetAppearance(true, defaultDetailText);

                    break;

                default:

                    SetAppearance(false, "Không hợp lệ");
                    break;
            }
        }

        // [NEW] Điều khiển khả năng bấm và giao diện.
        private void SetAppearance(
            bool interactable,
            string detail,
            bool showWarning = false)
        {
            actionButton.interactable =
                interactable && isActiveAndEnabled;

            canvasGroup.alpha =
                interactable ? 1f : disabledAlpha;

            actionDetailText.text = detail;

            actionDetailText.color =
                showWarning ? warningColor : defaultDetailColor;
        }

        // [NEW] Chuyển loại nút UI thành hành động combat hợp lệ.
        private bool TryGetAction(out PlayerActionType action)
        {
            switch (buttonType)
            {
                case ButtonType.NormalAttack:

                    action = PlayerActionType.NormalAttack;
                    return true;

                case ButtonType.Skill:

                    action = PlayerActionType.Skill;
                    return true;

                case ButtonType.Guard:

                    action = PlayerActionType.Guard;
                    return true;

                case ButtonType.Escape:

                    action = PlayerActionType.Escape;
                    return true;

                default:

                    action = default;
                    return false;
            }
        }

        // [NEW] Gửi yêu cầu hành động và khóa click lặp.
        private void HandleClick()
        {
            if (!isBound ||
                isProcessing ||
                !actionButton.IsInteractable() ||
                currentState != CombatState.PlayerTurn ||
                onActionRequested == null)
            {
                return;
            }

            if (!TryGetAction(out PlayerActionType action))
            {
                return;
            }

            isProcessing = true;

            Refresh();

            onActionRequested.Invoke(action);
        }

#if UNITY_EDITOR

        // [NEW] Dữ liệu kiểm thử riêng trong Unity Editor.
        [Header("Editor Test")]
        [SerializeField]
        private CombatConfigSO testConfig;

        // [NEW] Cập nhật tất cả nút cùng ActionButtonGroup.
        private void ApplyTestState(
            CombatState state,
            int playerMP,
            bool allowEscape,
            bool processing)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this);

                return;
            }

            if (testConfig == null)
            {
                Debug.LogWarning(
                    "Chưa gán Test Config.",
                    this);

                return;
            }

            if (transform.parent == null)
            {
                Debug.LogWarning(
                    "Không tìm thấy ActionButtonGroup.",
                    this);

                return;
            }

            CombatActionButtonUI[] buttons =
                transform.parent
                    .GetComponentsInChildren<CombatActionButtonUI>(
                        true);

            foreach (CombatActionButtonUI button in buttons)
            {
                button.Bind(testConfig, HandleTestAction);

                button.SetState(
                    state,
                    playerMP,
                    allowEscape,
                    processing);
            }

            Debug.Log(
                $"[CombatActionButtonUI Test] " +
                $"State: {state} | MP: {playerMP} | " +
                $"CanEscape: {allowEscape} | " +
                $"Processing: {processing}",
                this);
        }

        // [NEW] Mô phỏng Controller nhận hành động.
        private void HandleTestAction(PlayerActionType action)
        {
            Debug.Log(
                $"[CombatActionButtonUI Test] " +
                $"Requested: {action}",
                this);

            ApplyTestState(
                CombatState.PlayerTurn,
                50,
                true,
                true);
        }

        [ContextMenu("Test/01 - No Combat")]
        private void TestNoCombat()
        {
            ApplyTestState(
                CombatState.None,
                50,
                true,
                false);
        }

        [ContextMenu("Test/02 - Player Turn - Full MP")]
        private void TestPlayerTurn()
        {
            ApplyTestState(
                CombatState.PlayerTurn,
                50,
                true,
                false);
        }

        [ContextMenu("Test/03 - Player Turn - 19 MP")]
        private void TestInsufficientMP()
        {
            ApplyTestState(
                CombatState.PlayerTurn,
                19,
                true,
                false);
        }

        [ContextMenu("Test/04 - Player Turn - 20 MP")]
        private void TestExactMP()
        {
            ApplyTestState(
                CombatState.PlayerTurn,
                20,
                true,
                false);
        }

        [ContextMenu("Test/05 - Escape Not Allowed")]
        private void TestEscapeNotAllowed()
        {
            ApplyTestState(
                CombatState.PlayerTurn,
                50,
                false,
                false);
        }

        [ContextMenu("Test/06 - Enemy Turn")]
        private void TestEnemyTurn()
        {
            ApplyTestState(
                CombatState.EnemyTurn,
                50,
                true,
                false);
        }

        [ContextMenu("Test/07 - Processing")]
        private void TestProcessing()
        {
            ApplyTestState(
                CombatState.PlayerTurn,
                50,
                true,
                true);
        }

        [ContextMenu("Test/08 - Victory")]
        private void TestVictory()
        {
            ApplyTestState(
                CombatState.Victory,
                50,
                true,
                false);
        }

        [ContextMenu("Test/09 - Defeat")]
        private void TestDefeat()
        {
            ApplyTestState(
                CombatState.Defeat,
                0,
                true,
                false);
        }

        [ContextMenu("Test/10 - Escaped")]
        private void TestEscaped()
        {
            ApplyTestState(
                CombatState.Escaped,
                30,
                true,
                false);
        }

#endif
    }
}