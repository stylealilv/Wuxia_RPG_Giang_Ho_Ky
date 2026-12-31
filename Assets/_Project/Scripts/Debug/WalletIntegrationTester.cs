// [MODIFIED] WalletIntegrationTester.cs

using GiangHoKy.Character;
using UnityEngine;

namespace GiangHoKy.Testing
{
    public class WalletIntegrationTester : MonoBehaviour
    {
#if UNITY_EDITOR

        [Header("Dữ liệu người chơi")]
        [SerializeField] private PlayerSession playerSession;

        private PlayerRuntime savedPlayer;
        private Wallet savedWallet;

        private int savedSilver;
        private int savedOrb;

        private bool hasSnapshot;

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

            if (playerSession == null ||
                !playerSession.IsInitialized ||
                playerSession.Player == null ||
                playerSession.Player.Wallet == null)
            {
                Debug.LogError(
                    "[WalletIntegrationTester] PlayerSession hoặc Wallet chưa sẵn sàng.",
                    this
                );

                return false;
            }

            return true;
        }

        [ContextMenu("Test/01 - Print Wallet Status")]
        private void TestPrintWalletStatus()
        {
            if (!CanRunTest()) return;

            PlayerRuntime player = playerSession.Player;
            Wallet wallet = player.Wallet;

            Debug.Log(
                $"[Player Wallet]\n" +
                $"Character: {player.Stats.CharacterName}\n" +
                $"Silver: {wallet.Silver}\n" +
                $"Orb: {wallet.Orb}\n" +
                $"HP: {player.Stats.CurrentHP}/{player.Stats.MaxHP}\n" +
                $"MP: {player.Stats.CurrentMP}/{player.Stats.MaxMP}",
                this
            );
        }

        // [MODIFIED] Kiểm tra phần thưởng thật, không cộng tiền.
        [ContextMenu("Test/02 - Validate Wolf Reward")]
        private void TestValidateWolfReward()
        {
            ValidateReward("Huyết Lang", 30, 15);
        }

        // [MODIFIED] Kiểm tra phần thưởng thật, không cộng tiền.
        [ContextMenu("Test/03 - Validate Stone Demon Reward")]
        private void TestValidateStoneDemonReward()
        {
            ValidateReward("Thạch Yêu", 50, 25);
        }

        // [NEW] So sánh chênh lệch với snapshot trước trận.
        private void ValidateReward(
            string enemyName,
            int expectedSilver,
            int expectedOrb)
        {
            if (!CanRunTest() || !HasSnapshot())
            {
                return;
            }

            PlayerRuntime player = playerSession.Player;
            Wallet wallet = player.Wallet;

            long silverDelta = (long)wallet.Silver - savedSilver;
            long orbDelta = (long)wallet.Orb - savedOrb;

            bool passed =
                ReferenceEquals(savedPlayer, player) &&
                ReferenceEquals(savedWallet, wallet) &&
                silverDelta == expectedSilver &&
                orbDelta == expectedOrb;

            PrintResult(
                passed,
                $"[Combat Wallet Test] {enemyName}\n" +
                $"Silver: {silverDelta} / {expectedSilver}\n" +
                $"Orb: {orbDelta} / {expectedOrb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}"
            );
        }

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

        private void RunTransaction(
            string transactionName,
            bool isAdding,
            int silver,
            int orb)
        {
            if (!CanRunTest()) return;

            Wallet wallet = playerSession.Player.Wallet;

            int previousSilver = wallet.Silver;
            int previousOrb = wallet.Orb;

            bool success = isAdding
                ? wallet.TryAdd(silver, orb)
                : wallet.TrySpend(silver, orb);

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

        [ContextMenu("Test/08 - Capture Wallet Snapshot")]
        private void TestCaptureSnapshot()
        {
            if (!CanRunTest()) return;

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

        [ContextMenu("Test/09 - Validate Wallet Snapshot")]
        private void TestValidateSnapshot()
        {
            if (!CanRunTest() || !HasSnapshot())
            {
                return;
            }

            PlayerRuntime player = playerSession.Player;
            Wallet wallet = player.Wallet;

            bool samePlayer = ReferenceEquals(savedPlayer, player);
            bool sameWallet = ReferenceEquals(savedWallet, wallet);
            bool sameSilver = savedSilver == wallet.Silver;
            bool sameOrb = savedOrb == wallet.Orb;

            bool passed =
                samePlayer && sameWallet &&
                sameSilver && sameOrb;

            PrintResult(
                passed,
                $"[Wallet Snapshot Validation]\n" +
                $"Same Player: {samePlayer}\n" +
                $"Same Wallet: {sameWallet}\n" +
                $"Same Silver: {sameSilver}\n" +
                $"Same Orb: {sameOrb}\n" +
                $"Silver: {wallet.Silver}\n" +
                $"Orb: {wallet.Orb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}"
            );
        }

        [ContextMenu("Test/10 - Validate Session Initialize")]
        private void TestSessionInitialize()
        {
            if (!CanRunTest()) return;

            PlayerRuntime previousPlayer = playerSession.Player;
            Wallet previousWallet = previousPlayer.Wallet;

            int previousSilver = previousWallet.Silver;
            int previousOrb = previousWallet.Orb;

            bool success = playerSession.Initialize();

            PlayerRuntime player = playerSession.Player;
            Wallet wallet = player.Wallet;

            bool passed =
                success &&
                ReferenceEquals(previousPlayer, player) &&
                ReferenceEquals(previousWallet, wallet) &&
                previousSilver == wallet.Silver &&
                previousOrb == wallet.Orb;

            PrintResult(
                passed,
                $"[Wallet Initialize Test]\n" +
                $"Silver: {wallet.Silver}\n" +
                $"Orb: {wallet.Orb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}"
            );
        }

        [ContextMenu("Test/11 - Validate Wallet After Reset")]
        private void TestWalletAfterReset()
        {
            if (!CanRunTest() || !HasSnapshot())
            {
                return;
            }

            PlayerRuntime player = playerSession.Player;
            Wallet wallet = player.Wallet;

            bool newPlayer = !ReferenceEquals(savedPlayer, player);
            bool newWallet = !ReferenceEquals(savedWallet, wallet);

            bool passed =
                newPlayer &&
                newWallet &&
                wallet.Silver == 0 &&
                wallet.Orb == 0;

            PrintResult(
                passed,
                $"[Wallet Reset Test]\n" +
                $"New Player: {newPlayer}\n" +
                $"New Wallet: {newWallet}\n" +
                $"Silver: {wallet.Silver}\n" +
                $"Orb: {wallet.Orb}\n" +
                $"Result: {(passed ? "PASS" : "FAIL")}"
            );
        }

        private bool HasSnapshot()
        {
            if (hasSnapshot)
            {
                return true;
            }

            Debug.LogWarning(
                "Hãy chạy Capture Wallet Snapshot trước.",
                this
            );

            return false;
        }

        private void PrintResult(bool passed, string message)
        {
            if (passed)
            {
                Debug.Log($"<color=#83D69A>{message}</color>", this);
            }
            else
            {
                Debug.LogError(message, this);
            }
        }

#endif
    }
}