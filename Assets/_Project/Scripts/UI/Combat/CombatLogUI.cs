using TMPro;
using UnityEngine;
using GiangHoKy.Combat;

namespace GiangHoKy.UI.Combat
{
    public class CombatLogUI : MonoBehaviour
    {
        // ==============================
        // UI REFERENCES
        // ==============================

        [Header("Thành phần giao diện")]

        [SerializeField]
        private TMP_Text logTitleText;

        [SerializeField]
        private TMP_Text logContentText;

        // ==============================
        // COLOR SETTINGS
        // ==============================

        [Header("Màu tiêu đề")]

        [SerializeField]
        private Color normalTitleColor =
            new Color32(198, 166, 107, 255);

        [SerializeField]
        private Color warningTitleColor =
            new Color32(255, 171, 85, 255);

        [SerializeField]
        private Color victoryTitleColor =
            new Color32(240, 204, 117, 255);

        [SerializeField]
        private Color defeatTitleColor =
            new Color32(255, 85, 85, 255);

        [Header("Màu nội dung")]

        [SerializeField]
        private Color playerColor =
            new Color32(131, 199, 245, 255);

        [SerializeField]
        private Color enemyColor =
            new Color32(233, 162, 59, 255);

        [SerializeField]
        private Color damageColor =
            new Color32(255, 120, 109, 255);

        [SerializeField]
        private Color recoveryColor =
            new Color32(131, 214, 154, 255);

        [SerializeField]
        private Color manaColor =
            new Color32(105, 191, 255, 255);

        [SerializeField]
        private Color manaCostColor =
            new Color32(195, 160, 255, 255);

        // ==============================
        // CONSTANTS
        // ==============================

        private const string DefaultTitle =
            "NHẬT KÝ CHIẾN ĐẤU";

        // ==============================
        // BẮT ĐẦU TRẬN ĐẤU
        // ==============================

        public void ShowCombatStart(
            string playerName,
            string enemyName)
        {
            string player = Colorize(
                playerName,
                playerColor
            );

            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            ShowMessage(
                DefaultTitle,
                $"{player} chạm trán {enemy}!",
                normalTitleColor
            );
        }

        // ==============================
        // HÀNH ĐỘNG PLAYER
        // ==============================

        public void ShowPlayerAction(
            PlayerActionType action,
            string playerName,
            int damage,
            int recoveredMP,
            int skillMPCost)
        {
            string player = Colorize(
                playerName,
                playerColor
            );

            string damageText = FormatDamage(damage);

            string message;

            switch (action)
            {
                case PlayerActionType.NormalAttack:

                    message =
                        $"{player} gây {damageText}.";

                    if (recoveredMP > 0)
                    {
                        message +=
                            $" Hồi {FormatMana(recoveredMP)}.";
                    }

                    break;

                case PlayerActionType.Skill:

                    string cost = Colorize(
                        $"{skillMPCost} MP",
                        manaCostColor
                    );

                    message =
                        $"{player} thi triển Võ Công, " +
                        $"gây {damageText}. " +
                        $"Tiêu hao {cost}.";

                    break;

                case PlayerActionType.Guard:

                    message =
                        $"{player} vào thế phòng thủ.";

                    break;

                case PlayerActionType.Escape:

                    ShowEscape();
                    return;

                default:

                    message = "Hành động không xác định.";

                    break;
            }

            ShowMessage(
                DefaultTitle,
                message,
                normalTitleColor
            );
        }

        // ==============================
        // HÀNH ĐỘNG ENEMY
        // ==============================

