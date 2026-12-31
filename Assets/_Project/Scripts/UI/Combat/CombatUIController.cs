// [MODIFIED] CombatUIController.cs

using System.Collections;
using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.Items;
using GiangHoKy.UI.Common;
using GiangHoKy.UI.Inventory;
using TMPro;
using UnityEngine;

namespace GiangHoKy.UI.Combat
{
    public class CombatUIController : MonoBehaviour
    {
        [Header("Cấu hình chiến đấu")]
        [SerializeField] private CombatConfigSO combatConfig;
        [SerializeField] private PlayerSession playerSession;
        [SerializeField] private EnemyDataSO enemyData;
        [SerializeField] private bool autoStartCombat = true;
        [SerializeField] private bool canEscape = true;

        [Header("Thông tin nhân vật")]
        [SerializeField] private CharacterInfoUI playerInfoUI;
        [SerializeField] private CharacterInfoUI enemyInfoUI;
        [SerializeField] private string playerSubtitle = "Phàm Nhân";
        [SerializeField] private string enemySubtitle = "Yêu Thú";

        [Header("Giao diện chiến đấu")]
        [SerializeField] private TMP_Text turnNumberText;
        [SerializeField] private EnemyIntentUI enemyIntentUI;
        [SerializeField] private CombatLogUI combatLogUI;
        [SerializeField] private CombatResultUI combatResultUI;
        [SerializeField] private InventoryUIController inventoryUI;

        // [NEW] Cửa sổ chọn đan dược.
        [SerializeField] private CombatItemUI combatItemUI;

        [Header("Nút hành động")]
        [SerializeField]
        private CombatActionButtonUI[] actionButtons =
            new CombatActionButtonUI[5];

        [Header("Thời gian hiển thị")]
        [SerializeField, Min(0f)]
        private float playerActionDelay = 0.8f;

        [SerializeField, Min(0f)]
        private float enemyActionDelay = 0.8f;

        [SerializeField, Min(0f)]
        private float combatEndDelay = 1f;

        private CombatSystem combat;
        private CombatRewardSession rewardSession;

        private RewardClaimResult lastClaimResult;

        private bool isClaimingReward;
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

        public CharacterStats Player =>
            playerSession != null &&
            playerSession.IsInitialized
                ? playerSession.Player.Stats
                : null;

        public CombatState State =>
            combat != null ? combat.State : CombatState.None;

        public bool IsProcessing => isProcessing;

        public bool IsAwaitingContinue =>
            pendingStep == PendingStep.AwaitContinue;

        public bool HasPendingReward =>
            rewardSession != null &&
            rewardSession.HasPendingReward;

        public bool IsRewardClaimed =>
            rewardSession?.CurrentReward?.IsClaimed == true;

        // [NEW] Trạng thái cửa sổ chọn vật phẩm.
        public bool IsSelectingItem =>
            combatItemUI != null &&
            combatItemUI.IsVisible;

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

            if (IsAwaitingContinue)
            {
                if (combat.IsCombatFinished)
                {
                    RefreshCombatResult();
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
            rewardSession?.Dispose();
        }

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

            if (!playerSession.Initialize())
            {
                Debug.LogError(
                    "[CombatUIController] Không thể khởi tạo PlayerSession.",
                    this
                );

                enabled = false;
                return false;
            }

            CreateCombatSystem();

            isInitialized = true;

            BindUI();

            turnNumberText.text = "--";

            combatLogUI.ClearLog();
            combatResultUI.Hide();

            // [NEW]
            combatItemUI.Hide();

            return true;
        }

        private void CreateCombatSystem()
        {
            rewardSession?.Dispose();

            combat = new CombatSystem(combatConfig);

            rewardSession = new CombatRewardSession(combat);

            lastClaimResult = RewardClaimResult.InvalidReward;
            isClaimingReward = false;
        }

