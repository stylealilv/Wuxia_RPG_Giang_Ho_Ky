using System;

namespace GiangHoKy.Character
{
    // Quản lý dữ liệu runtime thuộc về người chơi.
    public class PlayerRuntime
    {
        // ==============================
        // BASE DATA
        // ==============================

        // Dữ liệu cấu hình gốc của nhân vật.
        public CharacterDataSO BaseData { get; }

        // ==============================
        // RUNTIME DATA
        // ==============================

        // Chỉ số nhân vật dùng chung trong phiên chơi.
        public CharacterStats Stats { get; }

        // [NEW] Ví tiền tệ của người chơi.
        public Wallet Wallet { get; }

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // [MODIFIED] Khởi tạo chỉ số và ví tiền tệ.
        public PlayerRuntime(CharacterDataSO baseData)
        {
            if (baseData == null)
            {
                throw new ArgumentNullException(
                    nameof(baseData)
                );
            }

            BaseData = baseData;

            Stats = new CharacterStats(baseData);

            // [NEW] Khởi tạo ví với số dư mặc định.
            Wallet = new Wallet();
        }
    }
}