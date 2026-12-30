// [NEW] WalletIntegrationTester.cs

using GiangHoKy.Character;
using UnityEngine;

namespace GiangHoKy.Testing
{
    public class WalletIntegrationTester : MonoBehaviour
    {
#if UNITY_EDITOR

        // ==============================
        // REFERENCES
        // ==============================

        [Header("Dữ liệu người chơi")]

        [SerializeField]
        private PlayerSession playerSession;

        // ==============================
        // SNAPSHOT DATA
        // ==============================

        private PlayerRuntime savedPlayer;

        private Wallet savedWallet;

        private int savedSilver;

        private int savedOrb;

        private bool hasSnapshot;

        // ==============================
        // VALIDATION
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

            if (playerSession == null)
            {
                Debug.LogError(
                    $"[{nameof(WalletIntegrationTester)}] " +
                    "Chưa gán Player Session.",
                    this
                );

                return false;
            }

            if (!playerSession.IsInitialized ||
                playerSession.Player == null ||
                playerSession.Player.Wallet == null)
            {
                Debug.LogError(
                    $"[{nameof(WalletIntegrationTester)}] " +
                    "Player hoặc Wallet chưa được khởi tạo.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // WALLET STATUS
        // ==============================

        // Hiển thị số dư thực tế của Player.
        [ContextMenu("Test/01 - Print Wallet Status")]
        private void TestPrintWalletStatus()
        {
            if (!CanRunTest())
            {
                return;
            }

            PlayerRuntime player = playerSession.Player;

            Wallet wallet = player.Wallet;

            Debug.Log(
                $"[Player Wallet]\n" +
                $"Character: {player.Stats.CharacterName}\n" +
                $"Silver: {wallet.Silver}\n" +
                $"Orb: {wallet.Orb}\n" +
                $"HP: {player.Stats.CurrentHP}" +
                $"/{player.Stats.MaxHP}\n" +
                $"MP: {player.Stats.CurrentMP}" +
                $"/{player.Stats.MaxMP}",
                this
            );
        }

        // ==============================
        // ADD CURRENCY
        // ==============================

        // Mô phỏng phần thưởng Huyết Lang.
        [ContextMenu("Test/02 - Claim Wolf Reward")]
        private void TestClaimWolfReward()
        {
            RunTransaction(
                "Nhận thưởng Huyết Lang",
                true,
                30,
                15
            );
        }

        // Mô phỏng phần thưởng Thạch Yêu.
        [ContextMenu("Test/03 - Claim Stone Demon Reward")]
        private void TestClaimStoneDemonReward()
        {
            RunTransaction(
                "Nhận thưởng Thạch Yêu",
                true,
                50,
                25
            );
        }

        // Thêm tài nguyên phục vụ kiểm thử giao dịch.
        [ContextMenu("Test/04 - Add 100 Silver And 50 Orb")]
        private void TestAddResources()
        {
            RunTransaction(
                "Thêm tài nguyên kiểm thử",
                true,
                100,
                50
            );
        }

        // ==============================
        // SPEND CURRENCY
        // ==============================

        // Mô phỏng mua Tiểu Hoàn Đan.
        [ContextMenu("Test/05 - Buy Small HP Potion")]
        private void TestBuyPotion()
        {
            RunTransaction(
                "Mua Tiểu Hoàn Đan",
                false,
                45,
                0
            );
        }

        // Mô phỏng thanh toán chi phí đột phá.
        [ContextMenu("Test/06 - Pay Breakthrough Cost")]
        private void TestPayBreakthrough()
        {
            RunTransaction(
                "Thanh toán chi phí đột phá",
                false,
                100,
                50
            );
        }

        // Mô phỏng thanh toán chi phí cường hóa.
        [ContextMenu("Test/07 - Pay Enhancement Cost")]
        private void TestPayEnhancement()
        {
            RunTransaction(
                "Thanh toán chi phí cường hóa",
                false,
                150,
                15
            );
        }

        // ==============================
        // TRANSACTION HELPER
        // ==============================

        // Thực hiện giao dịch với Wallet thật của Player.
        private void RunTransaction(
            string transactionName,
            bool isAdding,
            int silver,
            int orb)
        {
            if (!CanRunTest())
            {
                return;
            }

            Wallet wallet = playerSession.Player.Wallet;

            int previousSilver = wallet.Silver;

            int previousOrb = wallet.Orb;

            bool success;

            if (isAdding)
            {
                success = wallet.TryAdd(
                    silver,
                    orb
                );
            }
            else
            {
                success = wallet.TrySpend(
                    silver,
                    orb
                );
            }

            string message =
                $"[Wallet Transaction]\n" +
                $"Action: {transactionName}\n" +
                $"Success: {success}\n" +
                $"Silver: {previousSilver} -> {wallet.Silver}\n" +
                $"Orb: {previousOrb} -> {wallet.Orb}";

            if (success)
            {
                Debug.Log(message, this);
            }
            else
            {
                Debug.LogWarning(message, this);
            }
        }

        // ==============================
        // SNAPSHOT
        // ==============================

        // Ghi nhớ instance và số dư hiện tại.
        [ContextMenu("Test/08 - Capture Wallet Snapshot")]
        private void TestCaptureSnapshot()
        {
            if (!CanRunTest())
            {
                return;
            }

            savedPlayer = playerSession.Player;

            savedWallet = savedPlayer.Wallet;

            savedSilver = savedWallet.Silver;

            savedOrb = savedWallet.Orb;

            hasSnapshot = true;

            Debug.Log(
                $"[Wallet Snapshot Saved]\n" +
                $"Silver: {savedSilver}\n" +
                $"Orb: {savedOrb}",
                this
            );
        }

        // Kiểm tra Player, Wallet và số dư có được bảo toàn.
        [ContextMenu("Test/09 - Validate Wallet Snapshot")]
        private void TestValidateSnapshot()
        {
            if (!CanRunTest())
            {
                return;
            }

            if (!hasSnapshot)
            {
                Debug.LogWarning(
                    "Hãy chạy Capture Wallet Snapshot trước.",
                    this
                );

                return;
            }

            PlayerRuntime currentPlayer =
                playerSession.Player;

            Wallet currentWallet =
                currentPlayer.Wallet;

            bool samePlayer = ReferenceEquals(
                savedPlayer,
                currentPlayer
            );

            bool sameWallet = ReferenceEquals(
                savedWallet,
                currentWallet
            );

            bool sameSilver =
                savedSilver == currentWallet.Silver;

            bool sameOrb =
                savedOrb == currentWallet.Orb;

            bool passed =
                samePlayer &&
                sameWallet &&
                sameSilver &&
                sameOrb;

            string message =
                $"[Wallet Snapshot Validation]\n" +
                $"Same Player: {samePlayer}\n" +
                $"Same Wallet: {sameWallet}\n" +
                $"Same Silver: {sameSilver}\n" +
                $"Same Orb: {sameOrb}\n" +
                $"Silver: {currentWallet.Silver}\n" +
                $"Orb: {currentWallet.Orb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}";

            PrintResult(passed, message);
        }

        // ==============================
        // SESSION INITIALIZATION
        // ==============================

        // Kiểm tra Initialize không tạo lại Wallet.
        [ContextMenu("Test/10 - Validate Session Initialize")]
        private void TestSessionInitialize()
        {
            if (!CanRunTest())
            {
                return;
            }

            PlayerRuntime previousPlayer =
                playerSession.Player;

            Wallet previousWallet =
                previousPlayer.Wallet;

            int previousSilver = previousWallet.Silver;

            int previousOrb = previousWallet.Orb;

            bool success = playerSession.Initialize();

            PlayerRuntime currentPlayer =
                playerSession.Player;

            Wallet currentWallet =
                currentPlayer.Wallet;

            bool samePlayer = ReferenceEquals(
                previousPlayer,
                currentPlayer
            );

            bool sameWallet = ReferenceEquals(
                previousWallet,
                currentWallet
            );

            bool sameSilver =
                previousSilver == currentWallet.Silver;

            bool sameOrb =
                previousOrb == currentWallet.Orb;

            bool passed =
                success &&
                samePlayer &&
                sameWallet &&
                sameSilver &&
                sameOrb;

            string message =
                $"[Wallet Initialize Test]\n" +
                $"Same Player: {samePlayer}\n" +
                $"Same Wallet: {sameWallet}\n" +
                $"Same Silver: {sameSilver}\n" +
                $"Same Orb: {sameOrb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}";

            PrintResult(passed, message);
        }

        // ==============================
        // SESSION RESET
        // ==============================

        // Kiểm tra Wallet mới sau khi reset Player.
        [ContextMenu("Test/11 - Validate Wallet After Reset")]
        private void TestWalletAfterReset()
        {
            if (!CanRunTest())
            {
                return;
            }

            if (!hasSnapshot)
            {
                Debug.LogWarning(
                    "Hãy lưu Snapshot trước khi reset Player.",
                    this
                );

                return;
            }

            PlayerRuntime currentPlayer =
                playerSession.Player;

            Wallet currentWallet =
                currentPlayer.Wallet;

            bool newPlayer = !ReferenceEquals(
                savedPlayer,
                currentPlayer
            );

            bool newWallet = !ReferenceEquals(
                savedWallet,
                currentWallet
            );

            bool zeroSilver =
                currentWallet.Silver == 0;

            bool zeroOrb =
                currentWallet.Orb == 0;

            bool passed =
                newPlayer &&
                newWallet &&
                zeroSilver &&
                zeroOrb;

            string message =
                $"[Wallet Reset Test]\n" +
                $"New Player: {newPlayer}\n" +
                $"New Wallet: {newWallet}\n" +
                $"Silver: {currentWallet.Silver}\n" +
                $"Orb: {currentWallet.Orb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}";

            PrintResult(passed, message);
        }

        // ==============================
        // RESULT HELPER
        // ==============================

        // Hiển thị kết quả kiểm thử.
        private void PrintResult(
            bool passed,
            string message)
        {
            if (passed)
            {
                Debug.Log(
                    $"<color=#83D69A>{message}</color>",
                    this
                );
            }
            else
            {
                Debug.LogError(message, this);
            }
        }

#endif
    }
}