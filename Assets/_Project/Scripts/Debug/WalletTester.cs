// [NEW] WalletTester.cs

using System;
using GiangHoKy.Character;
using UnityEngine;

namespace GiangHoKy.Testing
{
    public class WalletTester : MonoBehaviour
    {
        // ==============================
        // TEST SETTINGS
        // ==============================

        [Header("Cấu hình kiểm thử")]

        [SerializeField]
        private bool showPassedTests = true;

        // ==============================
        // TEST RESULTS
        // ==============================

        private int passedTests;
        private int totalTests;

        // ==============================
        // RUN ALL TESTS
        // ==============================

        // Chạy toàn bộ bài kiểm thử Wallet.
        [ContextMenu("Run Wallet Tests")]
        private void RunWalletTests()
        {
            passedTests = 0;
            totalTests = 0;

            Debug.Log(
                "===== WALLET TEST START =====",
                this
            );

            TestInitialization();

            TestAddCurrency();

            TestSpendCurrency();

            TestInsufficientBalance();

            TestNegativeValues();

            TestZeroTransactions();

            TestIntegerLimits();

            TestCanAfford();

            TestEventSubscription();

            PrintSummary();
        }

        // ==============================
        // GROUP A - INITIALIZATION
        // ==============================

        private void TestInitialization()
        {
            // Test 01: Ví mặc định.
            RunTest(
                "01 - Khởi tạo ví mặc định",
                () =>
                {
                    Wallet wallet = new Wallet();

                    return wallet.Silver == 0 &&
                           wallet.Orb == 0;
                }
            );

            // Test 02: Ví có số dư ban đầu.
            RunTest(
                "02 - Khởi tạo ví có số dư",
                () =>
                {
                    Wallet wallet = new Wallet(350, 75);

                    return wallet.Silver == 350 &&
                           wallet.Orb == 75;
                }
            );

            // Test 03: Không cho khởi tạo Silver âm.
            RunTest(
                "03 - Từ chối Silver ban đầu âm",
                () =>
                {
                    try
                    {
                        new Wallet(-1, 0);

                        return false;
                    }
                    catch (ArgumentOutOfRangeException exception)
                    {
                        return exception.ParamName == "silver";
                    }
                }
            );

            // Test 04: Không cho khởi tạo Orb âm.
            RunTest(
                "04 - Từ chối Orb ban đầu âm",
                () =>
                {
                    try
                    {
                        new Wallet(0, -1);

                        return false;
                    }
                    catch (ArgumentOutOfRangeException exception)
                    {
                        return exception.ParamName == "orb";
                    }
                }
            );
        }

        // ==============================
        // GROUP B - ADD CURRENCY
        // ==============================

        private void TestAddCurrency()
        {
            TestTransaction(
                "05 - Cộng Silver",
                true,
                0, 0,
                30, 0,
                true,
                30, 0
            );

            TestTransaction(
                "06 - Cộng Orb",
                true,
                0, 0,
                0, 15,
                true,
                0, 15
            );

            TestTransaction(
                "07 - Cộng đồng thời Silver và Orb",
                true,
                100, 50,
                30, 15,
                true,
                130, 65
            );
        }

        // ==============================
        // GROUP C - SPEND CURRENCY
        // ==============================

        private void TestSpendCurrency()
        {
            TestTransaction(
                "08 - Tiêu Silver",
                false,
                100, 50,
                45, 0,
                true,
                55, 50
            );

            TestTransaction(
                "09 - Tiêu Orb",
                false,
                100, 50,
                0, 15,
                true,
                100, 35
            );

            TestTransaction(
                "10 - Tiêu đồng thời Silver và Orb",
                false,
                100, 50,
                60, 20,
                true,
                40, 30
            );

            TestTransaction(
                "11 - Tiêu toàn bộ số dư",
                false,
                100, 50,
                100, 50,
                true,
                0, 0
            );
        }

        // ==============================
        // GROUP D - INSUFFICIENT BALANCE
        // ==============================

        private void TestInsufficientBalance()
        {
            TestTransaction(
                "12 - Thiếu Silver, giữ nguyên Orb",
                false,
                100, 50,
                101, 10,
                false,
                100, 50
            );

            TestTransaction(
                "13 - Thiếu Orb, giữ nguyên Silver",
                false,
                100, 50,
                10, 51,
                false,
                100, 50
            );
        }

        // ==============================
        // GROUP E - NEGATIVE VALUES
        // ==============================

