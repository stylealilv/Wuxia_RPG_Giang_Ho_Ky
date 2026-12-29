using TMPro;
using UnityEngine;
using GiangHoKy.Character;

namespace GiangHoKy.UI.Common
{
    public class CharacterInfoUI : MonoBehaviour
    {
        // ==============================
        // UI REFERENCES
        // ==============================

        [Header("Thông tin nhân vật")]

        [SerializeField]
        private TMP_Text characterNameText;

        [SerializeField]
        private TMP_Text characterSubtitleText;

        [Header("Thanh chỉ số")]

        [SerializeField]
        private StatBarUI healthBar;

        [SerializeField]
        private StatBarUI manaBar;

        // ==============================
        // RUNTIME DATA
        // ==============================

        private CharacterStats characterStats;

        private string subtitle = string.Empty;

        private bool isSubscribed;

        // Kiểm tra UI đã được liên kết dữ liệu hay chưa.
        public bool IsBound => characterStats != null;

        // ==============================
        // LIÊN KẾT DỮ LIỆU
        // ==============================

        // Liên kết UI với dữ liệu nhân vật.
        public void Bind(
            CharacterStats stats,
            string characterSubtitle = "")
        {
            if (stats == null)
            {
                Debug.LogError(
                    $"[{nameof(CharacterInfoUI)}] " +
                    $"{name}: CharacterStats không hợp lệ.",
                    this
                );

                return;
            }

            if (!ValidateReferences())
            {
                return;
            }

            // Hủy đăng ký dữ liệu cũ trước khi liên kết mới.
            UnsubscribeEvents();

            characterStats = stats;
            subtitle = characterSubtitle ?? string.Empty;

            if (isActiveAndEnabled)
            {
                SubscribeEvents();

                RefreshUI();
            }
        }

        // Ngắt liên kết với nhân vật hiện tại.
        public void Unbind()
        {
            UnsubscribeEvents();

            characterStats = null;
            subtitle = string.Empty;
        }

        // ==============================
        // CẬP NHẬT GIAO DIỆN
        // ==============================

        // Đồng bộ toàn bộ UI ngay lập tức.
        public void RefreshUI()
        {
            if (!IsBound || !ValidateReferences())
            {
                return;
            }

            characterNameText.text =
                characterStats.CharacterName;

            if (characterSubtitleText != null)
            {
                characterSubtitleText.text = subtitle;
            }

            healthBar.SetValueInstant(
                characterStats.CurrentHP,
                characterStats.MaxHP
            );

            // Enemy có thể không sử dụng thanh MP.
            if (manaBar != null)
            {
                manaBar.SetValueInstant(
                    characterStats.CurrentMP,
                    characterStats.MaxMP
                );
            }
        }

        // Cập nhật cảnh giới hoặc phân loại nhân vật.
        public void SetSubtitle(string newSubtitle)
        {
            subtitle = newSubtitle ?? string.Empty;

            if (characterSubtitleText != null)
            {
                characterSubtitleText.text = subtitle;
            }
        }

        // ==============================
        // EVENT SUBSCRIPTION
        // ==============================

        // Đăng ký nhận thông báo thay đổi chỉ số.
        private void SubscribeEvents()
        {
            if (!IsBound || isSubscribed)
            {
                return;
            }

            characterStats.OnHPChanged += HandleHPChanged;
            characterStats.OnMPChanged += HandleMPChanged;

            isSubscribed = true;
        }

        // Hủy đăng ký để tránh nhận sự kiện trùng lặp.
        private void UnsubscribeEvents()
        {
            if (!IsBound || !isSubscribed)
            {
                return;
            }

            characterStats.OnHPChanged -= HandleHPChanged;
            characterStats.OnMPChanged -= HandleMPChanged;

            isSubscribed = false;
        }

        // ==============================
        // EVENT HANDLERS
        // ==============================

        // Tự động cập nhật thanh HP.
        private void HandleHPChanged(int current, int max)
        {
            healthBar.SetValue(current, max);
        }

