using System.Collections;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.UI.Common;
using TMPro;
using UnityEngine;

namespace GiangHoKy.UI.Combat
{
    public class CombatUIController : MonoBehaviour
    {
        // ==============================
        // COMBAT CONFIGURATION
        // ==============================

        [Header("Cấu hình chiến đấu")]

        [SerializeField]
        private CombatConfigSO combatConfig;

        // [MODIFIED] Thay Player Data bằng PlayerSession.
        [SerializeField]
        private PlayerSession playerSession;

        [SerializeField]
        private EnemyDataSO enemyData;

        [SerializeField]
        private bool autoStartCombat = true;

        [SerializeField]
        private bool canEscape = true;

        // ==============================
        // CHARACTER UI
        // ==============================

        [Header("Thông tin nhân vật")]

        [SerializeField]
        private CharacterInfoUI playerInfoUI;

        [SerializeField]
        private CharacterInfoUI enemyInfoUI;

        [SerializeField]
        private string playerSubtitle = "Phàm Nhân";

        [SerializeField]
        private string enemySubtitle = "Yêu Thú";

        // ==============================
        // COMBAT UI
        // ==============================

        [Header("Giao diện chiến đấu")]

        [SerializeField]
        private TMP_Text turnNumberText;

        [SerializeField]
        private EnemyIntentUI enemyIntentUI;

        [SerializeField]
        private CombatLogUI combatLogUI;

        [SerializeField]
        private CombatResultUI combatResultUI;

        [Header("Nút hành động")]

        [SerializeField]
        private CombatActionButtonUI[] actionButtons =
            new CombatActionButtonUI[5];

        // ==============================
        // TIMING
        // ==============================

        [Header("Thời gian hiển thị")]

        [SerializeField]
        [Min(0f)]
        private float playerActionDelay = 0.8f;

        [SerializeField]
        [Min(0f)]
        private float enemyActionDelay = 0.8f;

        [SerializeField]
        [Min(0f)]
        private float combatEndDelay = 1f;

        // ==============================
        // RUNTIME DATA
        // ==============================

        private CombatSystem combat;

        // [MODIFIED] Không lưu CharacterStats riêng.
        // Player được quản lý bởi PlayerSession.

        private bool isInitialized;
        private bool isProcessing;
        private bool isBound;

        private int predictedDamageBeforeGuard;

        private enum PendingStep
        {
            None,
            ResolveEnemy,
            UnlockInput,
            ShowResult,
            AwaitContinue
        }

        private PendingStep pendingStep;

        // [MODIFIED] Đọc Player trực tiếp từ Session.
        public CharacterStats Player =>
            playerSession != null &&
            playerSession.IsInitialized
                ? playerSession.Player.Stats
                : null;

        public CombatState State =>
            combat != null
                ? combat.State
                : CombatState.None;

        public bool IsProcessing => isProcessing;

        public bool IsAwaitingContinue =>
            pendingStep == PendingStep.AwaitContinue;

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

        private void Start()
        {
            if (!Initialize())
            {
                return;
            }

            if (autoStartCombat &&
                combat.State == CombatState.None)
            {
                StartConfiguredCombat();
            }
        }

        private void OnEnable()
        {
            if (!isInitialized)
            {
                return;
            }

            BindUI();

            // Hiển thị lại kết quả chưa được xác nhận.
            if (pendingStep == PendingStep.AwaitContinue)
            {
                if (combat.IsCombatFinished)
                {
                    combatResultUI.ShowResult(combat);
                }

                return;
            }

            if (pendingStep != PendingStep.None)
            {
                StartCoroutine(ProcessPendingStep());
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();

            UnbindUI();
        }

        private void OnDestroy()
        {
            UnbindUI();
        }

        // ==============================
        // INITIALIZATION
        // ==============================

        // [MODIFIED] Khởi tạo Session trước CombatSystem.
        private bool Initialize()
        {
            if (isInitialized)
            {
                return true;
            }

            if (!ValidateReferences())
            {
                enabled = false;
                return false;
            }

            // [NEW] Đảm bảo Player runtime đã tồn tại.
            if (!playerSession.Initialize())
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "Không thể khởi tạo PlayerSession.",
                    this
                );

                enabled = false;
                return false;
            }

            combat = new CombatSystem(combatConfig);

            isInitialized = true;

            BindUI();

            turnNumberText.text = "--";

            combatLogUI.ClearLog();

            combatResultUI.Hide();

            return true;
        }

        // [MODIFIED] Kiểm tra thêm PlayerSession.
        private bool ValidateReferences()
        {
            // [NEW] Kiểm tra Session.
            if (playerSession == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "Chưa gán Player Session.",
                    this
                );

                return false;
            }

