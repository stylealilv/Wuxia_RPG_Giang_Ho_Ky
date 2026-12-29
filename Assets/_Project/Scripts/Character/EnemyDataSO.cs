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

        [SerializeField, Min(0)]
        private int orbReward = 15;

        // Số hành động trong chuỗi hành vi.
        public int ActionCount =>
            actionPattern != null ? actionPattern.Length : 0;

        // Số Orb nhận được khi chiến thắng.
        public int OrbReward => Mathf.Max(0, orbReward);

        // Lấy hành động theo vị trí trong danh sách.
        public EnemyActionData GetAction(int index)
        {
            if (index < 0 || index >= ActionCount)
            {
                return null;
            }

            return actionPattern[index];
        }

        // Kiểm tra chuỗi hành động có hợp lệ hay không.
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

                // Đòn tấn công phải có hệ số sát thương dương.
                if (action.IsAttack)
                {
                    if (action.DamageMultiplier <= 0f)
                    {
                        return false;
                    }

                    hasAttack = true;
                }

                // Sau tích lực phải là trọng kích.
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

            // Enemy phải có ít nhất một đòn tấn công.
            return hasAttack;
        }

        // Kiểm tra dữ liệu trực tiếp từ Inspector.
        [ContextMenu("Validate Enemy Data")]
        private void ValidateEnemyData()
        {
            if (HasValidPattern())
            {
                Debug.Log(
                    $"[PASS] {CharacterName} | " +
                    $"Actions: {ActionCount} | " +
                    $"Orb Reward: {OrbReward}",
                    this
                );
            }
            else
            {
                Debug.LogError(
                    $"[FAIL] {CharacterName}: " +
                    "Action Pattern không hợp lệ. " +
                    "Kiểm tra danh sách hành động, " +
                    "hệ số sát thương và thứ tự Charge.",
                    this
                );
            }
        }
    }
}