        // Tự động cập nhật thanh MP.
        private void HandleMPChanged(int current, int max)
        {
            if (manaBar == null)
            {
                return;
            }

            manaBar.SetValue(current, max);
        }

        // ==============================
        // KIỂM TRA REFERENCES
        // ==============================

        private bool ValidateReferences()
        {
            if (characterNameText == null ||
                healthBar == null)
            {
                Debug.LogError(
                    $"[{nameof(CharacterInfoUI)}] " +
                    $"{name}: Chưa gán Character Name Text " +
                    "hoặc Health Bar.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

        private void OnEnable()
        {
            if (!IsBound)
            {
                return;
            }

            SubscribeEvents();

            // Đồng bộ dữ liệu đã thay đổi khi UI bị ẩn.
            RefreshUI();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // ==============================
        // EDITOR TESTING
        // ==============================

#if UNITY_EDITOR

        [Header("Kiểm thử trong Editor")]

        [SerializeField]
        private CharacterDataSO testCharacterData;

        [SerializeField]
        private string testSubtitle = "Phàm Nhân";

        // Tạo nhân vật runtime phục vụ kiểm thử.
        [ContextMenu("Test/01 - Bind Character")]
        private void TestBindCharacter()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode trước."
                );

                return;
            }

            if (testCharacterData == null)
            {
                Debug.LogWarning(
                    "Chưa gán Test Character Data.",
                    this
                );

                return;
            }

            CharacterStats testStats =
                new CharacterStats(testCharacterData);

            Bind(testStats, testSubtitle);

            if (characterStats == testStats)
            {
                Debug.Log(
                    $"[{name}] Đã liên kết " +
                    $"{characterStats.CharacterName}.",
                    this
                );
            }
        }

        // Kiểm tra nhận sát thương.
        [ContextMenu("Test/02 - Take 30 Damage")]
        private void TestTakeDamage()
        {
            if (!CanRunTest())
            {
                return;
            }

            int damage = characterStats.TakeDamage(30);

            Debug.Log(
                $"[{name}] Nhận {damage} sát thương.",
                this
            );
        }

        // Kiểm tra hồi HP.
        [ContextMenu("Test/03 - Heal 20 HP")]
        private void TestHeal()
        {
            if (!CanRunTest())
            {
                return;
            }

            int amount = characterStats.Heal(20);

            Debug.Log(
                $"[{name}] Hồi {amount} HP.",
                this
            );
        }

        // Kiểm tra tiêu hao MP.
        [ContextMenu("Test/04 - Spend 20 MP")]
        private void TestSpendMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            bool success = characterStats.TrySpendMP(20);

            Debug.Log(
                success
                    ? $"[{name}] Đã tiêu hao 20 MP."
                    : $"[{name}] Không thể tiêu hao MP.",
                this
            );
        }

        // Kiểm tra hồi MP.
        [ContextMenu("Test/05 - Restore 15 MP")]
        private void TestRestoreMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            int amount = characterStats.RestoreMP(15);

            Debug.Log(
                $"[{name}] Hồi {amount} MP.",
                this
            );
        }

        // Kiểm tra hồi đầy HP và MP.
        [ContextMenu("Test/06 - Restore Full")]
        private void TestRestoreFull()
        {
            if (!CanRunTest())
            {
                return;
            }

            characterStats.RestoreFull();
        }

        // Kiểm tra tử trận.
        [ContextMenu("Test/07 - Death")]
        private void TestDeath()
        {
            if (!CanRunTest())
            {
                return;
            }

            characterStats.TakeDamage(int.MaxValue);
        }

        // Kiểm tra ngắt liên kết.
        [ContextMenu("Test/08 - Unbind")]
        private void TestUnbind()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            Unbind();

            Debug.Log(
                $"[{name}] Đã ngắt liên kết dữ liệu.",
                this
            );
        }

        // Kiểm tra điều kiện chạy test.
        private bool CanRunTest()
        {
            if (!Application.isPlaying || !IsBound)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode và Bind Character trước.",
                    this
                );

                return false;
            }

            return true;
        }

#endif
    }
}