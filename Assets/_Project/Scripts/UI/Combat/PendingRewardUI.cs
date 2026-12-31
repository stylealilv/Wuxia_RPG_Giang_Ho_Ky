// [NEW] PendingRewardUI.cs

using GiangHoKy.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace GiangHoKy.UI.Combat
{
    // Quản lý giao diện phần thưởng đang chờ nhận.
    public sealed class PendingRewardUI : MonoBehaviour
    {
        [Header("Combat References")]
        [SerializeField]
        private CombatUIController combatController;

        [SerializeField]
        private CombatResultUI combatResultUI;

        [Header("Cửa sổ kết quả")]
        [SerializeField]
        private GameObject resultPanel;

        [SerializeField]
        private CanvasGroup resultCanvasGroup;

        [Header("Nút thao tác")]
        [SerializeField]
        private Button claimLaterButton;

        [SerializeField]
        private Button pendingRewardButton;

        private bool isInitialized;
        private bool isDeferred;

        public bool IsDeferred =>
            isDeferred &&
            combatController != null &&
            combatController.HasPendingReward;

        private void Awake()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            isInitialized = true;

            claimLaterButton.gameObject.SetActive(false);
            pendingRewardButton.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (!isInitialized)
            {
                return;
            }

            claimLaterButton.onClick.AddListener(
                HandleClaimLater
            );

            pendingRewardButton.onClick.AddListener(
                HandleOpenPendingReward
            );

            combatResultUI.OnContinueRequested +=
                HandleContinueRequested;

            Canvas.willRenderCanvases += RefreshBeforeRender;

            Refresh();
        }

        private void OnDisable()
        {
            if (!isInitialized)
            {
                return;
            }

            Canvas.willRenderCanvases -= RefreshBeforeRender;

            if (claimLaterButton != null)
            {
                claimLaterButton.onClick.RemoveListener(
                    HandleClaimLater
                );
            }

            if (pendingRewardButton != null)
            {
                pendingRewardButton.onClick.RemoveListener(
                    HandleOpenPendingReward
                );
            }

            if (combatResultUI != null)
            {
                combatResultUI.OnContinueRequested -=
                    HandleContinueRequested;
            }

            // Giữ trạng thái nhận sau khi CombatPanel bị tắt.
            // Khôi phục CanvasGroup để không ảnh hưởng lần bật lại.
            SetResultVisibility(true);

            if (claimLaterButton != null)
            {
                claimLaterButton.gameObject.SetActive(false);
            }

            if (pendingRewardButton != null)
            {
                pendingRewardButton.gameObject.SetActive(false);
            }
        }

        // Kiểm tra reference và quan hệ Hierarchy.
        private bool ValidateReferences()
        {
            if (combatController == null ||
                combatResultUI == null ||
                resultPanel == null ||
                resultCanvasGroup == null ||
                claimLaterButton == null ||
                pendingRewardButton == null)
            {
                Debug.LogError(
                    "[PendingRewardUI] Thiếu reference.",
                    this
                );

                return false;
            }

            if (resultCanvasGroup.gameObject != resultPanel)
            {
                Debug.LogError(
                    "[PendingRewardUI] CanvasGroup phải nằm trên CombatResultPanel.",
                    this
                );

                return false;
            }

            if (claimLaterButton == pendingRewardButton)
            {
                Debug.LogError(
                    "[PendingRewardUI] Hai Button không được trùng nhau.",
                    this
                );

                return false;
            }

            if (!claimLaterButton.transform.IsChildOf(
                    resultPanel.transform))
            {
                Debug.LogError(
                    "[PendingRewardUI] ClaimLaterButton phải nằm trong ResultPanel.",
                    this
                );

                return false;
            }

            if (pendingRewardButton.transform.IsChildOf(
                    resultPanel.transform))
            {
                Debug.LogError(
                    "[PendingRewardUI] PendingRewardButton phải nằm ngoài ResultPanel.",
                    this
                );

                return false;
            }

            return true;
        }

        // Kiểm tra có kết quả chiến thắng đang chờ nhận.
        private bool CanDeferReward()
        {
            return combatController.State == CombatState.Victory &&
                   combatController.IsAwaitingContinue &&
                   combatController.HasPendingReward &&
                   combatResultUI.IsVisible &&
                   resultPanel.activeInHierarchy;
        }

        // Tạm ẩn kết quả, giữ nguyên dữ liệu giao dịch.
        private void HandleClaimLater()
        {
            if (!CanDeferReward() || isDeferred)
            {
                return;
            }

            isDeferred = true;

            Refresh();
        }

        // Mở lại chính cửa sổ kết quả đang được giữ.
        private void HandleOpenPendingReward()
        {
            if (!isDeferred || !CanDeferReward())
            {
                return;
            }

            isDeferred = false;

            Refresh();
        }

        // Đồng bộ sau thao tác Nhận lại hoặc Tiếp tục.
        private void HandleContinueRequested(CombatState result)
        {
            if (result != CombatState.Victory ||
                !combatController.HasPendingReward)
            {
                isDeferred = false;
            }

            Refresh();
        }

        // Đồng bộ trạng thái hiển thị sau khi Controller render.
        private void RefreshBeforeRender()
        {
            if (!isInitialized ||
                !isActiveAndEnabled)
            {
                return;
            }

            Refresh();
        }

        // Chỉ thay đổi UI khi trạng thái thực tế thay đổi.
        private void Refresh()
        {
            bool hasPendingReward =
                combatController.HasPendingReward;

            if (!hasPendingReward)
            {
                isDeferred = false;
            }

            bool canDefer = CanDeferReward();

            bool showClaimLater =
                canDefer && !isDeferred;

            bool showPendingButton =
                canDefer && isDeferred;

            SetActiveIfChanged(
                claimLaterButton.gameObject,
                showClaimLater
            );

            SetActiveIfChanged(
                pendingRewardButton.gameObject,
                showPendingButton
            );

            SetResultVisibility(!showPendingButton);
        }

        // Ẩn giao diện mà không xóa dữ liệu CombatResultUI.
        private void SetResultVisibility(bool visible)
        {
            if (resultCanvasGroup == null)
            {
                return;
            }

            float targetAlpha = visible ? 1f : 0f;

            if (resultCanvasGroup.alpha != targetAlpha)
            {
                resultCanvasGroup.alpha = targetAlpha;
            }

            if (resultCanvasGroup.interactable != visible)
            {
                resultCanvasGroup.interactable = visible;
            }

            if (resultCanvasGroup.blocksRaycasts != visible)
            {
                resultCanvasGroup.blocksRaycasts = visible;
            }
        }

        private static void SetActiveIfChanged(
            GameObject target,
            bool active)
        {
            if (target.activeSelf != active)
            {
                target.SetActive(active);
            }
        }

#if UNITY_EDITOR

        [ContextMenu("Test/01 - Print Pending Reward Status")]
        private void TestPrintStatus()
        {
            if (!Application.isPlaying || !isInitialized)
            {
                return;
            }

            Debug.Log(
                $"[Pending Reward]\n" +
                $"State: {combatController.State}\n" +
                $"Awaiting Continue: {combatController.IsAwaitingContinue}\n" +
                $"Pending: {combatController.HasPendingReward}\n" +
                $"Claimed: {combatController.IsRewardClaimed}\n" +
                $"Deferred: {IsDeferred}\n" +
                $"Result Alpha: {resultCanvasGroup.alpha}\n" +
                $"Blocks Raycasts: {resultCanvasGroup.blocksRaycasts}",
                this
            );
        }

#endif
    }
}