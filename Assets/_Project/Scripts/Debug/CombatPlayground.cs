using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.Testing
{
    public class CombatPlayground : MonoBehaviour
    {
        [Header("Dữ liệu nhân vật")]

        [SerializeField]
        private CharacterDataSO playerData;

        [SerializeField]
        private EnemyDataSO enemyData;

        [SerializeField]
        private CombatConfigSO combatConfig;

        [Header("Thiết lập chiến đấu")]

        [SerializeField]
        private bool canEscape = true;

        [SerializeField]
        private bool autoStartCombat = true;

        private CharacterStats player;
        private CombatSystem combat;

        // ==============================
        // KHỞI TẠO
        // ==============================

        private void Start()
        {
            InitializePlayer();

            if (autoStartCombat)
            {
                StartCombat();
            }
        }

        // Tạo Player mới với đầy đủ HP và MP.
        [ContextMenu("01 - Reset Player")]
        private void InitializePlayer()
        {
            if (!CheckPlayMode())
            {
                return;
            }

            if (playerData == null || combatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán Player Data hoặc Combat Config.",
                    this
                );

                return;
            }

            if (combat != null && combat.IsCombatActive)
            {
                Debug.LogWarning(
                    "Không thể reset Player khi đang chiến đấu."
                );

                return;
            }

            player = new CharacterStats(playerData);

            combat = new CombatSystem(combatConfig);

            Debug.Log(
                $"<color=cyan>Đã khởi tạo " +
                $"{player.CharacterName}.</color>\n" +
                $"HP: {player.CurrentHP}/{player.MaxHP}\n" +
                $"MP: {player.CurrentMP}/{player.MaxMP}"
            );
        }

        // ==============================
        // BẮT ĐẦU CHIẾN ĐẤU
        // ==============================

        [ContextMenu("02 - Start Combat")]
        private void StartCombat()
        {
            if (!CheckPlayMode())
            {
                return;
            }

            if (player == null || combat == null)
            {
                Debug.LogWarning(
                    "Hãy khởi tạo Player trước."
                );

                return;
            }

            if (enemyData == null)
            {
                Debug.LogError(
                    "Chưa gán Enemy Data.",
                    this
                );

                return;
            }

            if (player.IsDead)
            {
                Debug.LogWarning(
                    "Player đã tử trận. Hãy Reset Player."
                );

                return;
            }

            if (combat.IsCombatActive)
            {
                Debug.LogWarning(
                    "Đang có một trận đấu diễn ra."
                );

                return;
            }

            bool success = combat.StartCombat(
                player,
                enemyData,
                canEscape
            );

            if (!success)
            {
                Debug.LogError(
                    "Không thể bắt đầu trận đấu. " +
                    "Hãy kiểm tra dữ liệu Enemy."
                );

                return;
            }

            Debug.Log(
                $"<color=yellow>" +
                $"===== BẮT ĐẦU CHIẾN ĐẤU =====\n" +
                $"{player.CharacterName} VS " +
                $"{combat.Enemy.CharacterName}" +
                $"</color>"
            );

            PrintCombatStatus();
        }

        // ==============================
        // HÀNH ĐỘNG NGƯỜI CHƠI
        // ==============================

        [ContextMenu("03 - Normal Attack")]
        private void NormalAttack()
        {
            ExecutePlayerAction(
                PlayerActionType.NormalAttack
            );
        }

        [ContextMenu("04 - Skill")]
        private void UseSkill()
        {
            ExecutePlayerAction(
                PlayerActionType.Skill
            );
        }

        [ContextMenu("05 - Guard")]
        private void Guard()
        {
            ExecutePlayerAction(
                PlayerActionType.Guard
            );
        }

        [ContextMenu("06 - Escape")]
        private void Escape()
        {
            ExecutePlayerAction(
                PlayerActionType.Escape
            );
        }

        // ==============================
        // XỬ LÝ LƯỢT PLAYER
        // ==============================

        private void ExecutePlayerAction(
            PlayerActionType action)
        {
            if (!CheckActiveCombat())
            {
                return;
            }

            CombatActionResult result =
                combat.TryPerformPlayerAction(action);

            if (result != CombatActionResult.Success)
            {
                PrintActionError(result);

                return;
            }

            PrintPlayerAction(action);

            // Nếu trận đấu đã kết thúc,
            // Enemy không được phản công.
            if (combat.IsCombatFinished)
            {
                PrintCombatResult();

                return;
            }

            ExecuteEnemyTurn();
        }

        // ==============================
        // XỬ LÝ LƯỢT ENEMY
        // ==============================

        private void ExecuteEnemyTurn()
        {
            if (combat.State != CombatState.EnemyTurn)
            {
                return;
            }

            // Lưu thông tin hành động trước khi chuyển lượt.
            EnemyActionType enemyAction =
                combat.Behavior.CurrentActionType;

            bool wasGuarding = combat.IsPlayerGuarding;

            bool success = combat.ResolveEnemyTurn();

            if (!success)
            {
                Debug.LogWarning(
                    "Không thể thực hiện lượt Enemy."
                );

                return;
            }

            PrintEnemyAction(
                enemyAction,
                wasGuarding
            );

            if (combat.IsCombatFinished)
            {
                PrintCombatResult();

                return;
            }

            PrintCombatStatus();
        }

        // ==============================
        // HIỂN THỊ HÀNH ĐỘNG PLAYER
        // ==============================

        private void PrintPlayerAction(
            PlayerActionType action)
        {
            string playerName = player.CharacterName;

            switch (action)
            {
                case PlayerActionType.NormalAttack:

                    Debug.Log(
                        $"<color=cyan>{playerName} " +
                        $"tấn công thường.</color>\n" +
                        $"Gây {combat.LastPlayerDamage} " +
                        $"sát thương.\n" +
                        $"Hồi {combat.LastMPRecovered} MP."
                    );

                    break;

                case PlayerActionType.Skill:

                    Debug.Log(
                        $"<color=cyan>{playerName} " +
                        $"sử dụng Võ Công.</color>\n" +
                        $"Gây {combat.LastPlayerDamage} " +
                        $"sát thương.\n" +
                        $"Tiêu hao {combatConfig.SkillMPCost} MP."
                    );

                    break;

                case PlayerActionType.Guard:

                    Debug.Log(
                        $"<color=cyan>{playerName} " +
                        $"chọn phòng thủ.</color>\n" +
                        $"Giảm " +
                        $"{combatConfig.GuardDamageReduction:P0} " +
                        $"sát thương nhận vào."
                    );

                    break;

                case PlayerActionType.Escape:

                    Debug.Log(
                        $"<color=yellow>{playerName} " +
                        $"đã rút lui.</color>"
                    );

                    break;
            }
        }

        // ==============================
        // HIỂN THỊ HÀNH ĐỘNG ENEMY
        // ==============================

        private void PrintEnemyAction(
            EnemyActionType action,
            bool wasGuarding)
        {
            string enemyName = combat.Enemy.CharacterName;

            switch (action)
            {
                case EnemyActionType.NormalAttack:
                case EnemyActionType.HeavyAttack:

                    Debug.Log(
                        $"<color=orange>{enemyName} sử dụng " +
                        $"{GetEnemyActionName(action)}.</color>\n" +
                        $"Gây {combat.LastEnemyDamage} " +
                        $"sát thương."
                    );

                    if (wasGuarding &&
                        combat.LastMPRecovered > 0)
                    {
                        Debug.Log(
                            $"<color=green>" +
                            $"Phòng thủ thành công! " +
                            $"Hồi {combat.LastMPRecovered} MP." +
                            $"</color>"
                        );
                    }

                    break;

                case EnemyActionType.Guard:

                    Debug.Log(
                        $"<color=orange>{enemyName} " +
                        $"đã phòng thủ.</color>"
                    );

                    break;

                case EnemyActionType.Charge:

                    Debug.Log(
                        $"<color=yellow>{enemyName} " +
                        $"đang tích lực!</color>"
                    );

                    break;
            }
        }

        // ==============================
        // HIỂN THỊ TRẠNG THÁI
        // ==============================

        [ContextMenu("07 - Show Combat Status")]
        private void PrintCombatStatus()
        {
            if (!CheckActiveCombat())
            {
                return;
            }

            EnemyBehavior behavior = combat.Behavior;

            string actionName = GetEnemyActionName(
                behavior.CurrentActionType
            );

            string intentDescription;

            if (behavior.IsAttacking)
            {
                int normalDamage =
                    combat.GetEnemyIntentDamage();

                int guardedDamage =
                    combat.GetEnemyIntentDamage(true);

                intentDescription =
                    $"Sát thương dự kiến: {normalDamage}\n" +
                    $"Nếu phòng thủ: {guardedDamage}";
            }
            else if (behavior.IsGuarding)
            {
                intentDescription =
                    $"Giảm " +
                    $"{behavior.GetDamageReduction():P0} " +
                    $"sát thương nhận vào.";
            }
            else
            {
                intentDescription =
                    "Đang chuẩn bị tung đòn trọng kích!";
            }

            Debug.Log(
                $"<color=yellow>" +
                $"========== LƯỢT {combat.TurnCount} ==========" +
                $"</color>\n\n" +

                $"<color=cyan>" +
                $"{player.CharacterName}</color>\n" +
                $"HP: {player.CurrentHP}/{player.MaxHP}\n" +
                $"MP: {player.CurrentMP}/{player.MaxMP}\n\n" +

                $"<color=orange>" +
                $"{combat.Enemy.CharacterName}</color>\n" +
                $"HP: {combat.Enemy.CurrentHP}/" +
                $"{combat.Enemy.MaxHP}\n\n" +

                $"<color=yellow>Ý ĐỊNH KẺ ĐỊCH</color>\n" +
                $"{actionName}\n" +
                $"{intentDescription}\n" +

                $"=============================="
            );
        }

        // ==============================
        // KẾT QUẢ TRẬN ĐẤU
        // ==============================

        private void PrintCombatResult()
        {
            string resultText;

            switch (combat.State)
            {
                case CombatState.Victory:

                    resultText =
                        $"<color=green>" +
                        $"===== CHIẾN THẮNG =====</color>\n" +
                        $"Hồi phục " +
                        $"{combat.VictoryMPRecovered} MP.";

                    break;

                case CombatState.Defeat:

                    resultText =
                        "<color=red>" +
                        "===== THẤT BẠI =====</color>";

                    break;

                case CombatState.Escaped:

                    resultText =
                        "<color=yellow>" +
                        "===== RÚT LUI =====</color>\n" +
                        "Không nhận phần thưởng.";

                    break;

                default:
                    return;
            }

            Debug.Log(
                $"{resultText}\n\n" +
                $"Tổng số lượt: {combat.TurnCount}\n" +
                $"HP còn lại: " +
                $"{player.CurrentHP}/{player.MaxHP}\n" +
                $"MP còn lại: " +
                $"{player.CurrentMP}/{player.MaxMP}"
            );
        }

        // ==============================
        // XỬ LÝ LỖI
        // ==============================

        private void PrintActionError(
            CombatActionResult result)
        {
            switch (result)
            {
                case CombatActionResult.NotEnoughMP:

                    Debug.LogWarning(
                        $"Không đủ nội lực! " +
                        $"Cần {combatConfig.SkillMPCost} MP, " +
                        $"hiện có {player.CurrentMP} MP."
                    );

                    break;

                case CombatActionResult.EscapeNotAllowed:

                    Debug.LogWarning(
                        "Không thể rút lui khỏi trận đấu này."
                    );

                    break;

                case CombatActionResult.InvalidState:

                    Debug.LogWarning(
                        "Chưa đến lượt của bạn."
                    );

                    break;

                default:

                    Debug.LogWarning(
                        "Hành động không hợp lệ."
                    );

                    break;
            }
        }

        // ==============================
        // HÀM HỖ TRỢ
        // ==============================

        private string GetEnemyActionName(
            EnemyActionType action)
        {
            return action switch
            {
                EnemyActionType.NormalAttack =>
                    "Tấn công thường",

                EnemyActionType.HeavyAttack =>
                    "Trọng kích",

                EnemyActionType.Guard =>
                    "Phòng thủ",

                EnemyActionType.Charge =>
                    "Tích lực",

                _ => "Không xác định"
            };
        }

        private bool CheckPlayMode()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode trước."
                );

                return false;
            }

            return true;
        }

        private bool CheckActiveCombat()
        {
            if (!CheckPlayMode())
            {
                return false;
            }

            if (combat == null || !combat.IsCombatActive)
            {
                Debug.LogWarning(
                    "Chưa có trận đấu nào đang diễn ra."
                );

                return false;
            }

            return true;
        }
    }
}