using System;
using GiangHoKy.Character;

namespace GiangHoKy.Combat
{
    public class CombatSystem
    {
        // ==============================
        // DỮ LIỆU CẤU HÌNH
        // ==============================

        private readonly CombatConfigSO combatConfig;

        // ==============================
        // NHÂN VẬT THAM CHIẾN
        // ==============================

        public CharacterStats Player { get; private set; }

        public CharacterStats Enemy { get; private set; }

        public EnemyBehavior Behavior { get; private set; }

        // ==============================
        // TRẠNG THÁI CHIẾN ĐẤU
        // ==============================

        public CombatState State { get; private set; }

        public int TurnCount { get; private set; }

        public bool CanEscape { get; private set; }

        public bool IsPlayerGuarding { get; private set; }

        public bool IsCombatActive =>
            State == CombatState.PlayerTurn ||
            State == CombatState.EnemyTurn;

        public bool IsCombatFinished =>
            State == CombatState.Victory ||
            State == CombatState.Defeat ||
            State == CombatState.Escaped;

        // ==============================
        // KẾT QUẢ HÀNH ĐỘNG
        // ==============================

        public int LastPlayerDamage { get; private set; }

        public int LastEnemyDamage { get; private set; }

        public int LastMPRecovered { get; private set; }

        public int VictoryMPRecovered { get; private set; }

        // ==============================
        // EVENTS
        // ==============================

        public event Action<CombatState> OnStateChanged;

        public event Action<int> OnTurnStarted;

        // ==============================
        // KHỞI TẠO
        // ==============================

        public CombatSystem(CombatConfigSO combatConfig)
        {
            if (combatConfig == null)
            {
                throw new ArgumentNullException(
                    nameof(combatConfig)
                );
            }

            this.combatConfig = combatConfig;

            State = CombatState.None;
        }

        // ==============================
        // BẮT ĐẦU TRẬN ĐẤU
        // ==============================

        public bool StartCombat(
            CharacterStats player,
            EnemyDataSO enemyData,
            bool canEscape = true)
        {
            // Không cho phép mở trận mới khi đang chiến đấu.
            if (IsCombatActive)
            {
                return false;
            }

            if (player == null || player.IsDead)
            {
                return false;
            }

            if (enemyData == null ||
                !enemyData.HasValidPattern())
            {
                return false;
            }

            // Giữ nguyên Player hiện tại.
            Player = player;

            // Khởi tạo Enemy mới cho trận đấu.
            Enemy = new CharacterStats(enemyData);

            Behavior = new EnemyBehavior(
                enemyData,
                combatConfig
            );

            CanEscape = canEscape;

            TurnCount = 1;

            IsPlayerGuarding = false;

            LastPlayerDamage = 0;
            LastEnemyDamage = 0;
            LastMPRecovered = 0;
            VictoryMPRecovered = 0;

            ChangeState(CombatState.PlayerTurn);

            OnTurnStarted?.Invoke(TurnCount);

            return true;
        }

        // ==============================
        // ENEMY INTENT
        // ==============================

        // Dự báo sát thương trước khi Player lựa chọn.
        public int GetEnemyIntentDamage(
            bool previewGuard = false)
        {
            if (!IsCombatActive)
            {
                return 0;
            }

            float reduction =
                previewGuard || IsPlayerGuarding
                    ? combatConfig.GuardDamageReduction
                    : 0f;

            return Behavior.CalculateIntentDamage(
                Enemy,
                Player,
                reduction
            );
        }

        // ==============================
        // LƯỢT NGƯỜI CHƠI
        // ==============================

        public CombatActionResult TryPerformPlayerAction(
            PlayerActionType action)
        {
            if (State != CombatState.PlayerTurn)
            {
                return CombatActionResult.InvalidState;
            }

            // Kiểm tra điều kiện trước khi thay đổi dữ liệu.
            switch (action)
            {
                case PlayerActionType.NormalAttack:
                case PlayerActionType.Guard:
                    break;

                case PlayerActionType.Skill:

                    if (!Player.HasEnoughMP(
                        combatConfig.SkillMPCost))
                    {
                        return CombatActionResult.NotEnoughMP;
                    }

                    break;

                case PlayerActionType.Escape:

                    if (!CanEscape)
                    {
                        return CombatActionResult.EscapeNotAllowed;
                    }

                    break;

                default:
                    return CombatActionResult.InvalidAction;
            }

            // Xóa kết quả của lượt trước.
            LastPlayerDamage = 0;
            LastEnemyDamage = 0;
            LastMPRecovered = 0;

            IsPlayerGuarding = false;

            // Thực hiện hành động đã được xác thực.
            switch (action)
            {
                case PlayerActionType.NormalAttack:

                    PerformNormalAttack();
                    break;

                case PlayerActionType.Skill:

                    PerformSkill();
                    break;

                case PlayerActionType.Guard:

                    PerformGuard();
                    break;

                case PlayerActionType.Escape:

                    EndCombat(CombatState.Escaped);

                    return CombatActionResult.Success;
            }

            // Enemy chết thì kết thúc trận ngay lập tức.
            if (Enemy.IsDead)
            {
                EndCombat(CombatState.Victory);

                return CombatActionResult.Success;
            }

            // Chuyển sang lượt Enemy.
            ChangeState(CombatState.EnemyTurn);

            return CombatActionResult.Success;
        }

