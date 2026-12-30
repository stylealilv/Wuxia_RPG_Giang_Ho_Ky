// [NEW] PlayerRuntime.cs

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

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // Khởi tạo người chơi từ dữ liệu cấu hình.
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
        }
    }
}