        private void TestNegativeValues()
        {
            TestTransaction(
                "14 - Không cộng Silver âm",
                true,
                100, 50,
                -1, 1,
                false,
                100, 50
            );

            TestTransaction(
                "15 - Không cộng Orb âm",
                true,
                100, 50,
                1, -1,
                false,
                100, 50
            );

            TestTransaction(
                "16 - Không tiêu Silver âm",
                false,
                100, 50,
                -1, 1,
                false,
                100, 50
            );

            TestTransaction(
                "17 - Không tiêu Orb âm",
                false,
                100, 50,
                1, -1,
                false,
                100, 50
            );
        }

        // ==============================
        // GROUP F - ZERO TRANSACTIONS
        // ==============================

        private void TestZeroTransactions()
        {
            TestTransaction(
                "18 - Cộng 0 không phát event",
                true,
                100, 50,
                0, 0,
                true,
                100, 50
            );

            TestTransaction(
                "19 - Tiêu 0 không phát event",
                false,
                100, 50,
                0, 0,
                true,
                100, 50
            );
        }

        // ==============================
        // GROUP G - INTEGER LIMITS
        // ==============================

        private void TestIntegerLimits()
        {
            TestTransaction(
                "20 - Cộng đến giới hạn int.MaxValue",
                true,
                0, 0,
                int.MaxValue, int.MaxValue,
                true,
                int.MaxValue, int.MaxValue
            );

            TestTransaction(
                "21 - Ngăn tràn Silver",
                true,
                int.MaxValue, 0,
                1, 1,
                false,
                int.MaxValue, 0
            );

            TestTransaction(
                "22 - Ngăn tràn Orb",
                true,
                0, int.MaxValue,
                1, 1,
                false,
                0, int.MaxValue
            );
        }

        // ==============================
        // GROUP H - CAN AFFORD
        // ==============================

        private void TestCanAfford()
        {
            RunTest(
                "23 - Đủ chính xác chi phí",
                () =>
                {
                    Wallet wallet = new Wallet(100, 50);

                    bool result = wallet.CanAfford(100, 50);

                    return result &&
                           wallet.Silver == 100 &&
                           wallet.Orb == 50;
                }
            );

            RunTest(
                "24 - Từ chối khi thiếu tài nguyên",
                () =>
                {
                    Wallet wallet = new Wallet(100, 50);

                    bool missingSilver =
                        wallet.CanAfford(101, 25);

                    bool missingOrb =
                        wallet.CanAfford(75, 51);

                    return !missingSilver &&
                           !missingOrb &&
                           wallet.Silver == 100 &&
                           wallet.Orb == 50;
                }
            );

            RunTest(
                "25 - Kiểm tra chi phí âm và miễn phí",
                () =>
                {
                    Wallet wallet = new Wallet(100, 50);

                    bool negativeSilver =
                        wallet.CanAfford(-1, 0);

                    bool negativeOrb =
                        wallet.CanAfford(0, -1);

                    bool free =
                        wallet.CanAfford(0, 0);

                    return !negativeSilver &&
                           !negativeOrb &&
                           free &&
                           wallet.Silver == 100 &&
                           wallet.Orb == 50;
                }
            );
        }

        // ==============================
        // GROUP I - EVENT SUBSCRIPTION
        // ==============================

        private void TestEventSubscription()
        {
            RunTest(
                "26 - Đăng ký và hủy event",
                () =>
                {
                    Wallet wallet = new Wallet();

                    int eventCount = 0;

                    int receivedSilver = 0;
                    int receivedOrb = 0;

                    Action<int, int> listener =
                        (silver, orb) =>
                        {
                            eventCount++;

                            receivedSilver = silver;
                            receivedOrb = orb;
                        };

                    wallet.OnBalanceChanged += listener;

                    bool addSuccess = wallet.TryAdd(100, 50);

                    bool firstEventCorrect =
                        eventCount == 1 &&
                        receivedSilver == 100 &&
                        receivedOrb == 50;

                    wallet.OnBalanceChanged -= listener;

                    bool spendSuccess =
                        wallet.TrySpend(30, 10);

                    bool unsubscribed =
                        eventCount == 1 &&
                        receivedSilver == 100 &&
                        receivedOrb == 50;

                    return addSuccess &&
                           spendSuccess &&
                           firstEventCorrect &&
                           unsubscribed &&
                           wallet.Silver == 70 &&
                           wallet.Orb == 40;
                }
            );
        }