        // ==============================
        // HÀNH ĐỘNG CỦA PLAYER
        // ==============================

        // Tấn công thường và hồi nội lực.
        private void PerformNormalAttack()
        {
            DealPlayerDamage(
                combatConfig.NormalAttackMultiplier
            );

            LastMPRecovered = Player.RestoreMP(
                combatConfig.NormalAttackMPRecovery
            );
        }

        // Sử dụng võ công.
        private void PerformSkill()
        {
            Player.TrySpendMP(
                combatConfig.SkillMPCost
            );

            DealPlayerDamage(
                combatConfig.SkillDamageMultiplier
            );
        }

        // Kích hoạt trạng thái phòng thủ.
        private void PerformGuard()
        {
            IsPlayerGuarding = true;
        }

        // Tính sát thương Player gây ra cho Enemy.
        private void DealPlayerDamage(float multiplier)
        {
            int damage = DamageCalculator.CalculateDamage(
                Player.Attack,
                Enemy.Defense,
                multiplier,
                combatConfig.DefenseConstant,
                Behavior.GetDamageReduction()
            );

            LastPlayerDamage = Enemy.TakeDamage(damage);
        }

        // ==============================
        // LƯỢT KẺ ĐỊCH
        // ==============================

        public bool ResolveEnemyTurn()
        {
            if (State != CombatState.EnemyTurn)
            {
                return false;
            }

            if (Enemy.IsDead)
            {
                EndCombat(CombatState.Victory);

                return false;
            }

            // Enemy chỉ gây sát thương khi đang tấn công.
            if (Behavior.IsAttacking)
            {
                PerformEnemyAttack();
            }

            // Phòng thủ chỉ tồn tại trong một lượt.
            IsPlayerGuarding = false;

            // Kiểm tra người chơi tử trận.
            if (Player.IsDead)
            {
                EndCombat(CombatState.Defeat);

                return true;
            }

            // Chuyển sang hành động tiếp theo của Enemy.
            Behavior.AdvanceAction();

            TurnCount++;

            ChangeState(CombatState.PlayerTurn);

            OnTurnStarted?.Invoke(TurnCount);

            return true;
        }

        // Thực hiện đòn tấn công của Enemy.
        private void PerformEnemyAttack()
        {
            // Tính sát thương trước khi Player phòng thủ.
            int originalDamage =
                Behavior.CalculateIntentDamage(
                    Enemy,
                    Player
                );

            // Tính sát thương sau khi áp dụng phòng thủ.
            int finalDamage = GetEnemyIntentDamage();

            LastEnemyDamage = Player.TakeDamage(finalDamage);

            // Chỉ hồi MP khi phòng thủ thực sự giảm sát thương.
            if (IsPlayerGuarding &&
                !Player.IsDead &&
                finalDamage < originalDamage)
            {
                LastMPRecovered = Player.RestoreMP(
                    combatConfig.GuardMPRecovery
                );
            }
        }

        // ==============================
        // KẾT THÚC TRẬN ĐẤU
        // ==============================

        private void EndCombat(CombatState result)
        {
            // Tránh xử lý kết thúc nhiều lần.
            if (!IsCombatActive)
            {
                return;
            }

            IsPlayerGuarding = false;

            if (result == CombatState.Victory)
            {
                RecoverVictoryMP();
            }

            ChangeState(result);
        }

        // Hồi 30% MaxMP sau chiến thắng.
        private void RecoverVictoryMP()
        {
            int recovery = combatConfig
                .CalculateVictoryMPRecovery(Player.MaxMP);

            VictoryMPRecovered = Player.RestoreMP(recovery);
        }

        // ==============================
        // QUẢN LÝ STATE
        // ==============================

        private void ChangeState(CombatState newState)
        {
            if (State == newState)
            {
                return;
            }

            State = newState;

            OnStateChanged?.Invoke(State);
        }
    }
}