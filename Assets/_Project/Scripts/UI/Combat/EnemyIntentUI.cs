using TMPro;
using UnityEngine;
using UnityEngine.UI;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.UI.Combat
{
    public class EnemyIntentUI : MonoBehaviour
    {
        // ==============================
        // UI REFERENCES
        // ==============================

        [Header("Thành phần giao diện")]

        [SerializeField]
        private Image accentBar;

        [SerializeField]
        private Image intentIcon;

        [SerializeField]
        private TMP_Text intentNameText;

        [SerializeField]
        private TMP_Text intentDescriptionText;

        [SerializeField]
        private TMP_Text intentDetailText;

        // ==============================
        // ICON SETTINGS
        // ==============================

        [Header("Icon hành động")]

        [SerializeField]
        private Sprite normalAttackIcon;

        [SerializeField]
        private Sprite heavyAttackIcon;

        [SerializeField]
        private Sprite guardIcon;

        [SerializeField]
        private Sprite chargeIcon;

        // ==============================
        // COLOR SETTINGS
        // ==============================

        [Header("Màu hành động")]

        [SerializeField]
        private Color normalAttackColor =
            new Color32(233, 162, 59, 255);

        [SerializeField]
        private Color heavyAttackColor =
            new Color32(228, 81, 69, 255);

        [SerializeField]
        private Color guardColor =
            new Color32(99, 169, 222, 255);

        [SerializeField]
        private Color chargeColor =
            new Color32(189, 131, 245, 255);

        [SerializeField]
        private Color lethalColor =
            new Color32(255, 69, 69, 255);

        // ==============================
        // RUNTIME DATA
        // ==============================

        private CombatSystem combatSystem;

        private CharacterStats observedPlayer;

        private Sprite defaultIcon;

        private bool isSubscribed;

        public bool IsBound => combatSystem != null;

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

        private void Awake()
        {
            if (intentIcon != null)
            {
                defaultIcon = intentIcon.sprite;
            }
        }

        private void OnEnable()
        {
            if (!IsBound)
            {
                return;
            }

            SubscribeEvents();

            RefreshUI();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // ==============================
        // DATA BINDING
        // ==============================

        // Liên kết UI với hệ thống chiến đấu.
        public void Bind(CombatSystem combat)
        {
            if (combat == null)
            {
                Debug.LogError(
                    $"[{nameof(EnemyIntentUI)}] " +
                    "CombatSystem không hợp lệ.",
                    this
                );

                return;
            }

            if (!ValidateReferences())
            {
                return;
            }

            UnsubscribeEvents();

            combatSystem = combat;

            if (isActiveAndEnabled)
            {
                SubscribeEvents();

                RefreshUI();
            }
        }

        // Ngắt liên kết dữ liệu chiến đấu.
        public void Unbind()
        {
            UnsubscribeEvents();

            combatSystem = null;
        }

        // ==============================
        // EVENT SUBSCRIPTION
        // ==============================

        private void SubscribeEvents()
        {
            if (!IsBound || isSubscribed)
            {
                return;
            }

            combatSystem.OnTurnStarted += HandleTurnStarted;

            combatSystem.OnStateChanged += HandleStateChanged;

            isSubscribed = true;

            BindPlayerEvents();
        }

        private void UnsubscribeEvents()
        {
            if (!IsBound || !isSubscribed)
            {
                return;
            }

            combatSystem.OnTurnStarted -= HandleTurnStarted;

            combatSystem.OnStateChanged -= HandleStateChanged;

            UnbindPlayerEvents();

            isSubscribed = false;
        }

        // Theo dõi HP của Player hiện tại.
        private void BindPlayerEvents()
        {
            if (!IsBound)
            {
                return;
            }

            if (observedPlayer == combatSystem.Player)
            {
                return;
            }

            UnbindPlayerEvents();

            observedPlayer = combatSystem.Player;

            if (observedPlayer != null)
            {
                observedPlayer.OnHPChanged +=
                    HandlePlayerHPChanged;
            }
        }

        private void UnbindPlayerEvents()
        {
            if (observedPlayer == null)
            {
                return;
            }

            observedPlayer.OnHPChanged -=
                HandlePlayerHPChanged;

            observedPlayer = null;
        }

        // ==============================
        // EVENT HANDLERS
        // ==============================

        // Cập nhật Intent khi bắt đầu lượt mới.
        private void HandleTurnStarted(int turn)
        {
            BindPlayerEvents();

            RefreshUI();
        }

        // Xử lý khi trận đấu kết thúc.
        private void HandleStateChanged(CombatState state)
        {
            if (state == CombatState.Victory ||
                state == CombatState.Defeat ||
                state == CombatState.Escaped)
            {
                ShowFinishedState();
            }
        }

        // Cập nhật cảnh báo khi HP Player thay đổi.
        private void HandlePlayerHPChanged(
            int current,
            int max)
        {
            if (combatSystem.State == CombatState.PlayerTurn)
            {
                RefreshUI();
            }
        }

        // ==============================
        // CẬP NHẬT ENEMY INTENT
        // ==============================

        public void RefreshUI()
        {
            if (!IsBound || !ValidateReferences())
            {
                return;
            }

            if (!combatSystem.IsCombatActive)
            {
                ShowFinishedState();
                return;
            }

            EnemyBehavior behavior = combatSystem.Behavior;

            if (behavior == null)
            {
                return;
            }

            switch (behavior.CurrentActionType)
            {
                case EnemyActionType.NormalAttack:

                    DisplayAttack(
                        "Tấn công thường",
                        normalAttackIcon,
                        normalAttackColor
                    );

                    break;

                case EnemyActionType.HeavyAttack:

                    DisplayAttack(
                        "Trọng kích",
                        heavyAttackIcon,
                        heavyAttackColor
                    );

                    break;

                case EnemyActionType.Guard:

                    DisplayGuard();

                    break;

                case EnemyActionType.Charge:

                    DisplayCharge();

                    break;
            }
        }

        // ==============================
        // HIỂN THỊ TẤN CÔNG
        // ==============================

        private void DisplayAttack(
            string actionName,
            Sprite icon,
            Color actionColor)
        {
            int damage =
                combatSystem.GetEnemyIntentDamage();

            int guardedDamage =
                combatSystem.GetEnemyIntentDamage(true);

            int playerHP =
                combatSystem.Player.CurrentHP;

            bool isLethal = damage >= playerHP;

            bool isGuardLethal =
                guardedDamage >= playerHP;

            // Đổi màu cảnh báo khi có nguy cơ tử trận.
            Color displayColor =
                isLethal ? lethalColor : actionColor;

            SetVisuals(
                actionName,
                icon,
                displayColor
            );

            // Hiển thị sát thương dự kiến.
            if (isLethal)
            {
                intentDescriptionText.text =
                    $"<color=#FF4545><b>" +
                    $"{damage} sát thương • Có thể tử trận" +
                    $"</b></color>";
            }
            else
            {
                intentDescriptionText.text =
                    $"Sát thương dự kiến: " +
                    $"<color=#FF786D><b>" +
                    $"{damage}</b></color>";
            }

            // Kiểm tra phòng thủ có đủ để sống sót.
            if (isGuardLethal)
            {
                intentDetailText.text =
                    $"<color=#FF786D>" +
                    $"Phòng thủ vẫn mất {guardedDamage} HP" +
                    $"</color>";
            }
            else
            {
                intentDetailText.text =
                    $"Nếu phòng thủ: " +
                    $"<color=#83D69A><b>" +
                    $"{guardedDamage}</b></color>";
            }
        }

        // ==============================
        // HIỂN THỊ PHÒNG THỦ
        // ==============================

        private void DisplayGuard()
        {
            SetVisuals(
                "Phòng thủ",
                guardIcon,
                guardColor
            );

            float reduction =
                combatSystem.Behavior.GetDamageReduction();

            intentDescriptionText.text =
                $"Giảm <color=#63A9DE><b>" +
                $"{reduction:P0}</b></color> sát thương";

            intentDetailText.text =
                "Không tấn công lượt này";
        }

        // ==============================
        // HIỂN THỊ TÍCH LỰC
        // ==============================

        private void DisplayCharge()
        {
            SetVisuals(
                "Tích lực",
                chargeIcon,
                chargeColor
            );

            intentDescriptionText.text =
                "Chuẩn bị tung trọng kích";

            intentDetailText.text =
                "Không tấn công lượt này";
        }

        // ==============================
        // CẬP NHẬT HÌNH ẢNH
        // ==============================

        private void SetVisuals(
            string actionName,
            Sprite icon,
            Color color)
        {
            accentBar.color = color;

            intentNameText.text = actionName;
            intentNameText.color = color;

            // Sử dụng placeholder nếu chưa có icon thật.
            intentIcon.sprite =
                icon != null ? icon : defaultIcon;

            intentIcon.color = color;

            intentIcon.enabled =
                intentIcon.sprite != null;
        }

        // Hiển thị trạng thái khi chưa có trận
        // hoặc trận đấu đã kết thúc.
        private void ShowFinishedState()
        {
            if (!ValidateReferences())
            {
                return;
            }

            accentBar.color = Color.gray;

            intentIcon.enabled = false;

            intentNameText.color = Color.white;

            intentNameText.text =
                combatSystem != null &&
                combatSystem.IsCombatFinished
                    ? "Kết thúc"
                    : "Chờ chiến đấu";

            intentDescriptionText.text = string.Empty;
            intentDetailText.text = string.Empty;
        }

        // ==============================
        // VALIDATION
        // ==============================

        private bool ValidateReferences()
        {
            if (accentBar == null ||
                intentIcon == null ||
                intentNameText == null ||
                intentDescriptionText == null ||
                intentDetailText == null)
            {
                Debug.LogError(
                    $"[{nameof(EnemyIntentUI)}] " +
                    $"{name}: Chưa gán đầy đủ UI References.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // EDITOR TESTING
        // ==============================

#if UNITY_EDITOR

        [Header("Kiểm thử trong Editor")]

        [SerializeField]
        private CharacterDataSO testPlayerData;

        [SerializeField]
        private EnemyDataSO testWolfData;

        [SerializeField]
        private EnemyDataSO testStoneData;

        [SerializeField]
        private CombatConfigSO testCombatConfig;

        private CombatSystem testCombat;

        // Khởi tạo trận với Huyết Lang.
        [ContextMenu("Test/01 - Start Wolf Combat")]
        private void TestWolfCombat()
        {
            InitializeTestCombat(testWolfData);
        }

        // Khởi tạo trận với Thạch Yêu.
        [ContextMenu("Test/02 - Start Stone Combat")]
        private void TestStoneCombat()
        {
            InitializeTestCombat(testStoneData);
        }

        // Tạo trận đấu riêng để kiểm thử Intent.
        private void InitializeTestCombat(
            EnemyDataSO enemyData)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode trước."
                );

                return;
            }

            if (testPlayerData == null ||
                enemyData == null ||
                testCombatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán đầy đủ dữ liệu kiểm thử.",
                    this
                );

                return;
            }

            CharacterStats player =
                new CharacterStats(testPlayerData);

            testCombat = new CombatSystem(
                testCombatConfig
            );

            if (!testCombat.StartCombat(player, enemyData))
            {
                Debug.LogError(
                    "Không thể khởi tạo trận kiểm thử.",
                    this
                );

                return;
            }

            Bind(testCombat);

            Debug.Log(
                $"Đã khởi tạo Enemy Intent: " +
                $"{enemyData.CharacterName}",
                this
            );
        }

        // Chuyển Intent mà không gây sát thương.
        [ContextMenu("Test/03 - Next Intent")]
        private void TestNextIntent()
        {
            if (!CanRunTest())
            {
                return;
            }

            testCombat.Behavior.AdvanceAction();

            RefreshUI();

            Debug.Log(
                $"Intent: " +
                $"{testCombat.Behavior.CurrentActionType}",
                this
            );
        }

        // Kiểm tra cảnh báo sát thương chí tử.
        [ContextMenu("Test/04 - Set Player HP 15")]
        private void TestLowHP()
        {
            SetTestPlayerHP(15);
        }

        // Kiểm tra trường hợp phòng thủ vẫn tử trận.
        [ContextMenu("Test/05 - Set Player HP 5")]
        private void TestCriticalHP()
        {
            SetTestPlayerHP(5);
        }

        // Hồi đầy HP cho Player.
        [ContextMenu("Test/06 - Restore Player HP")]
        private void TestRestoreHP()
        {
            if (!CanRunTest())
            {
                return;
            }

            testCombat.Player.Heal(
                testCombat.Player.MaxHP
            );
        }

        // Thực hiện một lượt phòng thủ thật.
        [ContextMenu("Test/07 - Play Guard Turn")]
        private void TestGuardTurn()
        {
            if (!CanRunTest())
            {
                return;
            }

            CombatActionResult result =
                testCombat.TryPerformPlayerAction(
                    PlayerActionType.Guard
                );

            if (result == CombatActionResult.Success)
            {
                testCombat.ResolveEnemyTurn();
            }

            Debug.Log(
                $"Turn: {testCombat.TurnCount} | " +
                $"HP: {testCombat.Player.CurrentHP} | " +
                $"State: {testCombat.State}",
                this
            );
        }

        // Điều chỉnh HP thông qua CharacterStats
        // để kiểm tra Event cập nhật UI.
        private void SetTestPlayerHP(int targetHP)
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterStats player = testCombat.Player;

            targetHP = Mathf.Clamp(
                targetHP,
                1,
                player.MaxHP
            );

            if (player.CurrentHP > targetHP)
            {
                player.TakeDamage(
                    player.CurrentHP - targetHP
                );
            }
            else if (player.CurrentHP < targetHP)
            {
                player.Heal(
                    targetHP - player.CurrentHP
                );
            }

            Debug.Log(
                $"Test Player HP: {player.CurrentHP}",
                this
            );
        }

        private bool CanRunTest()
        {
            if (!Application.isPlaying ||
                testCombat == null ||
                combatSystem != testCombat ||
                !testCombat.IsCombatActive)
            {
                Debug.LogWarning(
                    "Hãy khởi tạo trận kiểm thử trước.",
                    this
                );

                return false;
            }

            return true;
        }

#endif
    }
}