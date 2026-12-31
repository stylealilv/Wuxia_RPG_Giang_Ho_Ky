// [MODIFIED] EnemyDataSO.cs

using UnityEngine;
using GiangHoKy.Combat;

namespace GiangHoKy.Character
{
    [CreateAssetMenu(
        fileName = "NewEnemyData",
        menuName = "Giang Ho Ky/Character/Enemy Data")]
    public class EnemyDataSO : CharacterDataSO
    {
        [Header("Hành vi chiến đấu")]

        [SerializeField]
        private EnemyActionData[] actionPattern =
        {
            new EnemyActionData()
        };

        [Header("Phần thưởng")]

        // [NEW] Ngân lượng cố định.
        [SerializeField, Min(0)]
        private int silverReward;

        [SerializeField, Min(0)]
        private int orbReward = 15;

        // [NEW] Danh sách vật phẩm có thể rơi.
        [SerializeField]
        private EnemyLootEntry[] lootTable =
            new EnemyLootEntry[0];

        public int ActionCount =>
            actionPattern != null ? actionPattern.Length : 0;

        // [NEW] Số Ngân lượng nhận được khi thắng.
        public int SilverReward => Mathf.Max(0, silverReward);

        public int OrbReward => Mathf.Max(0, orbReward);

        // [NEW] Số dòng trong bảng vật phẩm rơi.
        public int LootCount =>
            lootTable != null ? lootTable.Length : 0;

        // Lấy hành động theo vị trí.
        public EnemyActionData GetAction(int index)
        {
            if (index < 0 || index >= ActionCount)
            {
                return null;
            }

            return actionPattern[index];
        }

        // [NEW] Lấy cấu hình vật phẩm rơi.
        public EnemyLootEntry GetLoot(int index)
        {
            if (index < 0 || index >= LootCount)
            {
                return null;
            }

            return lootTable[index];
        }

        // [NEW] Kiểm tra toàn bộ cấu hình phần thưởng.
        public bool HasValidRewards()
        {
            if (silverReward < 0 || orbReward < 0)
            {
                return false;
            }

            for (int i = 0; i < LootCount; i++)
            {
                EnemyLootEntry entry = lootTable[i];

                if (entry == null || !entry.IsValid())
                {
                    return false;
                }
            }

            return true;
        }

        // Kiểm tra chuỗi hành động.
        public bool HasValidPattern()
        {
            if (ActionCount == 0)
            {
                return false;
            }

            bool hasAttack = false;

            for (int i = 0; i < ActionCount; i++)
            {
                EnemyActionData action = actionPattern[i];

                if (action == null)
                {
                    return false;
                }

                if (action.IsAttack)
                {
                    if (action.DamageMultiplier <= 0f)
                    {
                        return false;
                    }

                    hasAttack = true;
                }

                if (action.ActionType == EnemyActionType.Charge)
                {
                    int nextIndex = (i + 1) % ActionCount;

                    EnemyActionData nextAction =
                        actionPattern[nextIndex];

                    if (nextAction == null ||
                        nextAction.ActionType !=
                        EnemyActionType.HeavyAttack)
                    {
                        return false;
                    }
                }
            }

            return hasAttack;
        }

        // [MODIFIED] Kiểm tra hành vi và phần thưởng.
        [ContextMenu("Validate Enemy Data")]
        private void ValidateEnemyData()
        {
            if (!HasValidPattern())
            {
                Debug.LogError(
                    $"[FAIL] {CharacterName}: " +
                    "Action Pattern không hợp lệ.",
                    this
                );

                return;
            }

            if (!HasValidRewards())
            {
                Debug.LogError(
                    $"[FAIL] {CharacterName}: " +
                    "Cấu hình phần thưởng không hợp lệ.",
                    this
                );

                return;
            }

            Debug.Log(
                $"[PASS] {CharacterName} | " +
                $"Actions: {ActionCount} | " +
                $"Silver: {SilverReward} | " +
                $"Orb: {OrbReward} | " +
                $"Loot: {LootCount}",
                this
            );
        }
    }
}