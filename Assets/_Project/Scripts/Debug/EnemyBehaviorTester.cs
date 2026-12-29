using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.Testing
{
    public class EnemyBehaviorTester : MonoBehaviour
    {
        [Header("Dữ liệu kiểm thử")]

        [SerializeField]
        private CharacterDataSO playerData;

        [SerializeField]
        private EnemyDataSO enemyData;

        [SerializeField]
        private CombatConfigSO combatConfig;

        private int totalTests;
        private int passedTests;

        // ==============================
        // KHỞI CHẠY KIỂM THỬ
        // ==============================

        [ContextMenu("01 - Run Enemy Behavior Tests")]
        private void RunTests()
        {
            if (!ValidateData())
            {
                return;
            }

            totalTests = 0;
            passedTests = 0;

            Debug.Log("===== ENEMY BEHAVIOR TEST START =====");

            TestActionPattern();
            TestIntentDamage();
            TestResetPattern();
            TestIndependentEnemies();
            TestIntentReadOnly();
            TestDeadEnemy();

            PrintResult();
        }

        // Kiểm tra dữ liệu được gán trong Inspector.
        private bool ValidateData()
        {
            if (playerData == null ||
                enemyData == null ||
                combatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán đầy đủ dữ liệu kiểm thử.",
                    this
                );

                return false;
            }

            if (!enemyData.HasValidPattern())
            {
                Debug.LogError(
                    "Enemy Action Pattern không hợp lệ.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // TEST ACTION PATTERN
        // ==============================

        private void TestActionPattern()
        {
            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            // Test 01: Khởi tạo tại index 0.
            CheckResult(
                "Initial Action Index",
                behavior.CurrentActionIndex == 0
            );

            // Test 02: Lượt đầu tiên.
            CheckResult(
                "Turn 1 - Normal Attack",
                behavior.CurrentActionType ==
                EnemyActionType.NormalAttack
            );

            behavior.AdvanceAction();

            // Test 03: Lượt thứ hai.
            CheckResult(
                "Turn 2 - Normal Attack",
                behavior.CurrentActionType ==
                EnemyActionType.NormalAttack
            );

            behavior.AdvanceAction();

            // Test 04: Lượt thứ ba.
            CheckResult(
                "Turn 3 - Heavy Attack",
                behavior.CurrentActionType ==
                EnemyActionType.HeavyAttack
            );

            behavior.AdvanceAction();

            // Test 05: Quay về hành động đầu tiên.
            CheckResult(
                "Pattern Loop",
                behavior.CurrentActionIndex == 0 &&
                behavior.CurrentActionType ==
                EnemyActionType.NormalAttack
            );
        }

        // ==============================
        // TEST DỰ BÁO SÁT THƯƠNG
        // ==============================

        private void TestIntentDamage()
        {
            CharacterStats player =
                new CharacterStats(playerData);

            CharacterStats enemy =
                new CharacterStats(enemyData);

            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            int normalDamage =
                behavior.CalculateIntentDamage(enemy, player);

            // Test 06: Sát thương đánh thường.
            CheckResult(
                "Normal Attack Damage = 11",
                normalDamage == 11
            );

            int guardedNormalDamage =
                behavior.CalculateIntentDamage(
                    enemy,
                    player,
                    combatConfig.GuardDamageReduction
                );

            // Test 07: Phòng thủ trước đòn thường.
            CheckResult(
                "Guard Normal Damage = 3",
                guardedNormalDamage == 3
            );

            // Chuyển tới lượt trọng kích.
            behavior.AdvanceAction();
            behavior.AdvanceAction();

            int heavyDamage =
                behavior.CalculateIntentDamage(enemy, player);

            // Test 08: Sát thương trọng kích.
            CheckResult(
                "Heavy Attack Damage = 22",
                heavyDamage == 22
            );

            int guardedHeavyDamage =
                behavior.CalculateIntentDamage(
                    enemy,
                    player,
                    combatConfig.GuardDamageReduction
                );

            // Test 09: Phòng thủ trước trọng kích.
            CheckResult(
                "Guard Heavy Damage = 7",
                guardedHeavyDamage == 7
            );
        }

        // ==============================
        // TEST RESET PATTERN
        // ==============================

        private void TestResetPattern()
        {
            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            behavior.AdvanceAction();
            behavior.AdvanceAction();

            behavior.ResetPattern();

            // Test 10: Đưa hành vi về trạng thái ban đầu.
            CheckResult(
                "Reset Pattern",
                behavior.CurrentActionIndex == 0
            );
        }

        // ==============================
        // TEST NHIỀU ENEMY
        // ==============================

        private void TestIndependentEnemies()
        {
            EnemyBehavior enemyA =
                new EnemyBehavior(enemyData, combatConfig);

            EnemyBehavior enemyB =
                new EnemyBehavior(enemyData, combatConfig);

            enemyA.AdvanceAction();
            enemyA.AdvanceAction();

            // Test 11: Hai Enemy không ảnh hưởng lẫn nhau.
            CheckResult(
                "Independent Enemy Instances",
                enemyA.CurrentActionIndex == 2 &&
                enemyB.CurrentActionIndex == 0
            );
        }

        // ==============================
        // TEST ĐỌC ENEMY INTENT
        // ==============================

        private void TestIntentReadOnly()
        {
            CharacterStats player =
                new CharacterStats(playerData);

            CharacterStats enemy =
                new CharacterStats(enemyData);

            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            int initialHP = player.CurrentHP;
            int initialIndex = behavior.CurrentActionIndex;

            // Giả lập UI đọc Intent nhiều lần.
            for (int i = 0; i < 10; i++)
            {
                behavior.CalculateIntentDamage(enemy, player);
            }

            // Test 12: Đọc Intent không thay đổi HP.
            CheckResult(
                "Intent Does Not Change HP",
                player.CurrentHP == initialHP
            );

            // Test 13: Đọc Intent không thay đổi lượt.
            CheckResult(
                "Intent Does Not Advance Action",
                behavior.CurrentActionIndex == initialIndex
            );
        }

        // ==============================
        // TEST ENEMY TỬ TRẬN
        // ==============================

        private void TestDeadEnemy()
        {
            CharacterStats player =
                new CharacterStats(playerData);

            CharacterStats enemy =
                new CharacterStats(enemyData);

            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            enemy.TakeDamage(enemy.MaxHP);

            int damage =
                behavior.CalculateIntentDamage(enemy, player);

            // Test 14: Enemy đã chết không gây sát thương.
            CheckResult(
                "Dead Enemy Damage = 0",
                damage == 0
            );
        }

        // ==============================
        // MÔ PHỎNG HÀNH VI
        // ==============================

        [ContextMenu("02 - Simulate 10 Turns")]
        private void SimulateTurns()
        {
            if (!ValidateData())
            {
                return;
            }

            CharacterStats player =
                new CharacterStats(playerData);

            CharacterStats enemy =
                new CharacterStats(enemyData);

            EnemyBehavior behavior =
                new EnemyBehavior(enemyData, combatConfig);

            Debug.Log(
                $"===== {enemy.CharacterName} | 10 TURNS ====="
            );

            for (int turn = 1; turn <= 10; turn++)
            {
                int damage =
                    behavior.CalculateIntentDamage(enemy, player);

                Debug.Log(
                    $"Turn {turn} | " +
                    $"Index: {behavior.CurrentActionIndex} | " +
                    $"Action: {behavior.CurrentActionType} | " +
                    $"Damage: {damage} | " +
                    $"Reduction: " +
                    $"{behavior.GetDamageReduction():P0}"
                );

                behavior.AdvanceAction();
            }
        }

        // ==============================
        // HIỂN THỊ KẾT QUẢ
        // ==============================

        private void CheckResult(
            string testName,
            bool condition)
        {
            totalTests++;

            if (condition)
            {
                passedTests++;

                Debug.Log(
                    $"<color=green>[PASS]</color> {testName}"
                );
            }
            else
            {
                Debug.LogError(
                    $"[FAIL] {testName}"
                );
            }
        }

        private void PrintResult()
        {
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
    }
}