            if (combatConfig == null ||
                playerInfoUI == null ||
                enemyInfoUI == null ||
                turnNumberText == null ||
                enemyIntentUI == null ||
                combatLogUI == null ||
                combatResultUI == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "Thiếu CombatConfig hoặc UI References.",
                    this
                );

                return false;
            }

            if (!combatResultUI.isActiveAndEnabled)
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "CombatResultUI chưa được bật.",
                    this
                );

                return false;
            }

            if (actionButtons == null ||
                actionButtons.Length == 0)
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "Chưa gán Action Buttons.",
                    this
                );

                return false;
            }

            for (int i = 0; i < actionButtons.Length; i++)
            {
                if (actionButtons[i] == null)
                {
                    Debug.LogError(
                        $"[{nameof(CombatUIController)}] " +
                        $"Action Buttons phần tử {i} đang trống.",
                        this
                    );

                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (actionButtons[i] == actionButtons[j])
                    {
                        Debug.LogError(
                            $"[{nameof(CombatUIController)}] " +
                            $"Action Buttons bị gán trùng " +
                            $"tại phần tử {i} và {j}.",
                            this
                        );

                        return false;
                    }
                }
            }

            return true;
        }

        // ==============================
        // BIND / UNBIND
        // ==============================

        private void BindUI()
        {
            if (!isInitialized || isBound)
            {
                return;
            }

            combat.OnStateChanged += HandleStateChanged;
            combat.OnTurnStarted += HandleTurnStarted;

            combatResultUI.OnContinueRequested +=
                HandleContinueRequested;

            foreach (CombatActionButtonUI button in actionButtons)
            {
                button.Bind(
                    combatConfig,
                    HandleActionRequested
                );
            }

            isBound = true;

            if (combat.Player != null &&
                combat.Enemy != null)
            {
                BindCombatViews();
            }

            RefreshActionButtons();
        }

        // Kết nối các UI với cùng dữ liệu trận đấu.
        private void BindCombatViews()
        {
            playerInfoUI.Bind(
                combat.Player,
                playerSubtitle
            );

            enemyInfoUI.Bind(
                combat.Enemy,
                enemySubtitle
            );

            enemyIntentUI.Bind(combat);

            combat.Player.OnMPChanged -= HandlePlayerMPChanged;

            combat.Player.OnMPChanged += HandlePlayerMPChanged;

            UpdateTurnNumber(combat.TurnCount);
        }

        private void UnbindUI()
        {
            if (!isBound)
            {
                return;
            }

            combat.OnStateChanged -= HandleStateChanged;
            combat.OnTurnStarted -= HandleTurnStarted;

            if (combatResultUI != null)
            {
                combatResultUI.OnContinueRequested -=
                    HandleContinueRequested;

                combatResultUI.Hide();
            }

            if (combat.Player != null)
            {
                combat.Player.OnMPChanged -=
                    HandlePlayerMPChanged;
            }

            if (playerInfoUI != null)
            {
                playerInfoUI.Unbind();
            }

            if (enemyInfoUI != null)
            {
                enemyInfoUI.Unbind();
            }

            if (enemyIntentUI != null)
            {
                enemyIntentUI.Unbind();
            }

            foreach (CombatActionButtonUI button in actionButtons)
            {
                if (button != null)
                {
                    button.Unbind();
                }
            }

            isBound = false;
        }

        // ==============================
        // START COMBAT
        // ==============================

        // [MODIFIED] Sử dụng CharacterStats từ PlayerSession.
        public bool StartConfiguredCombat()
        {
            if (!isActiveAndEnabled || !Initialize())
            {
                return false;
            }

            if (Player == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatUIController)}] " +
                    "Không tìm thấy Player runtime.",
                    this
                );

                return false;
            }

            return StartCombat(
                Player,
                enemyData,
                canEscape
            );
        }

        // [MODIFIED] Bắt đầu chiến đấu bằng Player dùng chung.
        public bool StartCombat(
            CharacterStats runtimePlayer,
            EnemyDataSO targetEnemy,
            bool allowEscape = true)
        {
            if (!isActiveAndEnabled || !Initialize())
            {
                return false;
            }

            // [NEW] Ngăn sử dụng nhầm Player khác với Session.
            if (runtimePlayer == null ||
                !ReferenceEquals(runtimePlayer, Player))
            {
                Debug.LogWarning(
                    $"[{nameof(CombatUIController)}] " +
                    "Player phải sử dụng cùng CharacterStats " +
                    "với PlayerSession.",
                    this
                );

                return false;
            }

            if (IsAwaitingContinue)
            {
                Debug.LogWarning(
                    $"[{nameof(CombatUIController)}] " +
                    "Hãy nhấn Tiếp tục trước khi bắt đầu trận mới.",
                    this
                );

                return false;
            }

            if (isProcessing || combat.IsCombatActive)
            {
                Debug.LogWarning(
                    $"[{nameof(CombatUIController)}] " +
                    "Trận đấu hiện tại chưa kết thúc.",
                    this
                );

                return false;
            }

            CharacterStats previousPlayer = combat.Player;

            bool success = combat.StartCombat(
                runtimePlayer,
                targetEnemy,
                allowEscape
            );

            if (!success)
            {
                combatLogUI.ShowWarning(
                    "Không thể bắt đầu trận đấu."
                );

                Debug.LogWarning(
                    $"[{nameof(CombatUIController)}] " +
                    "Kiểm tra Player, Enemy Data " +
                    "và Action Pattern.",
                    this
                );

                return false;
            }

            if (previousPlayer != null)
            {
                previousPlayer.OnMPChanged -=
                    HandlePlayerMPChanged;
            }

            // [MODIFIED] Không gán Player riêng cho Controller.

            isProcessing = false;
            pendingStep = PendingStep.None;

            predictedDamageBeforeGuard = 0;

            combatResultUI.Hide();

            BindCombatViews();

            RefreshActionButtons();

            combatLogUI.ShowCombatStart(
                combat.Player.CharacterName,
                combat.Enemy.CharacterName
            );

            return true;
        }

        // ==============================
        // PLAYER ACTION
        // ==============================

        // Tiếp nhận hành động từ CombatActionButtonUI.
        private void HandleActionRequested(
            PlayerActionType action)
        {
            if (!isBound ||
                isProcessing ||
                combat.State != CombatState.PlayerTurn)
            {
                RefreshActionButtons();
                return;
            }

            SetProcessing(true);

            // Lưu sát thương dự kiến trước khi Player thủ.
            predictedDamageBeforeGuard =
                combat.GetEnemyIntentDamage();

            CombatActionResult result =
                combat.TryPerformPlayerAction(action);

            if (result != CombatActionResult.Success)
            {
                combatLogUI.ShowActionError(
                    result,
                    combat.Player.CurrentMP,
                    combatConfig.SkillMPCost
                );

                SetProcessing(false);

                return;
            }

            if (combat.State == CombatState.Escaped)
            {
                ShowCombatResult();
                return;
            }

            combatLogUI.ShowPlayerAction(
                action,
                combat.Player.CharacterName,
                combat.LastPlayerDamage,
                combat.LastMPRecovered,
                combatConfig.SkillMPCost
            );

            if (combat.IsCombatFinished)
            {
                pendingStep = PendingStep.ShowResult;
            }
            else if (combat.State == CombatState.EnemyTurn)
            {
                pendingStep = PendingStep.ResolveEnemy;
            }
            else
            {
                SetProcessing(false);
                return;
            }

            StartCoroutine(ProcessPendingStep());
        }

        // ==============================
        // COMBAT SEQUENCE
        // ==============================

        // Điều phối thời gian đọc log và chuyển lượt.
        private IEnumerator ProcessPendingStep()
        {
            if (pendingStep == PendingStep.ResolveEnemy)
            {
                yield return new WaitForSecondsRealtime(
                    playerActionDelay
                );

                ResolveEnemyAction();
            }

            if (pendingStep == PendingStep.ShowResult)
            {
                yield return new WaitForSecondsRealtime(
                    combatEndDelay
                );

                ShowCombatResult();

                yield break;
            }

            if (pendingStep == PendingStep.UnlockInput)
            {
                yield return new WaitForSecondsRealtime(
                    enemyActionDelay
                );

                pendingStep = PendingStep.None;

                SetProcessing(false);
            }
        }

        // ==============================
        // ENEMY ACTION
        // ==============================

        // Xử lý lượt Enemy và hiển thị hành động vừa diễn ra.
        private void ResolveEnemyAction()
        {
            if (combat.State != CombatState.EnemyTurn)
            {
                pendingStep = PendingStep.None;

                SetProcessing(false);

                return;
            }

            // Lưu dữ liệu trước khi CombatSystem đổi pattern.
            EnemyActionType enemyAction =
                combat.Behavior.CurrentActionType;

            float enemyDamageReduction =
                combat.Behavior.GetDamageReduction();

            bool wasGuarding = combat.IsPlayerGuarding;

            bool wasAttacking = combat.Behavior.IsAttacking;

            int predictedDamageAfterGuard =
                combat.GetEnemyIntentDamage();

            bool guardReducedDamage =
                wasGuarding &&
                wasAttacking &&
                predictedDamageAfterGuard <
                predictedDamageBeforeGuard;

            bool success = combat.ResolveEnemyTurn();

            if (!success)
            {
                if (combat.IsCombatFinished)
                {
                    pendingStep = PendingStep.ShowResult;
                }
                else
                {
                    pendingStep = PendingStep.None;

                    combatLogUI.ShowWarning(
                        "Không thể xử lý lượt đối thủ."
                    );

                    SetProcessing(false);
                }

                return;
            }

            // Chỉ lấy MP hồi thực tế từ Phòng thủ.
            int guardMPRecovered =
                guardReducedDamage &&
                !combat.Player.IsDead
                    ? combat.LastMPRecovered
                    : 0;

            combatLogUI.ShowEnemyAction(
                enemyAction,
                combat.Enemy.CharacterName,
                combat.LastEnemyDamage,
                wasGuarding,
                guardMPRecovered,
                enemyDamageReduction,
                guardReducedDamage
            );

            if (combat.IsCombatFinished)
            {
                pendingStep = PendingStep.ShowResult;
                return;
            }

            pendingStep = PendingStep.UnlockInput;
        }

        // ==============================
        // COMBAT RESULT
        // ==============================

        // Hiển thị log và cửa sổ kết quả trận đấu.
        private void ShowCombatResult()
        {
            if (!combat.IsCombatFinished ||
                IsAwaitingContinue)
            {
                return;
            }

            switch (combat.State)
            {
                case CombatState.Victory:

                    combatLogUI.ShowVictory(
                        combat.Enemy.CharacterName,
                        combat.VictoryMPRecovered
                    );

                    break;

                case CombatState.Defeat:

                    combatLogUI.ShowDefeat(
                        combat.Enemy.CharacterName
                    );

                    break;

                case CombatState.Escaped:

                    combatLogUI.ShowEscape();

                    break;

                default:

                    return;
            }

            pendingStep = PendingStep.AwaitContinue;

            SetProcessing(false);

            // Phần thưởng sẽ được kết nối sau khi có
            // Wallet và Inventory.
            combatResultUI.ShowResult(combat);
        }

        // ==============================
        // CONTINUE HANDLER
        // ==============================

        // Xử lý khi người chơi xác nhận kết quả.
        private void HandleContinueRequested(
            CombatState result)
        {
            if (!isBound ||
                !IsAwaitingContinue ||
                !combat.IsCombatFinished ||
                result != combat.State)
            {
                return;
            }

            pendingStep = PendingStep.None;

            SetProcessing(false);

            // CombatResultUI đã tự đóng cửa sổ.
            //
            // Sau khi có hệ thống map:
            // Victory: trở về khu vực khám phá.
            // Defeat: trở về Cửu Thiên Các.
            // Escaped: trở về map hiện tại.
        }

        // ==============================
        // EVENT HANDLERS
        // ==============================

        // Đồng bộ nút khi trạng thái combat thay đổi.
        private void HandleStateChanged(CombatState state)
        {
            RefreshActionButtons();
        }

        // Cập nhật lượt mới.
        private void HandleTurnStarted(int turn)
        {
            UpdateTurnNumber(turn);

            RefreshActionButtons();
        }

        // Đồng bộ điều kiện sử dụng Võ công khi MP thay đổi.
        private void HandlePlayerMPChanged(
            int currentMP,
            int maxMP)
        {
            RefreshActionButtons();
        }

        // ==============================
        // UI REFRESH
        // ==============================

        private void UpdateTurnNumber(int turn)
        {
            turnNumberText.text = turn.ToString("D2");
        }

        private void SetProcessing(bool processing)
        {
            isProcessing = processing;

            RefreshActionButtons();
        }

        // Cập nhật toàn bộ nút từ trạng thái thực tế.
        private void RefreshActionButtons()
        {
            if (!isBound)
            {
                return;
            }

            int currentMP =
                combat.Player != null
                    ? combat.Player.CurrentMP
                    : 0;

            foreach (CombatActionButtonUI button in actionButtons)
            {
                button.SetState(
                    combat.State,
                    currentMP,
                    combat.CanEscape,
                    isProcessing
                );
            }
        }

