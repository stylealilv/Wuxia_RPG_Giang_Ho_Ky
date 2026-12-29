using UnityEngine;
using GiangHoKy.Character;
using GiangHoKy.Combat;

namespace GiangHoKy.Testing
{
    public class CharacterStatsTester : MonoBehaviour
    {
        [Header("Dữ liệu kiểm thử")]

        [SerializeField]
        private CharacterDataSO playerData;

        [SerializeField]
        private CharacterDataSO enemyData;

        [SerializeField]
        private CombatConfigSO combatConfig;

        private CharacterStats player;
        private CharacterStats enemy;

        private void Start()
        {
            InitializeTest();
        }

        // ==============================
        // KHỞI TẠO
        // ==============================

        [ContextMenu("01 - Khoi tao lai")]
        private void InitializeTest()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Hãy chạy Play Mode trước.");
                return;
            }

            if (playerData == null ||
                enemyData == null ||
                combatConfig == null)
            {
                Debug.LogError(
                    "Chưa gán đầy đủ dữ liệu trong Inspector.",
                    this
                );

                return;
            }

            UnsubscribeEvents();

            player = new CharacterStats(playerData);
            enemy = new CharacterStats(enemyData);

            SubscribeEvents();

            Debug.Log("===== KHỞI TẠO THÀNH CÔNG =====");

            PrintStats();
        }

        // Kiểm tra dữ liệu trước khi thực hiện test.
        private bool IsReady()
        {
            if (!Application.isPlaying ||
                player == null ||
                enemy == null ||
                combatConfig == null)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode và khởi tạo dữ liệu."
                );

                return false;
            }

            return true;
        }

        // ==============================
        // QUẢN LÝ EVENTS
        // ==============================

        private void SubscribeEvents()
        {
            player.OnHPChanged += HandleHPChanged;
            player.OnMPChanged += HandleMPChanged;
            player.OnDied += HandlePlayerDied;
        }

        private void UnsubscribeEvents()
        {
            if (player == null)
            {
                return;
            }

            player.OnHPChanged -= HandleHPChanged;
            player.OnMPChanged -= HandleMPChanged;
            player.OnDied -= HandlePlayerDied;
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        private void HandleHPChanged(int current, int max)
        {
            Debug.Log($"HP thay đổi: {current}/{max}");
        }

        private void HandleMPChanged(int current, int max)
        {
            Debug.Log($"MP thay đổi: {current}/{max}");
        }

        private void HandlePlayerDied()
        {
            Debug.Log("Nhân vật đã tử trận!");
        }

        // ==============================
        // KIỂM THỬ CHỈ SỐ
        // ==============================

        [ContextMenu("02 - Xem chi so")]
        private void PrintStats()
        {
            if (!IsReady())
            {
                return;
            }

            Debug.Log(
                $"PLAYER: {player.CharacterName}\n" +
                $"HP: {player.CurrentHP}/{player.MaxHP}\n" +
                $"MP: {player.CurrentMP}/{player.MaxMP}\n" +
                $"ATK: {player.Attack}\n" +
                $"DEF: {player.Defense}"
            );

            Debug.Log(
                $"ENEMY: {enemy.CharacterName}\n" +
                $"HP: {enemy.CurrentHP}/{enemy.MaxHP}\n" +
                $"MP: {enemy.CurrentMP}/{enemy.MaxMP}\n" +
                $"ATK: {enemy.Attack}\n" +
                $"DEF: {enemy.Defense}"
            );
        }

        [ContextMenu("03 - Nhan 30 sat thuong")]
        private void TestTakeDamage()
        {
            if (!IsReady())
            {
                return;
            }

            int damage = player.TakeDamage(30);

            Debug.Log($"Sát thương thực nhận: {damage}");
        }

        [ContextMenu("04 - Hoi 20 HP")]
        private void TestHeal()
        {
            if (!IsReady())
            {
                return;
            }

            int healed = player.Heal(20);

            Debug.Log($"HP thực tế được hồi: {healed}");
        }

        [ContextMenu("05 - Su dung vo cong")]
        private void TestSpendMP()
        {
            if (!IsReady())
            {
                return;
            }

            bool success = player.TrySpendMP(
                combatConfig.SkillMPCost
            );

            Debug.Log(
                success
                    ? "Tiêu hao MP thành công."
                    : "Không đủ MP hoặc đã tử trận."
            );
        }

        [ContextMenu("06 - Gia lap chien thang")]
        private void TestVictoryRecovery()
        {
            if (!IsReady())
            {
                return;
            }

            if (player.IsDead)
            {
                Debug.LogWarning(
                    "Nhân vật đã tử trận, không thể nhận thưởng."
                );

                return;
            }

            int recovery = combatConfig
                .CalculateVictoryMPRecovery(player.MaxMP);

            int actualRecovery = player.RestoreMP(recovery);

            Debug.Log(
                $"Chiến thắng! Hồi {actualRecovery} MP."
            );
        }

        [ContextMenu("07 - Hoi phuc toan bo")]
        private void TestFullRecovery()
        {
            if (!IsReady())
            {
                return;
            }

            player.RestoreFull();

            PrintStats();
        }

        [ContextMenu("08 - Kiem tra tu tran")]
        private void TestDeath()
        {
            if (!IsReady())
            {
                return;
            }

            player.TakeDamage(int.MaxValue);
        }
    }
}