        public void ShowEnemyAction(
            EnemyActionType action,
            string enemyName,
            int damage,
            bool playerGuarded,
            int recoveredMP,
            float damageReduction,
            bool guardReducedDamage = false)
        {
            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            string damageText = FormatDamage(damage);

            string message;

            switch (action)
            {
                case EnemyActionType.NormalAttack:
                case EnemyActionType.HeavyAttack:

                    if (playerGuarded && guardReducedDamage)
                    {
                        string guardText = Colorize(
                            "Phòng thủ thành công!",
                            recoveryColor
                        );

                        message =
                            $"{guardText} Nhận {damageText}.";

                        if (recoveredMP > 0)
                        {
                            message +=
                                $" Hồi {FormatMana(recoveredMP)}.";
                        }
                    }
                    else
                    {
                        string actionText =
                            action == EnemyActionType.HeavyAttack
                                ? "tung Trọng kích"
                                : "phản công";

                        message =
                            $"{enemy} {actionText}, " +
                            $"gây {damageText}.";
                    }

                    break;

                case EnemyActionType.Guard:

                    string reduction = Colorize(
                        $"{damageReduction:P0}",
                        playerColor
                    );

                    message =
                        $"{enemy} phòng thủ, " +
                        $"giảm {reduction} sát thương.";

                    break;

                case EnemyActionType.Charge:

                    message =
                        $"{enemy} đang tích lực cho " +
                        "đòn đánh tiếp theo!";

                    break;

                default:

                    message = "Hành động không xác định.";

                    break;
            }

            ShowMessage(
                DefaultTitle,
                message,
                normalTitleColor
            );
        }

        // ==============================
        // HÀNH ĐỘNG KHÔNG HỢP LỆ
        // ==============================

        public void ShowActionError(
            CombatActionResult result,
            int currentMP = 0,
            int requiredMP = 0)
        {
            string message;

            switch (result)
            {
                case CombatActionResult.NotEnoughMP:

                    message =
                        "Không đủ nội lực! " +
                        $"Cần {FormatMana(requiredMP)}, " +
                        $"hiện có {FormatMana(currentMP)}.";

                    break;

                case CombatActionResult.EscapeNotAllowed:

                    message =
                        "Không thể rút lui khỏi trận đấu này.";

                    break;

                case CombatActionResult.InvalidState:

                    message =
                        "Chưa đến lượt của bạn.";

                    break;

                case CombatActionResult.InvalidAction:

                    message =
                        "Hành động không hợp lệ.";

                    break;

                case CombatActionResult.Success:

                    return;

                default:

                    message =
                        "Không thể thực hiện hành động.";

                    break;
            }

            ShowWarning(message);
        }

        // ==============================
        // KẾT QUẢ TRẬN ĐẤU
        // ==============================

        public void ShowVictory(
            string enemyName,
            int recoveredMP)
        {
            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            string message =
                $"Đánh bại {enemy}.";

            if (recoveredMP > 0)
            {
                message +=
                    $" Hồi phục {FormatMana(recoveredMP)}.";
            }

            ShowMessage(
                "CHIẾN THẮNG",
                message,
                victoryTitleColor
            );
        }

        public void ShowDefeat(string enemyName)
        {
            string enemy = Colorize(
                enemyName,
                enemyColor
            );

            ShowMessage(
                "THẤT BẠI",
                $"Bạn đã bị {enemy} đánh bại.",
                defeatTitleColor
            );
        }

        public void ShowEscape()
        {
            ShowMessage(
                "RÚT LUI",
                "Bạn đã rút lui và không nhận phần thưởng.",
                warningTitleColor
            );
        }

        // ==============================
        // THÔNG BÁO CHUNG
        // ==============================

        public void ShowWarning(string message)
        {
            ShowMessage(
                "KHÔNG THỂ THỰC HIỆN",
                message,
                warningTitleColor
            );
        }

        public void ShowCustomMessage(string message)
        {
            ShowMessage(
                DefaultTitle,
                message,
                normalTitleColor
            );
        }

        public void ClearLog()
        {
            ShowMessage(
                DefaultTitle,
                string.Empty,
                normalTitleColor
            );
        }

        // ==============================
        // FORMAT TEXT
        // ==============================

        // Tạo nội dung sát thương có màu.
        private string FormatDamage(int damage)
        {
            return Colorize(
                $"{damage} sát thương",
                damageColor
            );
        }

        // Tạo nội dung MP có màu.
        private string FormatMana(int amount)
        {
            return Colorize(
                $"{amount} MP",
                manaColor
            );
        }

        // Chuyển Unity Color thành Rich Text.
        private string Colorize(string text, Color color)
        {
            string hex = ColorUtility.ToHtmlStringRGB(color);

            return $"<color=#{hex}>{text}</color>";
        }

