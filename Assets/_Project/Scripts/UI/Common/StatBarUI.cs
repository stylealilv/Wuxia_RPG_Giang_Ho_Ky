using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Common
{
    public class StatBarUI : MonoBehaviour
    {
        // ==============================
        // UI REFERENCES
        // ==============================

        [Header("Thành phần giao diện")]

        [SerializeField]
        private Image mainFill;

        [SerializeField]
        private Image delayedFill;

        [SerializeField]
        private TMP_Text valueText;

        // ==============================
        // ANIMATION SETTINGS
        // ==============================

        [Header("Hiệu ứng giảm chỉ số")]

        [SerializeField, Min(0f)]
        private float decreaseDelay = 0.15f;

        [SerializeField, Min(0f)]
        private float decreaseDuration = 0.35f;

        [Header("Hiệu ứng hồi phục")]

        [SerializeField, Min(0f)]
        private float increaseDuration = 0.25f;

#if UNITY_EDITOR

        // [NEW] Theo dõi animation trong Editor.
        [Header("Debug")]

        [SerializeField]
        private bool debugAnimation = false;

        private Coroutine autoTestCoroutine;

#endif

        // ==============================
        // RUNTIME DATA
        // ==============================

        private Coroutine animationCoroutine;

        private float targetFill;

        private bool isInitialized;

        // ==============================
        // PUBLIC METHODS
        // ==============================

        // Cập nhật tức thì, không chạy animation.
        public void SetValueInstant(int current, int max)
        {
            if (!ValidateReferences())
            {
                return;
            }

            StopCurrentAnimation();

            max = Mathf.Max(0, max);
            current = Mathf.Clamp(current, 0, max);

            targetFill = CalculateFill(current, max);

            mainFill.fillAmount = targetFill;
            delayedFill.fillAmount = targetFill;

            UpdateValueText(current, max);

            isInitialized = true;

#if UNITY_EDITOR

            if (debugAnimation)
            {
                Debug.Log(
                    $"[{name}] Instant: {targetFill:F2}",
                    this
                );
            }

#endif
        }

        // [MODIFIED] Cập nhật chỉ số kèm hiệu ứng.
        public void SetValue(int current, int max)
        {
            if (!ValidateReferences())
            {
                return;
            }

            if (!isInitialized || !isActiveAndEnabled)
            {
                SetValueInstant(current, max);
                return;
            }

            max = Mathf.Max(0, max);
            current = Mathf.Clamp(current, 0, max);

            float newFill = CalculateFill(current, max);

            UpdateValueText(current, max);

            if (Mathf.Approximately(newFill, targetFill))
            {
                return;
            }

            StopCurrentAnimation();

            // [MODIFIED] Lấy giá trị thực tế đang hiển thị.
            float currentFill = mainFill.fillAmount;

            targetFill = newFill;

#if UNITY_EDITOR

            if (debugAnimation)
            {
                Debug.Log(
                    $"[{name}] SetValue | " +
                    $"From: {currentFill:F2} | " +
                    $"To: {targetFill:F2} | " +
                    $"Duration: {increaseDuration:F2}s",
                    this
                );
            }

#endif

            if (Mathf.Approximately(currentFill, newFill))
            {
                mainFill.fillAmount = newFill;
                delayedFill.fillAmount = newFill;

                return;
            }

            // Chỉ số giảm.
            if (newFill < currentFill)
            {
                delayedFill.fillAmount = Mathf.Max(
                    delayedFill.fillAmount,
                    currentFill
                );

                mainFill.fillAmount = newFill;

                if (decreaseDuration <= 0f)
                {
                    delayedFill.fillAmount = newFill;
                    return;
                }

                animationCoroutine = StartCoroutine(
                    AnimateDecrease(newFill)
                );
            }
            // Chỉ số tăng.
            else
            {
                if (increaseDuration <= 0f)
                {
                    mainFill.fillAmount = newFill;
                    delayedFill.fillAmount = newFill;

                    return;
                }

                animationCoroutine = StartCoroutine(
                    AnimateIncrease(
                        currentFill,
                        newFill
                    )
                );
            }
        }

        // ==============================
        // ANIMATION
        // ==============================

        // [MODIFIED] Thanh phụ giảm chậm sau khi mất HP/MP.
        private IEnumerator AnimateDecrease(float target)
        {
            // Chờ sang frame tiếp theo trước khi tính thời gian.
            yield return null;

            if (decreaseDelay > 0f)
            {
                yield return new WaitForSecondsRealtime(
                    decreaseDelay
                );
            }

            float startFill = delayedFill.fillAmount;

            float duration = decreaseDuration;

            double startTime =
                Time.unscaledTimeAsDouble;

            while (duration > 0f)
            {
                float elapsed = (float)(
                    Time.unscaledTimeAsDouble - startTime
                );

                float progress = Mathf.Clamp01(
                    elapsed / duration
                );

                delayedFill.fillAmount = Mathf.Lerp(
                    startFill,
                    target,
                    progress
                );

                if (progress >= 1f)
                {
                    break;
                }

                yield return null;
            }

            delayedFill.fillAmount = target;

            animationCoroutine = null;
        }

        // [MODIFIED] Hiệu ứng hồi phục HP hoặc MP.
        private IEnumerator AnimateIncrease(
            float startFill,
            float target)
        {
            // Đồng bộ hai thanh trước khi hồi phục.
            mainFill.fillAmount = startFill;
            delayedFill.fillAmount = startFill;

            // Bỏ qua frame gọi Context Menu.
            yield return null;

            float duration = increaseDuration;

            double startTime =
                Time.unscaledTimeAsDouble;

#if UNITY_EDITOR

            int lastDebugStep = -1;

            if (debugAnimation)
            {
                Debug.Log(
                    $"[{name}] Bắt đầu Heal Animation | " +
                    $"{startFill:F2} → {target:F2}",
                    this
                );
            }

#endif

            while (duration > 0f)
            {
                float elapsed = (float)(
                    Time.unscaledTimeAsDouble - startTime
                );

                float progress = Mathf.Clamp01(
                    elapsed / duration
                );

                float currentFill = Mathf.Lerp(
                    startFill,
                    target,
                    progress
                );

                mainFill.fillAmount = currentFill;
                delayedFill.fillAmount = currentFill;

#if UNITY_EDITOR

                // [NEW] Chỉ ghi log mỗi khoảng 10% tiến trình.
                int debugStep = Mathf.FloorToInt(
                    progress * 10f
                );

                if (debugAnimation &&
                    debugStep != lastDebugStep)
                {
                    lastDebugStep = debugStep;

                    Debug.Log(
                        $"[{name}] Heal | " +
                        $"Progress: {progress:P0} | " +
                        $"Fill: {currentFill:F3} | " +
                        $"Time: {elapsed:F2}s",
                        this
                    );
                }

#endif

                if (progress >= 1f)
                {
                    break;
                }

                yield return null;
            }

            mainFill.fillAmount = target;
            delayedFill.fillAmount = target;

            animationCoroutine = null;

#if UNITY_EDITOR

            if (debugAnimation)
            {
                Debug.Log(
                    $"[{name}] Heal Animation hoàn thành.",
                    this
                );
            }

#endif
        }

        // Dừng hiệu ứng hiện tại.
        private void StopCurrentAnimation()
        {
            if (animationCoroutine == null)
            {
                return;
            }

            StopCoroutine(animationCoroutine);

            animationCoroutine = null;
        }

        // ==============================
        // HELPER METHODS
        // ==============================

        private float CalculateFill(int current, int max)
        {
            if (max <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01((float)current / max);
        }

        private void UpdateValueText(int current, int max)
        {
            valueText.text = $"{current} / {max}";
        }

        private bool ValidateReferences()
        {
            if (mainFill == null ||
                delayedFill == null ||
                valueText == null)
            {
                Debug.LogError(
                    $"[{nameof(StatBarUI)}] {name}: " +
                    "Chưa gán đầy đủ UI References.",
                    this
                );

                return false;
            }

            // [NEW] Kiểm tra loại Image.
            if (mainFill.type != Image.Type.Filled ||
                delayedFill.type != Image.Type.Filled)
            {
                Debug.LogError(
                    $"[{name}] Main Fill và Delayed Fill " +
                    "phải sử dụng Image Type Filled.",
                    this
                );

                return false;
            }

            return true;
        }

        // ==============================
        // UNITY LIFECYCLE
        // ==============================

        private void OnDisable()
        {
            StopCurrentAnimation();

#if UNITY_EDITOR

            if (autoTestCoroutine != null)
            {
                StopCoroutine(autoTestCoroutine);
                autoTestCoroutine = null;
            }

#endif

            if (!isInitialized)
            {
                return;
            }

            if (mainFill != null)
            {
                mainFill.fillAmount = targetFill;
            }

            if (delayedFill != null)
            {
                delayedFill.fillAmount = targetFill;
            }
        }

        // ==============================
        // EDITOR TESTING
        // ==============================

#if UNITY_EDITOR

        // [NEW] Khởi tạo tức thì.
        [ContextMenu("Test/00 - Initialize")]
        private void TestInitialize()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValueInstant(100, 100);
        }

        // [MODIFIED] Hồi đầy có animation.
        [ContextMenu("Test/01 - Full Heal")]
        private void TestFull()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(100, 100);
        }

        [ContextMenu("Test/02 - Take Damage")]
        private void TestTakeDamage()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(60, 100);
        }

        [ContextMenu("Test/03 - Take Heavy Damage")]
        private void TestHeavyDamage()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(15, 100);
        }

        [ContextMenu("Test/04 - Heal")]
        private void TestHeal()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(85, 100);
        }

        [ContextMenu("Test/05 - Empty")]
        private void TestEmpty()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(0, 100);
        }

        [ContextMenu("Test/06 - Zero Max Value")]
        private void TestZeroMaxValue()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            SetValue(0, 0);
        }

        // [NEW] Tự động kiểm thử toàn bộ animation.
        [ContextMenu("Test/07 - Auto Animation Test")]
        private void TestAutoAnimation()
        {
            if (!Application.isPlaying ||
                !isActiveAndEnabled)
            {
                Debug.LogWarning(
                    "Hãy chạy Play Mode và bật StatBarUI.",
                    this
                );

                return;
            }

            if (!ValidateReferences())
            {
                return;
            }

            if (autoTestCoroutine != null)
            {
                StopCoroutine(autoTestCoroutine);
            }

            autoTestCoroutine = StartCoroutine(
                AutoAnimationRoutine()
            );
        }

        // [NEW] Mô phỏng mất máu và hồi phục liên tục.
        private IEnumerator AutoAnimationRoutine()
        {
            Debug.Log("===== AUTO ANIMATION TEST START =====");

            SetValueInstant(100, 100);

            yield return new WaitForSecondsRealtime(1f);

            Debug.Log("Nhận sát thương: 100 → 15");

            SetValue(15, 100);

            yield return new WaitForSecondsRealtime(
                decreaseDelay + decreaseDuration + 1f
            );

            Debug.Log("Hồi phục: 15 → 85");

            SetValue(85, 100);

            yield return new WaitForSecondsRealtime(
                increaseDuration + 1f
            );

            Debug.Log("Nhận sát thương: 85 → 30");

            SetValue(30, 100);

            yield return new WaitForSecondsRealtime(
                decreaseDelay + decreaseDuration + 1f
            );

            Debug.Log("Hồi đầy: 30 → 100");

            SetValue(100, 100);

            yield return new WaitForSecondsRealtime(
                increaseDuration + 1f
            );

            Debug.Log("===== AUTO ANIMATION TEST END =====");

            autoTestCoroutine = null;
        }

#endif
    }
}