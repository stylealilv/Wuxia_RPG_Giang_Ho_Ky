using UnityEngine;

namespace GiangHoKy.Character
{
    [DisallowMultipleComponent]
    public class PlayerSession : MonoBehaviour
    {
        // ==============================
        // CONFIGURATION
        // ==============================

        [Header("Dữ liệu nhân vật")]

        [SerializeField]
        private CharacterDataSO playerData;

        // ==============================
        // RUNTIME DATA
        // ==============================

        private PlayerRuntime player;

        public PlayerRuntime Player => player;

        public bool IsInitialized => player != null;

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

        private void Awake()
        {
            if (!Initialize())
            {
                enabled = false;
            }
        }

        // ==============================
        // INITIALIZATION
        // ==============================

        // Khởi tạo Player một lần trong phiên chơi.
        public bool Initialize()
        {
            if (IsInitialized)
            {
                return true;
            }

            if (playerData == null)
            {
                Debug.LogError(
                    $"[{nameof(PlayerSession)}] " +
                    "Chưa gán Player Data.",
                    this
                );

                return false;
            }

            player = new PlayerRuntime(playerData);

            return true;
        }

#if UNITY_EDITOR

        // ==============================
        // [NEW] EDITOR RESET
        // ==============================

        // Tạo lại Player phục vụ kiểm thử trong Editor.
        // Chỉ gọi sau khi đã ngắt liên kết dữ liệu cũ.
        public bool ResetPlayerForTesting()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi reset.",
                    this
                );

                return false;
            }

            if (playerData == null)
            {
                Debug.LogError(
                    $"[{nameof(PlayerSession)}] " +
                    "Chưa gán Player Data.",
                    this
                );

                return false;
            }

            player = new PlayerRuntime(playerData);

            return true;
        }

        // ==============================
        // EDITOR TEST
        // ==============================

        // Kiểm tra điều kiện chạy test.
        private bool CanRunTest()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy bật Play Mode trước khi test.",
                    this
                );

                return false;
            }

            if (!IsInitialized)
            {
                Debug.LogWarning(
                    "Player chưa được khởi tạo.",
                    this
                );

                return false;
            }

            return true;
        }

        // Hiển thị dữ liệu Player hiện tại.
        [ContextMenu("Test/01 - Print Player Status")]
        private void TestPrintPlayerStatus()
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterStats stats = player.Stats;

            Debug.Log(
                $"[PlayerSession]\n" +
                $"Character: {stats.CharacterName}\n" +
                $"HP: {stats.CurrentHP}/{stats.MaxHP}\n" +
                $"MP: {stats.CurrentMP}/{stats.MaxMP}\n" +
                $"ATK: {stats.Attack}\n" +
                $"DEF: {stats.Defense}\n" +
                $"Is Dead: {stats.IsDead}\n" +
                $"Initialized: {IsInitialized}",
                this
            );
        }

        // Mô phỏng Player nhận sát thương.
        [ContextMenu("Test/02 - Take 20 Damage")]
        private void TestTakeDamage()
        {
            if (!CanRunTest())
            {
                return;
            }

            player.Stats.TakeDamage(20);

            TestPrintPlayerStatus();
        }

        // Mô phỏng Player tiêu hao MP.
        [ContextMenu("Test/03 - Spend 15 MP")]
        private void TestSpendMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            bool success = player.Stats.TrySpendMP(15);

            if (!success)
            {
                Debug.LogWarning(
                    "Không thể tiêu hao 15 MP.",
                    this
                );
            }

            TestPrintPlayerStatus();
        }

        // Kiểm tra gọi Initialize nhiều lần
        // có giữ nguyên Player và CharacterStats hay không.
        [ContextMenu("Test/04 - Initialize Again")]
        private void TestInitializeAgain()
        {
            if (!CanRunTest())
            {
                return;
            }

            PlayerRuntime previousPlayer = player;

            CharacterStats previousStats = player.Stats;

            int previousHP = previousStats.CurrentHP;

            int previousMP = previousStats.CurrentMP;

            bool success = Initialize();

            bool samePlayer = ReferenceEquals(
                previousPlayer,
                player
            );

            bool sameStats = ReferenceEquals(
                previousStats,
                player.Stats
            );

            bool sameHP =
                previousHP == player.Stats.CurrentHP;

            bool sameMP =
                previousMP == player.Stats.CurrentMP;

            bool passed =
                success &&
                samePlayer &&
                sameStats &&
                sameHP &&
                sameMP;

            string message =
                $"[PlayerSession Test]\n" +
                $"Same Player: {samePlayer}\n" +
                $"Same Stats: {sameStats}\n" +
                $"Same HP: {sameHP}\n" +
                $"Same MP: {sameMP}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}";

            if (passed)
            {
                Debug.Log(message, this);
            }
            else
            {
                Debug.LogError(message, this);
            }
        }

        // Kiểm tra dữ liệu cấu hình gốc.
        [ContextMenu("Test/05 - Print Base Data")]
        private void TestPrintBaseData()
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterDataSO data = player.BaseData;

            Debug.Log(
                $"[Player Base Data]\n" +
                $"Character: {data.CharacterName}\n" +
                $"Max HP: {data.MaxHP}\n" +
                $"Max MP: {data.MaxMP}\n" +
                $"ATK: {data.Attack}\n" +
                $"DEF: {data.Defense}",
                this
            );
        }

        // Hồi đầy HP và MP cho Player còn sống.
        [ContextMenu("Test/06 - Restore Full")]
        private void TestRestoreFull()
        {
            if (!CanRunTest())
            {
                return;
            }

            player.Stats.RestoreFull();

            TestPrintPlayerStatus();
        }

#endif
    }
}