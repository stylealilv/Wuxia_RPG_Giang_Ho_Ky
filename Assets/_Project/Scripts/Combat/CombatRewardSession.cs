// [NEW] CombatRewardSession.cs

using System;
using System.Collections.Generic;
using GiangHoKy.Character;
using GiangHoKy.Items;

namespace GiangHoKy.Combat
{
    // Quản lý phần thưởng theo từng trận chiến.
    public sealed class CombatRewardSession : IDisposable
    {
        private readonly CombatSystem combat;
        private readonly Random random;

        private EnemyDataSO enemyData;
        private CharacterStats currentEnemy;
        private PlayerRuntime currentPlayer;

        private bool isDisposed;

        public CombatReward CurrentReward { get; private set; }

        public bool HasPendingReward =>
            CurrentReward != null &&
            !CurrentReward.IsClaimed;

        // Khởi tạo và đăng ký kết quả trận đấu.
        public CombatRewardSession(
            CombatSystem combat,
            Random random = null)
        {
            this.combat = combat ??
                throw new ArgumentNullException(nameof(combat));

            this.random = random ?? new Random();

            combat.OnStateChanged += HandleStateChanged;
        }

        // Bắt đầu trận mới sau khi xác thực phần thưởng.
        public bool StartCombat(
            PlayerRuntime player,
            EnemyDataSO enemy,
            bool canEscape = true)
        {
            if (isDisposed ||
                HasPendingReward ||
                combat.IsCombatActive ||
                player == null ||
                player.Stats.IsDead ||
                enemy == null ||
                !enemy.HasValidPattern() ||
                !enemy.HasValidRewards())
            {
                return false;
            }

            // Giữ dữ liệu cũ nếu CombatSystem từ chối bắt đầu.
            EnemyDataSO previousData = enemyData;
            CharacterStats previousEnemy = currentEnemy;
            PlayerRuntime previousPlayer = currentPlayer;
            CombatReward previousReward = CurrentReward;

            enemyData = enemy;
            currentPlayer = player;
            currentEnemy = null;
            CurrentReward = null;

            if (!combat.StartCombat(
                    player.Stats,
                    enemy,
                    canEscape))
            {
                enemyData = previousData;
                currentEnemy = previousEnemy;
                currentPlayer = previousPlayer;
                CurrentReward = previousReward;

                return false;
            }

            currentEnemy = combat.Enemy;

            return true;
        }

        // Chỉ tạo thưởng cho trận thắng đang được quản lý.
        private void HandleStateChanged(CombatState state)
        {
            if (isDisposed ||
                enemyData == null ||
                currentPlayer == null)
            {
                return;
            }

            // Ghi nhận Enemy mới ngay khi trận bắt đầu.
            if (state == CombatState.PlayerTurn &&
                currentEnemy == null)
            {
                currentEnemy = combat.Enemy;
            }

            if (state != CombatState.Victory ||
                CurrentReward != null ||
                !ReferenceEquals(currentEnemy, combat.Enemy) ||
                !ReferenceEquals(currentPlayer.Stats, combat.Player))
            {
                return;
            }

            CurrentReward = GenerateReward();
        }

        // Random độc lập từng dòng, chỉ chạy một lần mỗi trận.
        private CombatReward GenerateReward()
        {
            var items =
                new List<(ItemDataSO Data, int Quantity)>();

            var equipment =
                new List<EquipmentInstance>();

            for (int i = 0; i < enemyData.LootCount; i++)
            {
                EnemyLootEntry entry = enemyData.GetLoot(i);

                // Không tiêu thụ RNG với tỷ lệ chắc chắn.
                if (entry.DropChance == 0)
                {
                    continue;
                }

                if (entry.DropChance < 100 &&
                    random.Next(0, 100) >= entry.DropChance)
                {
                    continue;
                }

                if (entry.Item is EquipmentDataSO equipmentData)
                {
                    if (!EquipmentInstance.TryCreate(
                            equipmentData,
                            out EquipmentInstance instance))
                    {
                        throw new InvalidOperationException(
                            "Không thể tạo trang bị từ loot hợp lệ."
                        );
                    }

                    equipment.Add(instance);

                    continue;
                }

                int quantity = entry.MinQuantity;

                if (entry.MinQuantity != entry.MaxQuantity)
                {
                    quantity = random.Next(
                        entry.MinQuantity,
                        entry.MaxQuantity + 1
                    );
                }

                items.Add((entry.Item, quantity));
            }

            return new CombatReward(
                enemyData.SilverReward,
                enemyData.OrbReward,
                items,
                equipment
            );
        }

        // Nhận lại đúng gói thưởng đã được tạo.
        public RewardClaimResult TryClaim()
        {
            if (isDisposed ||
                CurrentReward == null ||
                currentPlayer == null)
            {
                return RewardClaimResult.InvalidReward;
            }

            return CurrentReward.TryClaim(currentPlayer);
        }

        // Hủy đăng ký khi kết thúc vòng đời session.
        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            combat.OnStateChanged -= HandleStateChanged;
            isDisposed = true;
        }
    }
}