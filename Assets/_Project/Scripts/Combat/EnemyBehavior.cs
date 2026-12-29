using System;
using GiangHoKy.Character;

namespace GiangHoKy.Combat
{
    public class EnemyBehavior
    {
        // ==============================
        // DỮ LIỆU CẤU HÌNH
        // ==============================

        private readonly EnemyDataSO enemyData;
        private readonly CombatConfigSO combatConfig;

        // ==============================
        // TRẠNG THÁI RUNTIME
        // ==============================

        private int currentActionIndex;

        public int CurrentActionIndex => currentActionIndex;

        public int ActionCount => enemyData.ActionCount;

        // Hành động hiện tại của Enemy.
        public EnemyActionData CurrentAction =>
            enemyData.GetAction(currentActionIndex);

        // Loại hành động hiện tại.
        public EnemyActionType CurrentActionType =>
            CurrentAction.ActionType;

        // Kiểm tra Enemy có đang tấn công.
        public bool IsAttacking =>
            CurrentAction.IsAttack;

        // Kiểm tra Enemy có đang phòng thủ.
        public bool IsGuarding =>
            CurrentActionType == EnemyActionType.Guard;

        // Kiểm tra Enemy có đang tích lực.
        public bool IsCharging =>
            CurrentActionType == EnemyActionType.Charge;

        // ==============================
        // KHỞI TẠO
        // ==============================

        public EnemyBehavior(
            EnemyDataSO enemyData,
            CombatConfigSO combatConfig)
        {
            if (enemyData == null)
            {
                throw new ArgumentNullException(
                    nameof(enemyData)
                );
            }

            if (combatConfig == null)
            {
                throw new ArgumentNullException(
                    nameof(combatConfig)
                );
            }

            if (!enemyData.HasValidPattern())
            {
                throw new ArgumentException(
                    $"Action Pattern của " +
                    $"{enemyData.CharacterName} không hợp lệ.",
                    nameof(enemyData)
                );
            }

            this.enemyData = enemyData;
            this.combatConfig = combatConfig;

            currentActionIndex = 0;
        }

        // ==============================
        // ENEMY INTENT
        // ==============================

        // Dự báo sát thương của hành động hiện tại.
        public int CalculateIntentDamage(
            CharacterStats attacker,
            CharacterStats target,
            float damageReduction = 0f)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(
                    nameof(attacker)
                );
            }

            if (target == null)
            {
                throw new ArgumentNullException(
                    nameof(target)
                );
            }

            // Không gây sát thương khi đã tử trận.
            if (attacker.IsDead || target.IsDead)
            {
                return 0;
            }

            // Guard và Charge không gây sát thương.
            if (!IsAttacking)
            {
                return 0;
            }

            return DamageCalculator.CalculateDamage(
                attacker.Attack,
                target.Defense,
                CurrentAction.DamageMultiplier,
                combatConfig.DefenseConstant,
                damageReduction
            );
        }

        // Lấy tỷ lệ giảm sát thương khi Enemy phòng thủ.
        public float GetDamageReduction()
        {
            return CurrentAction.DamageReduction;
        }

        // ==============================
        // QUẢN LÝ HÀNH ĐỘNG
        // ==============================

        // Chuyển sang hành động tiếp theo.
        public void AdvanceAction()
        {
            currentActionIndex =
                (currentActionIndex + 1) % ActionCount;
        }

        // Đưa hành vi về hành động đầu tiên.
        public void ResetPattern()
        {
            currentActionIndex = 0;
        }
    }
}