        private bool ValidateReferences()
        {
            if (playerSession == null)
            {
                Debug.LogError(
                    "[CombatUIController] Chưa gán Player Session.",
                    this
                );

                return false;
            }

            // [MODIFIED] Kiểm tra thêm CombatItemUI.
            if (combatConfig == null ||
                playerInfoUI == null ||
                enemyInfoUI == null ||
                turnNumberText == null ||
                enemyIntentUI == null ||
                combatLogUI == null ||
                combatResultUI == null ||
                inventoryUI == null ||
                combatItemUI == null)
            {
                Debug.LogError(
                    "[CombatUIController] Thiếu CombatConfig hoặc UI References.",
                    this
                );

                return false;
            }

            if (!combatResultUI.isActiveAndEnabled ||
                !combatItemUI.isActiveAndEnabled)
            {
                Debug.LogError(
                    "[CombatUIController] CombatResultUI hoặc CombatItemUI chưa được bật.",
                    this
                );

                return false;
            }

            if (actionButtons == null || actionButtons.Length == 0)
            {
                Debug.LogError(
                    "[CombatUIController] Chưa gán Action Buttons.",
                    this
                );

                return false;
            }

            for (int i = 0; i < actionButtons.Length; i++)
            {
                if (actionButtons[i] == null)
                {
                    Debug.LogError(
                        $"[CombatUIController] Action Button {i} đang trống.",
                        this
                    );

                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (actionButtons[i] == actionButtons[j])
                    {
                        Debug.LogError(
                            $"[CombatUIController] Action Button {i} và {j} bị trùng.",
                            this
                        );

                        return false;
                    }
                }
            }

            return true;
        }

        // Đăng ký các sự kiện giao diện.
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

            // [NEW] Đăng ký thao tác chọn và hủy vật phẩm.
            combatItemUI.OnItemRequested += HandleItemRequested;

            combatItemUI.OnCancelRequested += HandleItemCancelled;

            foreach (CombatActionButtonUI button in actionButtons)
            {
                button.Bind(combatConfig, HandleActionRequested);
            }

            isBound = true;

            if (combat.Player != null && combat.Enemy != null)
            {
                BindCombatViews();
            }

            RefreshActionButtons();
        }

