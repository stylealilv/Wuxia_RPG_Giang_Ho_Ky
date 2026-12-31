// [MODIFIED] CombatSystem.cs

using System;
using GiangHoKy.Character;
using GiangHoKy.Items;

namespace GiangHoKy.Combat
{
    public class CombatSystem
    {
        private readonly CombatConfigSO combatConfig;

        public CharacterStats Player { get; private set; }
        public CharacterStats Enemy { get; private set; }
        public EnemyBehavior Behavior { get; private set; }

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

        public int LastPlayerDamage { get; private set; }
        public int LastEnemyDamage { get; private set; }
        public int LastMPRecovered { get; private set; }
        public int VictoryMPRecovered { get; private set; }

        public int LastHPRecovered { get; private set; }
        public ConsumableDataSO LastUsedItem { get; private set; }

        private bool isExecutingAction;

        public event Action<CombatState> OnStateChanged;
        public event Action<int> OnTurnStarted;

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

        // Bắt đầu trận mới, giữ nguyên Player hiện tại.
        public bool StartCombat(
            CharacterStats player,
            EnemyDataSO enemyData,
            bool canEscape = true)
        {
            if (IsCombatActive || isExecutingAction)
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

            Player = player;

            Enemy = new CharacterStats(enemyData);

            Behavior = new EnemyBehavior(
                enemyData,
                combatConfig
            );

            CanEscape = canEscape;
            TurnCount = 1;

            ResetActionResults();

            VictoryMPRecovered = 0;

            ChangeState(CombatState.PlayerTurn);
            OnTurnStarted?.Invoke(TurnCount);

            return true;
        }

        // Dự báo sát thương của Enemy.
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

        // Xóa kết quả sau khi hành động được xác thực.
        private void ResetActionResults()
        {
            LastPlayerDamage = 0;
            LastEnemyDamage = 0;
            LastMPRecovered = 0;
            LastHPRecovered = 0;
            LastUsedItem = null;

            IsPlayerGuarding = false;
        }

        // Xử lý các hành động thông thường.
        public CombatActionResult TryPerformPlayerAction(
            PlayerActionType action)
        {
            if (isExecutingAction ||
                State != CombatState.PlayerTurn ||
                Player.IsDead)
            {
                return CombatActionResult.InvalidState;
            }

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

                case PlayerActionType.Item:
                    return CombatActionResult.InvalidItem;

                default:
                    return CombatActionResult.InvalidAction;
            }

            isExecutingAction = true;

            try
            {
                ResetActionResults();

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

                if (Enemy.IsDead)
                {
                    EndCombat(CombatState.Victory);
                    return CombatActionResult.Success;
                }

                ChangeState(CombatState.EnemyTurn);

                return CombatActionResult.Success;
            }
            finally
            {
                isExecutingAction = false;
            }
        }

