// [NEW] Wallet.cs

using System;

namespace GiangHoKy.Character
{
    // Quản lý Ngân lượng và Linh Châu của người chơi.
    public sealed class Wallet
    {
        // ==============================
        // BALANCES
        // ==============================

        public int Silver { get; private set; }

        public int Orb { get; private set; }

        // ==============================
        // EVENTS
        // ==============================

        // Truyền số dư Ngân lượng và Linh Châu mới.
        public event Action<int, int> OnBalanceChanged;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // Khởi tạo ví với số dư ban đầu hợp lệ.
        public Wallet(int silver = 0, int orb = 0)
        {
            if (silver < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(silver)
                );
            }

            if (orb < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(orb)
                );
            }

            Silver = silver;
            Orb = orb;
        }

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra người chơi có đủ tài nguyên hay không.
        public bool CanAfford(int silver, int orb)
        {
            return silver >= 0 &&
                   orb >= 0 &&
                   Silver >= silver &&
                   Orb >= orb;
        }

        // ==============================
        // ADD CURRENCY
        // ==============================

        // Cộng tài nguyên và ngăn tràn số.
        public bool TryAdd(int silver, int orb)
        {
            if (silver < 0 ||
                orb < 0 ||
                silver > int.MaxValue - Silver ||
                orb > int.MaxValue - Orb)
            {
                return false;
            }

            return ApplyBalance(
                Silver + silver,
                Orb + orb
            );
        }

        // ==============================
        // SPEND CURRENCY
        // ==============================

        // Chỉ trừ khi đủ cả hai loại tài nguyên.
        public bool TrySpend(int silver, int orb)
        {
            if (!CanAfford(silver, orb))
            {
                return false;
            }

            return ApplyBalance(
                Silver - silver,
                Orb - orb
            );
        }

        // ==============================
        // INTERNAL METHODS
        // ==============================

        // Cập nhật số dư và phát event một lần.
        private bool ApplyBalance(int silver, int orb)
        {
            if (Silver == silver && Orb == orb)
            {
                return true;
            }

            Silver = silver;
            Orb = orb;

            OnBalanceChanged?.Invoke(Silver, Orb);

            return true;
        }
    }
}