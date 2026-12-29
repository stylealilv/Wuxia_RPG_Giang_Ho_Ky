using System;

namespace GiangHoKy.Character
{
    public class CharacterStats
    {
        // ==============================
        // THÔNG TIN NHÂN VẬT
        // ==============================

        public string CharacterName { get; }

        // ==============================
        // CHỈ SỐ NHÂN VẬT
        // ==============================

        public int MaxHP { get; private set; }
        public int CurrentHP { get; private set; }

        public int MaxMP { get; private set; }
        public int CurrentMP { get; private set; }

        public int Attack { get; private set; }
        public int Defense { get; private set; }

        // ==============================
        // TRẠNG THÁI
        // ==============================

        public bool IsDead => CurrentHP <= 0;

        public float HPPercent => (float)CurrentHP / MaxHP;

        public float MPPercent =>
            MaxMP > 0 ? (float)CurrentMP / MaxMP : 0f;

        // ==============================
        // EVENTS
        // ==============================

        public event Action<int, int> OnHPChanged;
        public event Action<int, int> OnMPChanged;
        public event Action OnDied;

        // ==============================
        // KHỞI TẠO
        // ==============================

        public CharacterStats(CharacterDataSO data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            CharacterName = data.CharacterName;

            MaxHP = Math.Max(1, data.MaxHP);
            MaxMP = Math.Max(0, data.MaxMP);

            Attack = Math.Max(0, data.Attack);
            Defense = Math.Max(0, data.Defense);

            CurrentHP = MaxHP;
            CurrentMP = MaxMP;
        }

        // ==============================
        // QUẢN LÝ HP
        // ==============================

        // Nhận sát thương sau khi đã tính phòng ngự.
        public int TakeDamage(int damage)
        {
            if (IsDead || damage <= 0)
            {
                return 0;
            }

            int actualDamage = Math.Min(damage, CurrentHP);

            CurrentHP -= actualDamage;

            OnHPChanged?.Invoke(CurrentHP, MaxHP);

            if (IsDead)
            {
                OnDied?.Invoke();
            }

            return actualDamage;
        }

        // Hồi máu, không vượt quá MaxHP.
        public int Heal(int amount)
        {
            if (IsDead || amount <= 0 || CurrentHP >= MaxHP)
            {
                return 0;
            }

            int actualHeal = Math.Min(
                amount,
                MaxHP - CurrentHP
            );

            CurrentHP += actualHeal;

            OnHPChanged?.Invoke(CurrentHP, MaxHP);

            return actualHeal;
        }

        // ==============================
        // QUẢN LÝ MP
        // ==============================

        // Kiểm tra nhân vật có đủ nội lực.
        public bool HasEnoughMP(int amount)
        {
            return !IsDead
                && amount >= 0
                && CurrentMP >= amount;
        }

        // Tiêu hao nội lực nếu đủ điều kiện.
        public bool TrySpendMP(int amount)
        {
            if (!HasEnoughMP(amount))
            {
                return false;
            }

            if (amount == 0)
            {
                return true;
            }

            CurrentMP -= amount;

            OnMPChanged?.Invoke(CurrentMP, MaxMP);

            return true;
        }

        // Hồi nội lực, không vượt quá MaxMP.
        public int RestoreMP(int amount)
        {
            if (IsDead || amount <= 0 || CurrentMP >= MaxMP)
            {
                return 0;
            }

            int actualRestore = Math.Min(
                amount,
                MaxMP - CurrentMP
            );

            CurrentMP += actualRestore;

            OnMPChanged?.Invoke(CurrentMP, MaxMP);

            return actualRestore;
        }

        // ==============================
        // HỒI PHỤC
        // ==============================

        // Hồi đầy HP và MP khi nhân vật còn sống.
        public void RestoreFull()
        {
            if (IsDead)
            {
                return;
            }

            Heal(MaxHP);
            RestoreMP(MaxMP);
        }
    }
}