        // Kiểm tra điều kiện sử dụng vật phẩm.
        public CombatActionResult CanUseItem(
            PlayerRuntime player,
            ConsumableDataSO item)
        {
            if (isExecutingAction ||
                State != CombatState.PlayerTurn ||
                Player == null ||
                Player.IsDead ||
                Enemy == null ||
                Enemy.IsDead)
            {
                return CombatActionResult.InvalidState;
            }

            if (player == null ||
                !ReferenceEquals(player.Stats, Player))
            {
                return CombatActionResult.InvalidPlayer;
            }

            if (item == null || !item.IsValid())
            {
                return CombatActionResult.InvalidItem;
            }

            if (!item.CanUseInCombat ||
                item.ConsumableType != ConsumableType.Recovery)
            {
                return CombatActionResult.ItemNotAllowed;
            }

            bool found = false;

            for (int i = player.Inventory.Slots.Count - 1;
                 i >= 0;
                 i--)
            {
                InventorySlot slot = player.Inventory.Slots[i];

                if (!string.Equals(
                        slot.ItemId,
                        item.ItemId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                if (!ReferenceEquals(slot.Data, item))
                {
                    return CombatActionResult.InvalidItem;
                }

                found = slot.Quantity > 0;
                break;
            }

            if (!found)
            {
                return CombatActionResult.ItemNotFound;
            }

            bool canRecoverHP =
                item.HPRecoveryPercent > 0 &&
                Player.CurrentHP < Player.MaxHP;

            bool canRecoverMP =
                item.MPRecoveryPercent > 0 &&
                Player.CurrentMP < Player.MaxMP;

            if (!canRecoverHP && !canRecoverMP)
            {
                return CombatActionResult.NoRecoveryNeeded;
            }

            return CombatActionResult.Success;
        }

        // [NEW] Dự báo lượng hồi thực tế mà không thay đổi dữ liệu.
        public CombatActionResult GetItemRecoveryPreview(
            PlayerRuntime player,
            ConsumableDataSO item,
            out int hpRecovery,
            out int mpRecovery)
        {
            hpRecovery = 0;
            mpRecovery = 0;

            CombatActionResult result = CanUseItem(player, item);

            if (result != CombatActionResult.Success)
            {
                return result;
            }

            int hpAmount = CalculateRecovery(
                Player.MaxHP,
                item.HPRecoveryPercent
            );

            int mpAmount = CalculateRecovery(
                Player.MaxMP,
                item.MPRecoveryPercent
            );

            hpRecovery = Math.Min(
                hpAmount,
                Player.MaxHP - Player.CurrentHP
            );

            mpRecovery = Math.Min(
                mpAmount,
                Player.MaxMP - Player.CurrentMP
            );

            return CombatActionResult.Success;
        }

        // [MODIFIED] Dùng chung công thức với dự báo giao diện.
        public CombatActionResult TryUseItem(
            PlayerRuntime player,
            ConsumableDataSO item)
        {
            CombatActionResult validation =
                GetItemRecoveryPreview(
                    player,
                    item,
                    out int hpAmount,
                    out int mpAmount
                );

            if (validation != CombatActionResult.Success)
            {
                return validation;
            }

            isExecutingAction = true;

            try
            {
                InventoryResult result =
                    player.Inventory.TryRemoveItem(
                        item.ItemId,
                        1
                    );

                if (result != InventoryResult.Success)
                {
                    return CombatActionResult.ItemConsumptionFailed;
                }

                ResetActionResults();

                LastUsedItem = item;

                LastHPRecovered = Player.Heal(hpAmount);

                LastMPRecovered = Player.RestoreMP(mpAmount);

                ChangeState(CombatState.EnemyTurn);

                return CombatActionResult.Success;
            }
            finally
            {
                isExecutingAction = false;
            }
        }

        // Tính hồi phục theo phần trăm chỉ số tối đa.
        private static int CalculateRecovery(
            int maximum,
            int percent)
        {
            if (maximum <= 0 || percent <= 0)
            {
                return 0;
            }

            long amount =
                ((long)maximum * percent + 50L) / 100L;

            return (int)Math.Max(1L, amount);
        }

        private void PerformNormalAttack()
        {
            DealPlayerDamage(
                combatConfig.NormalAttackMultiplier
            );

            LastMPRecovered = Player.RestoreMP(
                combatConfig.NormalAttackMPRecovery
            );
        }

        private void PerformSkill()
        {
            Player.TrySpendMP(
                combatConfig.SkillMPCost
            );

            DealPlayerDamage(
                combatConfig.SkillDamageMultiplier
            );
        }

        private void PerformGuard()
        {
            IsPlayerGuarding = true;
        }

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

        // Xử lý lượt Enemy.
        public bool ResolveEnemyTurn()
        {
            if (isExecutingAction ||
                State != CombatState.EnemyTurn)
            {
                return false;
            }

            isExecutingAction = true;

            try
            {
                if (Enemy.IsDead)
                {
                    EndCombat(CombatState.Victory);
                    return false;
                }

                if (Behavior.IsAttacking)
                {
                    PerformEnemyAttack();
                }

                IsPlayerGuarding = false;

                if (Player.IsDead)
                {
                    EndCombat(CombatState.Defeat);
                    return true;
                }

                Behavior.AdvanceAction();

                TurnCount++;

                ChangeState(CombatState.PlayerTurn);

                OnTurnStarted?.Invoke(TurnCount);

                return true;
            }
            finally
            {
                isExecutingAction = false;
            }
        }

        private void PerformEnemyAttack()
        {
            int originalDamage =
                Behavior.CalculateIntentDamage(
                    Enemy,
                    Player
                );

            int finalDamage = GetEnemyIntentDamage();

            LastEnemyDamage = Player.TakeDamage(finalDamage);

            if (IsPlayerGuarding &&
                !Player.IsDead &&
                finalDamage < originalDamage)
            {
                LastMPRecovered = Player.RestoreMP(
                    combatConfig.GuardMPRecovery
                );
            }
        }

        private void EndCombat(CombatState result)
        {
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

        private void RecoverVictoryMP()
        {
            int recovery = combatConfig
                .CalculateVictoryMPRecovery(Player.MaxMP);

            VictoryMPRecovered = Player.RestoreMP(recovery);
        }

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