        private void BindCombatViews()
        {
            playerInfoUI.Bind(combat.Player, playerSubtitle);
            enemyInfoUI.Bind(combat.Enemy, enemySubtitle);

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

            // [NEW] Đóng cửa sổ chọn thuốc và hủy callback.
            if (combatItemUI != null)
            {
                combatItemUI.OnItemRequested -=
                    HandleItemRequested;

                combatItemUI.OnCancelRequested -=
                    HandleItemCancelled;

                combatItemUI.Hide();
            }

            if (combat.Player != null)
            {
                combat.Player.OnMPChanged -= HandlePlayerMPChanged;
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

        public bool StartConfiguredCombat()
        {
            if (!isActiveAndEnabled || !Initialize())
            {
                return false;
            }

            if (Player == null)
            {
                Debug.LogError(
                    "[CombatUIController] Không tìm thấy Player runtime.",
                    this
                );

                return false;
            }

            return StartCombat(Player, enemyData, canEscape);
        }

        public bool StartCombat(
            CharacterStats runtimePlayer,
            EnemyDataSO targetEnemy,
            bool allowEscape = true)
        {
            if (!isActiveAndEnabled || !Initialize())
            {
                return false;
            }

            if (runtimePlayer == null ||
                !ReferenceEquals(runtimePlayer, Player))
            {
                Debug.LogWarning(
                    "[CombatUIController] Player phải dùng chung PlayerSession.",
                    this
                );

                return false;
            }

            if (HasPendingReward || isClaimingReward)
            {
                combatLogUI.ShowWarning(
                    "Bạn còn phần thưởng chưa nhận."
                );

                return false;
            }

            if (IsAwaitingContinue)
            {
                Debug.LogWarning(
                    "Hãy nhấn Tiếp tục trước khi bắt đầu trận mới.",
                    this
                );

                return false;
            }

            if (isProcessing || combat.IsCombatActive)
            {
                Debug.LogWarning(
                    "Trận đấu hiện tại chưa kết thúc.",
                    this
                );

                return false;
            }

            CharacterStats previousPlayer = combat.Player;

            bool success = rewardSession.StartCombat(
                playerSession.Player,
                targetEnemy,
                allowEscape
            );

            if (!success)
            {
                combatLogUI.ShowWarning(
                    "Không thể bắt đầu trận đấu."
                );

                Debug.LogWarning(
                    "[CombatUIController] Kiểm tra Player, Enemy và phần thưởng.",
                    this
                );

                return false;
            }

            if (previousPlayer != null)
            {
                previousPlayer.OnMPChanged -= HandlePlayerMPChanged;
            }

            lastClaimResult = RewardClaimResult.InvalidReward;

            isProcessing = false;
            pendingStep = PendingStep.None;
            predictedDamageBeforeGuard = 0;

            combatResultUI.Hide();

            // [NEW] Không giữ cửa sổ thuốc của trận trước.
            combatItemUI.Hide();

            BindCombatViews();
            RefreshActionButtons();

            combatLogUI.ShowCombatStart(
                combat.Player.CharacterName,
                combat.Enemy.CharacterName
            );

            return true;
        }

        // [MODIFIED] Tách yêu cầu mở cửa sổ khỏi hành động tốn lượt.
        private void HandleActionRequested(PlayerActionType action)
        {
            if (!isBound ||
                isProcessing ||
                IsSelectingItem ||
                combat.State != CombatState.PlayerTurn)
            {
                RefreshActionButtons();
                return;
            }

            // [NEW] Mở giao diện chưa tiêu hao lượt.
            if (action == PlayerActionType.Item)
            {
                OpenItemSelection();
                return;
            }

            SetProcessing(true);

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

        // [NEW] Mở cửa sổ với dữ liệu Player thật.
        private void OpenItemSelection()
        {
            if (inventoryUI.IsOpen)
            {
                combatLogUI.ShowWarning(
                    "Hãy đóng hành trang trước."
                );

                RefreshActionButtons();

                return;
            }

            bool opened = combatItemUI.Show(
                combat,
                playerSession.Player
            );

            if (!opened)
            {
                combatLogUI.ShowWarning(
                    "Không thể mở cửa sổ đan dược."
                );
            }

            RefreshActionButtons();
        }

        // [NEW] Hủy lựa chọn không tiêu hao lượt.
        private void HandleItemCancelled()
        {
            if (!isBound)
            {
                return;
            }

            RefreshActionButtons();
        }

        // [NEW] Yêu cầu CombatSystem sử dụng vật phẩm.
        private void HandleItemRequested(ConsumableDataSO item)
        {
            if (!isBound ||
                isProcessing ||
                !IsSelectingItem ||
                combat.State != CombatState.PlayerTurn)
            {
                if (combatItemUI.IsVisible)
                {
                    combatItemUI.ShowError(
                        CombatActionResult.InvalidState
                    );
                }

                return;
            }

            SetProcessing(true);

            CombatActionResult result = combat.TryUseItem(
                playerSession.Player,
                item
            );

            if (result != CombatActionResult.Success)
            {
                combatItemUI.ShowError(result);

                SetProcessing(false);

                return;
            }

            // CombatSystem đã thực hiện giao dịch và chuyển lượt.
            pendingStep = PendingStep.ResolveEnemy;

            combatItemUI.Hide();

            ShowItemUsageLog();

            if (isActiveAndEnabled && isBound)
            {
                StartCoroutine(ProcessPendingStep());
            }
        }

        // [NEW] Hiển thị lượng hồi thực tế do CombatSystem trả về.
        private void ShowItemUsageLog()
        {
            ConsumableDataSO item = combat.LastUsedItem;

            if (item == null)
            {
                return;
            }

            string itemName =
                $"<color=#F0CC75><b>{item.ItemName}</b></color>";

            string recovery;

            if (combat.LastHPRecovered > 0 &&
                combat.LastMPRecovered > 0)
            {
                recovery =
                    $"<color=#83D69A>{combat.LastHPRecovered} HP</color>" +
                    " và " +
                    $"<color=#83C7F5>{combat.LastMPRecovered} MP</color>";
            }
            else if (combat.LastHPRecovered > 0)
            {
                recovery =
                    $"<color=#83D69A>{combat.LastHPRecovered} HP</color>";
            }
            else
            {
                recovery =
                    $"<color=#83C7F5>{combat.LastMPRecovered} MP</color>";
            }

            combatLogUI.ShowCustomMessage(
                $"Bạn sử dụng {itemName}, hồi phục {recovery}."
            );
        }

        // Dùng chung coroutine cho tất cả hành động.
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

        private void ResolveEnemyAction()
        {
            if (combat.State != CombatState.EnemyTurn)
            {
                pendingStep = PendingStep.None;
                SetProcessing(false);

                return;
            }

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

            int guardMPRecovered =
                guardReducedDamage && !combat.Player.IsDead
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

        private void ShowCombatResult()
        {
            if (!combat.IsCombatFinished || IsAwaitingContinue)
            {
                return;
            }

            // [NEW] Đảm bảo không còn cửa sổ chọn đan.
            combatItemUI.Hide();

            pendingStep = PendingStep.AwaitContinue;

            switch (combat.State)
            {
                case CombatState.Victory:

                    combatLogUI.ShowVictory(
                        combat.Enemy.CharacterName,
                        combat.VictoryMPRecovered
                    );

                    ClaimVictoryReward();

                    break;

                case CombatState.Defeat:

                    combatLogUI.ShowDefeat(
                        combat.Enemy.CharacterName
                    );

                    break;

                case CombatState.Escaped:

                    combatLogUI.ShowEscape();

                    break;
            }

            SetProcessing(false);
            RefreshCombatResult();
        }

        private void ClaimVictoryReward()
        {
            if (isClaimingReward ||
                combat.State != CombatState.Victory)
            {
                return;
            }

            if (rewardSession.CurrentReward == null)
            {
                lastClaimResult = RewardClaimResult.InvalidReward;

                Debug.LogError(
                    "[CombatUIController] Victory thiếu CombatReward.",
                    this
                );

                return;
            }

            if (IsRewardClaimed)
            {
                lastClaimResult = RewardClaimResult.Success;
                return;
            }

            isClaimingReward = true;

            try
            {
                lastClaimResult = rewardSession.TryClaim();
            }
            finally
            {
                isClaimingReward = false;
            }
        }

        private void RefreshCombatResult()
        {
            if (!isBound ||
                !IsAwaitingContinue ||
                !combat.IsCombatFinished)
            {
                return;
            }

            combatResultUI.ShowResult(
                combat,
                rewardSession.CurrentReward,
                lastClaimResult
            );
        }

        private void HandleContinueRequested(CombatState result)
        {
            if (!isBound ||
                !IsAwaitingContinue ||
                !combat.IsCombatFinished ||
                result != combat.State ||
                isClaimingReward)
            {
                return;
            }

            if (result == CombatState.Victory &&
                !IsRewardClaimed)
            {
                ClaimVictoryReward();

                RefreshCombatResult();

                if (lastClaimResult ==
                    RewardClaimResult.InventoryFull)
                {
                    inventoryUI.Open();
                }

                return;
            }

            pendingStep = PendingStep.None;

            combatResultUI.Hide();

            SetProcessing(false);
        }

        private void HandleStateChanged(CombatState state)
        {
            RefreshActionButtons();
        }

        private void HandleTurnStarted(int turn)
        {
            UpdateTurnNumber(turn);
            RefreshActionButtons();
        }

        private void HandlePlayerMPChanged(
            int currentMP,
            int maxMP)
        {
            RefreshActionButtons();
        }

        private void UpdateTurnNumber(int turn)
        {
            turnNumberText.text = turn.ToString("D2");
        }

        private void SetProcessing(bool processing)
        {
            isProcessing = processing;
            RefreshActionButtons();
        }

        // [MODIFIED] Khóa hành động khi đang chọn vật phẩm.
        private void RefreshActionButtons()
        {
            if (!isBound)
            {
                return;
            }

            int currentMP = combat.Player != null
                ? combat.Player.CurrentMP
                : 0;

            bool lockInput = isProcessing || IsSelectingItem;

            foreach (CombatActionButtonUI button in actionButtons)
            {
                button.SetState(
                    combat.State,
                    currentMP,
                    combat.CanEscape,
                    lockInput
                );
            }
        }

#if UNITY_EDITOR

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
                !enemyData.HasValidPattern() ||
                !enemyData.HasValidRewards())
            {
                Debug.LogWarning(
                    "Enemy Data hoặc phần thưởng không hợp lệ.",
                    this
                );

                return;
            }

            if (HasPendingReward || isClaimingReward)
            {
                Debug.LogWarning(
                    "Hãy nhận phần thưởng trước khi reset.",
                    this
                );

                return;
            }

            if (inventoryUI.IsOpen)
            {
                inventoryUI.Close();
            }

            StopAllCoroutines();

            UnbindUI();

            combatResultUI.Hide();

            // [NEW]
            combatItemUI.Hide();

            if (!playerSession.ResetPlayerForTesting())
            {
                BindUI();

                if (IsAwaitingContinue)
                {
                    RefreshCombatResult();
                }
                else if (pendingStep != PendingStep.None)
                {
                    StartCoroutine(ProcessPendingStep());
                }

                return;
            }

            CreateCombatSystem();

            pendingStep = PendingStep.None;
            isProcessing = false;
            predictedDamageBeforeGuard = 0;

            BindUI();

            StartConfiguredCombat();
        }

        // [MODIFIED] Bổ sung trạng thái chọn vật phẩm.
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

            PlayerRuntime player = playerSession.Player;

            Debug.Log(
                $"[CombatUIController]\n" +
                $"State: {combat.State}\n" +
                $"Turn: {combat.TurnCount}\n" +
                $"Player: {combat.Player.CharacterName}\n" +
                $"HP: {combat.Player.CurrentHP}/{combat.Player.MaxHP}\n" +
                $"MP: {combat.Player.CurrentMP}/{combat.Player.MaxMP}\n" +
                $"Enemy: {combat.Enemy.CharacterName}\n" +
                $"Enemy HP: {combat.Enemy.CurrentHP}/{combat.Enemy.MaxHP}\n" +
                $"Can Escape: {combat.CanEscape}\n" +
                $"Processing: {isProcessing}\n" +
                $"Selecting Item: {IsSelectingItem}\n" +
                $"Pending Step: {pendingStep}\n" +
                $"Shared Player: {ReferenceEquals(combat.Player, Player)}\n" +
                $"Reward Pending: {HasPendingReward}\n" +
                $"Reward Claimed: {IsRewardClaimed}\n" +
                $"Silver: {player.Wallet.Silver}\n" +
                $"Orb: {player.Wallet.Orb}\n" +
                $"Inventory: {player.Inventory.UsedSlots}/" +
                $"{player.Inventory.Capacity}",
                this
            );
        }

        [ContextMenu("Test/04 - Validate Shared Player")]
        private void TestValidateSharedPlayer()
        {
            if (!Application.isPlaying ||
                combat == null ||
                combat.Player == null ||
                playerSession == null ||
                !playerSession.IsInitialized)
            {
                Debug.LogError(
                    "[Shared Player Test] Chưa có dữ liệu Player hoặc Combat.",
                    this
                );

                return;
            }

            CharacterStats stats = playerSession.Player.Stats;

            bool sameControllerStats = ReferenceEquals(Player, stats);

            bool sameCombatStats =
                ReferenceEquals(combat.Player, stats);

            bool sameHP =
                combat.Player.CurrentHP == stats.CurrentHP;

            bool sameMP =
                combat.Player.CurrentMP == stats.CurrentMP;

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
                $"HP: {stats.CurrentHP}/{stats.MaxHP}\n" +
                $"MP: {stats.CurrentMP}/{stats.MaxMP}\n" +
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

        // [NEW] Cấp thuốc vào PlayerSession thật để test tích hợp.
        [ContextMenu("Test/05 - Add Combat Recovery Pills")]
        private void TestAddCombatRecoveryPills()
        {
            if (!Application.isPlaying ||
                !isInitialized ||
                !isBound ||
                isProcessing ||
                combat.State != CombatState.PlayerTurn)
            {
                Debug.LogWarning(
                    "Hãy chạy test trong lượt Player.",
                    this
                );

                return;
            }

            const string path =
                "Assets/_Project/Data/Items/Consumables/";

            ConsumableDataSO hpPill =
                UnityEditor.AssetDatabase
                    .LoadAssetAtPath<ConsumableDataSO>(
                        path + "Item_HoiHuyetDan.asset"
                    );

            ConsumableDataSO mpPill =
                UnityEditor.AssetDatabase
                    .LoadAssetAtPath<ConsumableDataSO>(
                        path + "Item_HoiLinhDan.asset"
                    );

            if (hpPill == null || mpPill == null)
            {
                Debug.LogError(
                    "Không tìm thấy asset đan hồi phục.",
                    this
                );

                return;
            }

            PlayerRuntime player = playerSession.Player;

            if (player.Inventory.GetQuantity(hpPill.ItemId) > 0 ||
                player.Inventory.GetQuantity(mpPill.ItemId) > 0)
            {
                Debug.LogWarning(
                    "Hãy dùng Player chưa có hai loại thuốc để tạo dữ liệu test.",
                    this
                );

                return;
            }

            if (player.Inventory.FreeSlots < 2)
            {
                Debug.LogWarning(
                    "Cần ít nhất hai ô trống.",
                    this
                );

                return;
            }

            // Dùng giao dịch đã kiểm thử để thêm cả hai loại.
            var testPackage = new CombatReward(
                0,
                0,
                new (ItemDataSO, int)[]
                {
                    (hpPill, 5),
                    (mpPill, 3)
                }
            );

            RewardClaimResult result =
                testPackage.TryClaim(player);

            if (result != RewardClaimResult.Success)
            {
                Debug.LogError(
                    $"Không thể thêm thuốc kiểm thử: {result}",
                    this
                );

                return;
            }

            Debug.Log(
                "[Combat Item Test] Đã thêm " +
                "5 Hồi Huyết Đan và 3 Hồi Linh Đan.",
                this
            );
        }

#endif
    }
}