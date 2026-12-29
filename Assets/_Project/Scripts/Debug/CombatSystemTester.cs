using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.Testing
{
    public class CombatSystemTester : MonoBehaviour
    {
        [Header("Dữ liệu kiểm thử")]

        [SerializeField]
        private CharacterDataSO playerData;

        [SerializeField]
        private EnemyDataSO wolfData;

        [SerializeField]
        private EnemyDataSO stoneData;

        [SerializeField]
        private CombatConfigSO combatConfig;

        private int totalTests;
        private int passedTests;

        // ==============================
        // KHỞI CHẠY KIỂM THỬ
        // ==============================

        [ContextMenu("01 - Run All Combat Tests")]
        private void RunAllTests()
        {
            if (!ValidateData())
            {
                return;
            }

            totalTests = 0;
            passedTests = 0;

            Debug.Log("===== COMBAT SYSTEM TEST START =====");

            TestStartCombat();
            TestNormalAttack();
            TestSkill();
            TestGuard();
            TestEnemyGuardAndCharge();
            TestVictory();
            TestDefeat();
            TestEscape();
            TestInvalidActions();
            TestPlayerPersistence();

            PrintResult();
        }

        // Kiểm tra dữ liệu trước khi chạy bộ test.
        private bool ValidateData()
        {
            if (playerData == null ||
                wolfData == null ||
                stoneData == null ||
                combatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán đầy đủ dữ liệu trong Inspector.",
                    this
                );

                return false;
            }

            if (!wolfData.HasValidPattern() ||
                !stoneData.HasValidPattern())
            {
                Debug.LogError(
                    "Action Pattern của Enemy không hợp lệ.",
                    this
                );

                return false;
            }

            // Kiểm tra cấu hình Huyết Lang.
            if (wolfData.ActionCount != 3 ||
                wolfData.GetAction(0).ActionType !=
                    EnemyActionType.NormalAttack ||
                wolfData.GetAction(1).ActionType !=
                    EnemyActionType.NormalAttack ||
                wolfData.GetAction(2).ActionType !=
                    EnemyActionType.HeavyAttack)
            {
                Debug.LogError(
                    "Wolf Data không đúng cấu hình Huyết Lang.",
                    this
                );

                return false;
            }

            // Kiểm tra cấu hình Thạch Yêu.
            if (stoneData.ActionCount != 4 ||
                stoneData.GetAction(0).ActionType !=
                    EnemyActionType.Guard ||
                stoneData.GetAction(1).ActionType !=
                    EnemyActionType.NormalAttack ||
                stoneData.GetAction(2).ActionType !=
                    EnemyActionType.Charge ||
                stoneData.GetAction(3).ActionType !=
                    EnemyActionType.HeavyAttack)
            {
                Debug.LogError(
                    "Stone Data không đúng cấu hình Thạch Yêu.",
                    this
                );

                return false;
            }

            return true;
        }

        // Tạo trận đấu độc lập cho từng nhóm test.
        private CombatSystem CreateCombat(
            EnemyDataSO enemyData,
            bool canEscape = true)
        {
            CharacterStats player =
                new CharacterStats(playerData);

            CombatSystem combat =
                new CombatSystem(combatConfig);

            combat.StartCombat(
                player,
                enemyData,
                canEscape
            );

            return combat;
        }

        // ==============================
        // 01 - KHỞI TẠO TRẬN ĐẤU
        // ==============================

        private void TestStartCombat()
        {
            CombatSystem combat = CreateCombat(wolfData);

            Check(
                "Start - Player Turn",
                combat.State == CombatState.PlayerTurn
            );

            Check(
                "Start - Turn Count",
                combat.TurnCount == 1
            );

            Check(
                "Start - Player HP",
                combat.Player.CurrentHP == 100
            );

            Check(
                "Start - Player MP",
                combat.Player.CurrentMP == 50
            );

            Check(
                "Start - Enemy HP",
                combat.Enemy.CurrentHP == 45
            );

            Check(
                "Start - Combat Active",
                combat.IsCombatActive
            );
        }

        // ==============================
        // 02 - TẤN CÔNG THƯỜNG
        // ==============================

        private void TestNormalAttack()
        {
            CombatSystem combat = CreateCombat(wolfData);

            // Tiêu hao trước 20 MP để kiểm tra hồi MP.
            combat.Player.TrySpendMP(20);

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.NormalAttack
                );

            Check(
                "Normal Attack - Success",
                result == CombatActionResult.Success
            );

            Check(
                "Normal Attack - Damage",
                combat.LastPlayerDamage == 14
            );

            Check(
                "Normal Attack - Enemy HP",
                combat.Enemy.CurrentHP == 31
            );

            Check(
                "Normal Attack - Recover MP",
                combat.Player.CurrentMP == 35
            );

            Check(
                "Normal Attack - Enemy Turn",
                combat.State == CombatState.EnemyTurn
            );

            combat.ResolveEnemyTurn();

            Check(
                "Enemy Attack - Player HP",
                combat.Player.CurrentHP == 89
            );

            Check(
                "Enemy Attack - Next Turn",
                combat.TurnCount == 2 &&
                combat.State == CombatState.PlayerTurn
            );
        }

        // ==============================
        // 03 - VÕ CÔNG
        // ==============================

        private void TestSkill()
        {
            CombatSystem combat = CreateCombat(wolfData);

            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            Check(
                "Skill - Damage",
                combat.LastPlayerDamage == 29
            );

            Check(
                "Skill - MP Cost",
                combat.Player.CurrentMP == 30
            );

            Check(
                "Skill - Enemy HP",
                combat.Enemy.CurrentHP == 16
            );

            // Tạo trận mới với MP không đủ.
            combat = CreateCombat(wolfData);

            combat.Player.TrySpendMP(40);

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.Skill
                );

            Check(
                "Skill - Not Enough MP",
                result == CombatActionResult.NotEnoughMP
            );

            Check(
                "Skill - No MP Lost",
                combat.Player.CurrentMP == 10
            );

            Check(
                "Skill - No Turn Lost",
                combat.State == CombatState.PlayerTurn &&
                combat.TurnCount == 1
            );

            Check(
                "Skill - No Invalid Damage",
                combat.Enemy.CurrentHP == 45
            );
        }

        // ==============================
        // 04 - PHÒNG THỦ
        // ==============================

        private void TestGuard()
        {
            CombatSystem combat = CreateCombat(wolfData);

            combat.Player.TrySpendMP(20);

            Check(
                "Intent - Normal Damage",
                combat.GetEnemyIntentDamage() == 11
            );

            Check(
                "Intent - Guard Preview",
                combat.GetEnemyIntentDamage(true) == 3
            );

            combat.TryPerformPlayerAction(
                PlayerActionType.Guard
            );

            Check(
                "Guard - Activated",
                combat.IsPlayerGuarding
            );

            combat.ResolveEnemyTurn();

            Check(
                "Guard - Reduced Damage",
                combat.LastEnemyDamage == 3
            );

            Check(
                "Guard - Player HP",
                combat.Player.CurrentHP == 97
            );

            Check(
                "Guard - Recover MP",
                combat.Player.CurrentMP == 40
            );

            Check(
                "Guard - Reset After Turn",
                !combat.IsPlayerGuarding
            );
        }

        // ==============================
        // 05 - ENEMY GUARD VÀ CHARGE
        // ==============================

        private void TestEnemyGuardAndCharge()
        {
            CombatSystem combat = CreateCombat(stoneData);

            Check(
                "Stone - Guard Intent",
                combat.Behavior.IsGuarding
            );

            Check(
                "Stone - Guard No Damage",
                combat.GetEnemyIntentDamage() == 0
            );

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            Check(
                "Stone - Reduced Player Damage",
                combat.LastPlayerDamage == 5
            );

            combat.ResolveEnemyTurn();

            Check(
                "Stone - No Counter Attack",
                combat.Player.CurrentHP == 100
            );

            // Lượt 2: Thạch Yêu tấn công thường.
            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            combat.ResolveEnemyTurn();

            // Lượt 3: Thạch Yêu tích lực.
            Check(
                "Stone - Charge Intent",
                combat.Behavior.IsCharging
            );

            combat.Player.TrySpendMP(20);

            int hpBefore = combat.Player.CurrentHP;
            int mpBefore = combat.Player.CurrentMP;

            combat.TryPerformPlayerAction(
                PlayerActionType.Guard
            );

            combat.ResolveEnemyTurn();

            Check(
                "Charge - No Damage",
                combat.Player.CurrentHP == hpBefore
            );

            Check(
                "Charge - No Free Guard MP",
                combat.Player.CurrentMP == mpBefore
            );

            Check(
                "Charge - Next Heavy Attack",
                combat.Behavior.CurrentActionType ==
                EnemyActionType.HeavyAttack
            );

            Check(
                "Stone - Heavy Damage",
                combat.GetEnemyIntentDamage() == 34
            );
        }

        // ==============================
        // 06 - CHIẾN THẮNG
        // ==============================

        private void TestVictory()
        {
            CombatSystem combat = CreateCombat(wolfData);

            // Lượt 1.
            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            combat.ResolveEnemyTurn();

            // Lượt 2: Kết liễu Enemy.
            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            Check(
                "Victory - State",
                combat.State == CombatState.Victory
            );

            Check(
                "Victory - Enemy Dead",
                combat.Enemy.IsDead
            );

            Check(
                "Victory - Preserve HP",
                combat.Player.CurrentHP == 89
            );

            Check(
                "Victory - Recover 30 Percent MP",
                combat.VictoryMPRecovered == 15
            );

            Check(
                "Victory - Final MP",
                combat.Player.CurrentMP == 25
            );

            Check(
                "Victory - Combat Finished",
                combat.IsCombatFinished &&
                !combat.IsCombatActive
            );

            Check(
                "Victory - No Enemy Counter Attack",
                !combat.ResolveEnemyTurn()
            );

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            Check(
                "Victory - No Duplicate Recovery",
                combat.Player.CurrentMP == 25
            );
        }

        // ==============================
        // 07 - THẤT BẠI
        // ==============================

        private void TestDefeat()
        {
            CombatSystem combat = CreateCombat(wolfData);

            // Đưa Player về 5 HP.
            combat.Player.TakeDamage(95);

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            combat.ResolveEnemyTurn();

            Check(
                "Defeat - State",
                combat.State == CombatState.Defeat
            );

            Check(
                "Defeat - Player Dead",
                combat.Player.IsDead
            );

            Check(
                "Defeat - HP Equals Zero",
                combat.Player.CurrentHP == 0
            );

            Check(
                "Defeat - No Victory Reward",
                combat.VictoryMPRecovered == 0
            );

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.Skill
                );

            Check(
                "Defeat - Cannot Act",
                result == CombatActionResult.InvalidState
            );

            Check(
                "Defeat - Cannot Start New Combat",
                !combat.StartCombat(combat.Player, wolfData)
            );
        }

        // ==============================
        // 08 - RÚT LUI
        // ==============================

        private void TestEscape()
        {
            CombatSystem combat = CreateCombat(wolfData);

            combat.Player.TakeDamage(20);
            combat.Player.TrySpendMP(15);

            combat.TryPerformPlayerAction(
                PlayerActionType.Escape
            );

            Check(
                "Escape - State",
                combat.State == CombatState.Escaped
            );

            Check(
                "Escape - Preserve HP",
                combat.Player.CurrentHP == 80
            );

            Check(
                "Escape - Preserve MP",
                combat.Player.CurrentMP == 35
            );

            Check(
                "Escape - No Victory Reward",
                combat.VictoryMPRecovered == 0
            );

            // Giả lập trận Boss không được rút lui.
            combat = CreateCombat(wolfData, false);

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.Escape
                );

            Check(
                "Escape - Boss Restriction",
                result == CombatActionResult.EscapeNotAllowed
            );

            Check(
                "Escape - No Turn Lost",
                combat.State == CombatState.PlayerTurn
            );
        }

        // ==============================
        // 09 - HÀNH ĐỘNG KHÔNG HỢP LỆ
        // ==============================

        private void TestInvalidActions()
        {
            CombatSystem combat =
                new CombatSystem(combatConfig);

            CombatActionResult result =
                combat.TryPerformPlayerAction(
                    PlayerActionType.NormalAttack
                );

            Check(
                "Invalid - Combat Not Started",
                result == CombatActionResult.InvalidState
            );

            combat = CreateCombat(wolfData);

            Check(
                "Invalid - Start Combat Twice",
                !combat.StartCombat(combat.Player, wolfData)
            );

            Check(
                "Invalid - Enemy Before Player",
                !combat.ResolveEnemyTurn()
            );

            result = combat.TryPerformPlayerAction(
                (PlayerActionType)999
            );

            Check(
                "Invalid - Unknown Action",
                result == CombatActionResult.InvalidAction
            );

            combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            result = combat.TryPerformPlayerAction(
                PlayerActionType.NormalAttack
            );

            Check(
                "Invalid - Double Attack",
                result == CombatActionResult.InvalidState
            );

            Check(
                "Invalid - No Duplicate Damage",
                combat.Enemy.CurrentHP == 31
            );
        }

        // ==============================
        // 10 - GIỮ DỮ LIỆU GIỮA CÁC TRẬN
        // ==============================

        private void TestPlayerPersistence()
        {
            CharacterStats player =
                new CharacterStats(playerData);

            CombatSystem combat =
                new CombatSystem(combatConfig);

            combat.StartCombat(player, wolfData);

            // Chiến thắng Huyết Lang.
            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            combat.ResolveEnemyTurn();

            combat.TryPerformPlayerAction(
                PlayerActionType.Skill
            );

            // Bắt đầu trận mới với Thạch Yêu.
            bool success = combat.StartCombat(
                player,
                stoneData
            );

            Check(
                "Persistence - Start New Combat",
                success
            );

            Check(
                "Persistence - Same Player Instance",
                ReferenceEquals(player, combat.Player)
            );

            Check(
                "Persistence - Preserve HP",
                combat.Player.CurrentHP == 89
            );

            Check(
                "Persistence - Preserve MP",
                combat.Player.CurrentMP == 25
            );

            Check(
                "Persistence - New Enemy HP",
                combat.Enemy.CurrentHP == 65
            );

            Check(
                "Persistence - Reset Turn Count",
                combat.TurnCount == 1
            );

            Check(
                "Persistence - Reset Victory Recovery",
                combat.VictoryMPRecovered == 0
            );
        }

        // ==============================
        // HIỂN THỊ KẾT QUẢ
        // ==============================

        private void Check(string testName, bool condition)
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
                    $"[FAIL] {testName}",
                    this
                );
            }
        }

        private void PrintResult()
        {
            Debug.Log("===== COMBAT SYSTEM TEST END =====");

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
                    $"/{totalTests} TESTS",
                    this
                );
            }
        }
    }
}