#if UNITY_EDITOR

        // ==============================
        // EDITOR TEST
        // ==============================

        // Bắt đầu trận tiếp theo và giữ HP/MP hiện tại.
        [ContextMenu("Test/01 - Start Next Combat")]
        private void TestStartNextCombat()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this
                );

                return;
            }

            StartConfiguredCombat();
        }

        // [MODIFIED] Reset Player thông qua PlayerSession.
        [ContextMenu("Test/02 - Reset Player And Restart")]
        private void TestResetPlayerAndRestart()
        {
            if (!Application.isPlaying ||
                !isActiveAndEnabled ||
                !Initialize())
            {
                return;
            }

            if (enemyData == null ||
                !enemyData.HasValidPattern())
            {
                Debug.LogWarning(
                    "Enemy Data hoặc Action Pattern không hợp lệ.",
                    this
                );

                return;
            }

            StopAllCoroutines();

            UnbindUI();

            combatResultUI.Hide();

            // [NEW] PlayerSession chịu trách nhiệm tạo
            // PlayerRuntime mới phục vụ kiểm thử.
            if (!playerSession.ResetPlayerForTesting())
            {
                BindUI();

                if (pendingStep == PendingStep.AwaitContinue)
                {
                    combatResultUI.ShowResult(combat);
                }
                else if (pendingStep != PendingStep.None)
                {
                    StartCoroutine(ProcessPendingStep());
                }

                return;
            }

            combat = new CombatSystem(combatConfig);

            pendingStep = PendingStep.None;

            isProcessing = false;

            predictedDamageBeforeGuard = 0;

            BindUI();

            StartConfiguredCombat();
        }

        // [MODIFIED] In thêm trạng thái dùng chung Player.
        [ContextMenu("Test/03 - Print Combat Status")]
        private void TestPrintCombatStatus()
        {
            if (!Application.isPlaying ||
                combat == null ||
                combat.Player == null ||
                combat.Enemy == null)
            {
                Debug.LogWarning(
                    "Chưa có dữ liệu trận đấu.",
                    this
                );

                return;
            }

            // [NEW] Kiểm tra cùng instance CharacterStats.
            bool sharedPlayer = ReferenceEquals(
                combat.Player,
                Player
            );

            Debug.Log(
                $"[CombatUIController]\n" +
                $"State: {combat.State}\n" +
                $"Turn: {combat.TurnCount}\n" +
                $"Player: {combat.Player.CharacterName}\n" +
                $"HP: {combat.Player.CurrentHP}" +
                $"/{combat.Player.MaxHP}\n" +
                $"MP: {combat.Player.CurrentMP}" +
                $"/{combat.Player.MaxMP}\n" +
                $"Enemy: {combat.Enemy.CharacterName}\n" +
                $"Enemy HP: {combat.Enemy.CurrentHP}" +
                $"/{combat.Enemy.MaxHP}\n" +
                $"Can Escape: {combat.CanEscape}\n" +
                $"Processing: {isProcessing}\n" +
                $"Pending Step: {pendingStep}\n" +
                $"Shared Player: {sharedPlayer}",
                this
            );
        }

        // ==============================
        // [NEW] SHARED PLAYER TEST
        // ==============================

        // Xác nhận Controller, CombatSystem và PlayerSession
        // sử dụng cùng một CharacterStats.
        [ContextMenu("Test/04 - Validate Shared Player")]
        private void TestValidateSharedPlayer()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this
                );

                return;
            }

            if (combat == null ||
                combat.Player == null ||
                playerSession == null ||
                !playerSession.IsInitialized)
            {
                Debug.LogError(
                    "[Shared Player Test] " +
                    "Chưa có dữ liệu Player hoặc Combat.",
                    this
                );

                return;
            }

            CharacterStats sessionStats =
                playerSession.Player.Stats;

            bool sameControllerStats = ReferenceEquals(
                Player,
                sessionStats
            );

            bool sameCombatStats = ReferenceEquals(
                combat.Player,
                sessionStats
            );

            bool sameHP =
                combat.Player.CurrentHP ==
                sessionStats.CurrentHP;

            bool sameMP =
                combat.Player.CurrentMP ==
                sessionStats.CurrentMP;

            bool passed =
                sameControllerStats &&
                sameCombatStats &&
                sameHP &&
                sameMP;

            string message =
                $"[Shared Player Test]\n" +
                $"Same Controller Stats: {sameControllerStats}\n" +
                $"Same Combat Stats: {sameCombatStats}\n" +
                $"Same HP: {sameHP}\n" +
                $"Same MP: {sameMP}\n" +
                $"HP: {sessionStats.CurrentHP}" +
                $"/{sessionStats.MaxHP}\n" +
                $"MP: {sessionStats.CurrentMP}" +
                $"/{sessionStats.MaxMP}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}";

            if (passed)
            {
                Debug.Log(message, this);
            }
            else
            {
                Debug.LogError(message, this);
            }
        }

#endif
    }
}