        // ==============================
        // CẬP NHẬT UI
        // ==============================

        private void ShowMessage(
            string title,
            string content,
            Color titleColor)
        {
            if (!ValidateReferences())
            {
                return;
            }

            logTitleText.text = title;
            logTitleText.color = titleColor;

            logContentText.text = content;
        }

        private bool ValidateReferences()
        {
            if (logTitleText == null ||
                logContentText == null)
            {
                Debug.LogError(
                    $"[{nameof(CombatLogUI)}] " +
                    $"{name}: Chưa gán đầy đủ Text.",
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

        [ContextMenu("Test/01 - Combat Start")]
        private void TestCombatStart()
        {
            if (!Application.isPlaying) return;

            ShowCombatStart(
                "Lãng Khách",
                "Huyết Lang"
            );
        }

        [ContextMenu("Test/02 - Normal Attack")]
        private void TestNormalAttack()
        {
            if (!Application.isPlaying) return;

            ShowPlayerAction(
                PlayerActionType.NormalAttack,
                "Lãng Khách",
                14,
                5,
                0
            );
        }

        [ContextMenu("Test/03 - Skill")]
        private void TestSkill()
        {
            if (!Application.isPlaying) return;

            ShowPlayerAction(
                PlayerActionType.Skill,
                "Lãng Khách",
                29,
                0,
                20
            );
        }

        [ContextMenu("Test/04 - Enemy Attack")]
        private void TestEnemyAttack()
        {
            if (!Application.isPlaying) return;

            ShowEnemyAction(
                EnemyActionType.NormalAttack,
                "Huyết Lang",
                11,
                false,
                0,
                0f
            );
        }

        [ContextMenu("Test/05 - Heavy Attack")]
        private void TestHeavyAttack()
        {
            if (!Application.isPlaying) return;

            ShowEnemyAction(
                EnemyActionType.HeavyAttack,
                "Huyết Lang",
                22,
                false,
                0,
                0f
            );
        }

        [ContextMenu("Test/06 - Guard Success")]
        private void TestGuardSuccess()
        {
            if (!Application.isPlaying) return;

            ShowEnemyAction(
                EnemyActionType.HeavyAttack,
                "Huyết Lang",
                7,
                true,
                10,
                0f,
                true
            );
        }

        [ContextMenu("Test/07 - Enemy Guard")]
        private void TestEnemyGuard()
        {
            if (!Application.isPlaying) return;

            ShowEnemyAction(
                EnemyActionType.Guard,
                "Thạch Yêu",
                0,
                false,
                0,
                0.6f
            );
        }

        [ContextMenu("Test/08 - Enemy Charge")]
        private void TestEnemyCharge()
        {
            if (!Application.isPlaying) return;

            ShowEnemyAction(
                EnemyActionType.Charge,
                "Thạch Yêu",
                0,
                false,
                0,
                0f
            );
        }

        [ContextMenu("Test/09 - Not Enough MP")]
        private void TestNotEnoughMP()
        {
            if (!Application.isPlaying) return;

            ShowActionError(
                CombatActionResult.NotEnoughMP,
                10,
                20
            );
        }

        [ContextMenu("Test/10 - Escape Not Allowed")]
        private void TestEscapeNotAllowed()
        {
            if (!Application.isPlaying) return;

            ShowActionError(
                CombatActionResult.EscapeNotAllowed
            );
        }

        [ContextMenu("Test/11 - Victory")]
        private void TestVictory()
        {
            if (!Application.isPlaying) return;

            ShowVictory(
                "Huyết Lang",
                15
            );
        }

        [ContextMenu("Test/12 - Defeat")]
        private void TestDefeat()
        {
            if (!Application.isPlaying) return;

            ShowDefeat("Huyết Lang");
        }

        [ContextMenu("Test/13 - Escape")]
        private void TestEscape()
        {
            if (!Application.isPlaying) return;

            ShowEscape();
        }

        [ContextMenu("Test/14 - Clear Log")]
        private void TestClearLog()
        {
            if (!Application.isPlaying) return;

            ClearLog();
        }

#endif
    }
}