        // ==============================
        // TRANSACTION TEST HELPER
        // ==============================

        // Kiểm tra giao dịch, số dư và dữ liệu event.
        private void TestTransaction(
            string testName,
            bool isAdding,
            int initialSilver,
            int initialOrb,
            int transactionSilver,
            int transactionOrb,
            bool expectedSuccess,
            int expectedSilver,
            int expectedOrb)
        {
            RunTest(
                testName,
                () =>
                {
                    Wallet wallet = new Wallet(
                        initialSilver,
                        initialOrb
                    );

                    int eventCount = 0;

                    int eventSilver = 0;
                    int eventOrb = 0;

                    bool eventStateCorrect = true;

                    Action<int, int> listener =
                        (silver, orb) =>
                        {
                            eventCount++;

                            eventSilver = silver;
                            eventOrb = orb;

                            // Số dư phải cập nhật trước khi phát event.
                            if (wallet.Silver != silver ||
                                wallet.Orb != orb)
                            {
                                eventStateCorrect = false;
                            }
                        };

                    wallet.OnBalanceChanged += listener;

                    bool actualSuccess;

                    try
                    {
                        if (isAdding)
                        {
                            actualSuccess = wallet.TryAdd(
                                transactionSilver,
                                transactionOrb
                            );
                        }
                        else
                        {
                            actualSuccess = wallet.TrySpend(
                                transactionSilver,
                                transactionOrb
                            );
                        }
                    }
                    finally
                    {
                        wallet.OnBalanceChanged -= listener;
                    }

                    bool balanceChanged =
                        initialSilver != expectedSilver ||
                        initialOrb != expectedOrb;

                    int expectedEventCount =
                        balanceChanged ? 1 : 0;

                    bool correctResult =
                        actualSuccess == expectedSuccess;

                    bool correctBalance =
                        wallet.Silver == expectedSilver &&
                        wallet.Orb == expectedOrb;

                    bool correctEventCount =
                        eventCount == expectedEventCount;

                    bool correctEventData =
                        !balanceChanged ||
                        (eventSilver == expectedSilver &&
                         eventOrb == expectedOrb &&
                         eventStateCorrect);

                    bool passed =
                        correctResult &&
                        correctBalance &&
                        correctEventCount &&
                        correctEventData;

                    if (!passed)
                    {
                        Debug.LogError(
                            $"[Wallet Transaction Details]\n" +
                            $"Test: {testName}\n" +
                            $"Expected Success: {expectedSuccess}\n" +
                            $"Actual Success: {actualSuccess}\n" +
                            $"Expected Silver: {expectedSilver}\n" +
                            $"Actual Silver: {wallet.Silver}\n" +
                            $"Expected Orb: {expectedOrb}\n" +
                            $"Actual Orb: {wallet.Orb}\n" +
                            $"Expected Events: {expectedEventCount}\n" +
                            $"Actual Events: {eventCount}\n" +
                            $"Event Silver: {eventSilver}\n" +
                            $"Event Orb: {eventOrb}",
                            this
                        );
                    }

                    return passed;
                }
            );
        }

        // ==============================
        // TEST RUNNER
        // ==============================

        // Chạy từng test và tiếp tục nếu một test gặp lỗi.
        private void RunTest(
            string testName,
            Func<bool> test)
        {
            totalTests++;

            try
            {
                bool passed = test.Invoke();

                if (passed)
                {
                    passedTests++;

                    if (showPassedTests)
                    {
                        Debug.Log(
                            $"<color=#83D69A>[PASS]</color> " +
                            testName,
                            this
                        );
                    }
                }
                else
                {
                    Debug.LogError(
                        $"[FAIL] {testName}",
                        this
                    );
                }
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    $"[EXCEPTION] {testName}\n" +
                    $"{exception}",
                    this
                );
            }
        }

        // ==============================
        // SUMMARY
        // ==============================

        // Tổng kết kết quả kiểm thử.
        private void PrintSummary()
        {
            int failedTests = totalTests - passedTests;

            string summary =
                $"===== WALLET TEST RESULT =====\n" +
                $"Total: {totalTests}\n" +
                $"Passed: {passedTests}\n" +
                $"Failed: {failedTests}\n" +
                $"Result: {passedTests}/{totalTests}";

            if (failedTests == 0)
            {
                Debug.Log(
                    $"<color=#83D69A>{summary}</color>",
                    this
                );
            }
            else
            {
                Debug.LogError(summary, this);
            }
        }
    }
}