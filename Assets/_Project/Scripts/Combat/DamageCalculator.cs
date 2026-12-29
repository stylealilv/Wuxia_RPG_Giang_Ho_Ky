using System;

namespace GiangHoKy.Combat
{
    public static class DamageCalculator
    {
        // Tính sát thương cuối cùng của một đòn đánh.
        public static int CalculateDamage(
            int attack,
            int defense,
            float damageMultiplier,
            float defenseConstant,
            float damageReduction = 0f)
        {
            // Không gây sát thương khi đòn đánh không hợp lệ.
            if (attack <= 0 || damageMultiplier <= 0f)
            {
                return 0;
            }

            // Đảm bảo các thông số nằm trong giới hạn hợp lệ.
            defense = Math.Max(0, defense);
            defenseConstant = Math.Max(1f, defenseConstant);

            damageReduction = Math.Clamp(
                damageReduction,
                0f,
                1f
            );

            // Miễn nhiễm hoàn toàn sát thương.
            if (damageReduction >= 1f)
            {
                return 0;
            }

            // Bước 1: Tính sát thương cơ bản.
            double rawDamage = (double)attack * damageMultiplier;

            // Bước 2: Tính hệ số sát thương sau phòng ngự.
            double defenseMultiplier =
                defenseConstant / ((double)defenseConstant + defense);

            // Bước 3: Áp dụng phòng ngự.
            double damageAfterDefense =
                rawDamage * defenseMultiplier;

            // Bước 4: Áp dụng phòng thủ hoặc giảm sát thương.
            double finalDamage =
                damageAfterDefense * (1.0 - damageReduction);

            // Giới hạn để tránh vượt phạm vi số nguyên.
            if (finalDamage >= int.MaxValue)
            {
                return int.MaxValue;
            }

            // Làm tròn một lần và đảm bảo tối thiểu 1 sát thương.
            int roundedDamage = (int)Math.Round(
                finalDamage,
                MidpointRounding.AwayFromZero
            );

            return Math.Max(1, roundedDamage);
        }
    }
}
