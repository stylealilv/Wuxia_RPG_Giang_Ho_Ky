using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.Testing
{
    public class DamageCalculatorTester : MonoBehaviour
    {
        [Header("Dữ liệu kiểm thử")]

        [SerializeField]
        private CharacterDataSO playerData;

        [SerializeField]
        private CharacterDataSO enemyData;

        [SerializeField]
        private CombatConfigSO combatConfig;

        private int passedTests;
        private int totalTests;

        // Chạy toàn bộ trường hợp kiểm thử.
        [ContextMenu("Run Damage Tests")]
        private void RunDamageTests()
        {
            if (playerData == null ||
                enemyData == null ||
                combatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán đầy đủ dữ liệu kiểm thử.",
                    this
                );

                return;
            }

            passedTests = 0;
            totalTests = 0;

            Debug.Log("===== DAMAGE TEST START =====");

            TestCombatDamage();
            TestEdgeCases();

            if (passedTests == totalTests)
            {
                Debug.Log(
                    $"<color=green>PASS: " +
                    $"{passedTests}/{totalTests} TESTS</color>"
                );
            }
            else
            {
                Debug.LogError(
                    $"FAILED: {totalTests - passedTests}" +
                    $"/{totalTests} TESTS"
                );
            }
        }

        // Kiểm thử sát thương theo dữ liệu hiện tại.
        private void TestCombatDamage()
        {
            float k = combatConfig.DefenseConstant;

            // Test 01: Player đánh thường.
            CheckResult(
                "Player Normal Attack",
                14,
                DamageCalculator.CalculateDamage(
                    playerData.Attack,
                    enemyData.Defense,
                    combatConfig.NormalAttackMultiplier,
                    k
                )
            );

            // Test 02: Player sử dụng võ công.
            CheckResult(
                "Player Skill",
                29,
                DamageCalculator.CalculateDamage(
                    playerData.Attack,
                    enemyData.Defense,
                    combatConfig.SkillDamageMultiplier,
                    k
                )
            );

            // Test 03: Enemy đánh thường.
            CheckResult(
                "Enemy Normal Attack",
                11,
                DamageCalculator.CalculateDamage(
                    enemyData.Attack,
                    playerData.Defense,
                    1f,
                    k
                )
            );

            // Test 04: Enemy trọng kích.
            CheckResult(
                "Enemy Heavy Attack",
                22,
                DamageCalculator.CalculateDamage(
                    enemyData.Attack,
                    playerData.Defense,
                    2f,
                    k
                )
            );

            // Test 05: Player phòng thủ đòn thường.
            CheckResult(
                "Guard Normal Attack",
                3,
                DamageCalculator.CalculateDamage(
                    enemyData.Attack,
                    playerData.Defense,
                    1f,
                    k,
                    combatConfig.GuardDamageReduction
                )
            );

            // Test 06: Player phòng thủ trọng kích.
            CheckResult(
                "Guard Heavy Attack",
                7,
                DamageCalculator.CalculateDamage(
                    enemyData.Attack,
                    playerData.Defense,
                    2f,
                    k,
                    combatConfig.GuardDamageReduction
                )
            );
        }

        // Kiểm thử các trường hợp biên.
        private void TestEdgeCases()
        {
            // Test 07: Không có phòng ngự.
            CheckResult(
                "Zero Defense",
                100,
                DamageCalculator.CalculateDamage(
                    100, 0, 1f, 50f
                )
            );

            // Test 08: DEF bằng K.
            CheckResult(
                "Defense Equals Constant",
                50,
                DamageCalculator.CalculateDamage(
                    100, 50, 1f, 50f
                )
            );

            // Test 09: DEF cực cao.
            CheckResult(
                "Minimum Damage",
                1,
                DamageCalculator.CalculateDamage(
                    10, 99999, 1f, 50f
                )
            );

            // Test 10: ATK bằng 0.
            CheckResult(
                "Zero Attack",
                0,
                DamageCalculator.CalculateDamage(
                    0, 10, 1f, 50f
                )
            );

            // Test 11: Hệ số sát thương bằng 0.
            CheckResult(
                "Zero Multiplier",
                0,
                DamageCalculator.CalculateDamage(
                    100, 10, 0f, 50f
                )
            );

            // Test 12: Miễn nhiễm sát thương.
            CheckResult(
                "Full Damage Immunity",
                0,
                DamageCalculator.CalculateDamage(
                    100, 10, 1f, 50f, 1f
                )
            );

            // Test 13: DEF âm.
            CheckResult(
                "Negative Defense",
                100,
                DamageCalculator.CalculateDamage(
                    100, -10, 1f, 50f
                )
            );

            // Test 14: Hằng số phòng ngự bằng 0.
            CheckResult(
                "Zero Defense Constant",
                50,
                DamageCalculator.CalculateDamage(
                    100, 1, 1f, 0f
                )
            );
        }

        // So sánh kết quả thực tế với kết quả mong đợi.
        private void CheckResult(
            string testName,
            int expected,
            int actual)
        {
            totalTests++;

            if (expected == actual)
            {
                passedTests++;

                Debug.Log(
                    $"<color=green>[PASS]</color> " +
                    $"{testName} | Damage: {actual}"
                );
            }
            else
            {
                Debug.LogError(
                    $"[FAIL] {testName} | " +
                    $"Expected: {expected} | Actual: {actual}"
                );
            }
        }
    }
}