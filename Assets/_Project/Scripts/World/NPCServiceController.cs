// [NEW] NPCServiceController.cs

using GiangHoKy.Character;
using GiangHoKy.Combat;
using GiangHoKy.UI.Combat;
using GiangHoKy.UI.Inventory;
using GiangHoKy.World;
using TMPro;
using UnityEngine;

namespace GiangHoKy.UI.World
{
    public sealed class NPCServiceController : MonoBehaviour
    {
        [Header("Hệ thống")]

        [SerializeField] private PlayerSession playerSession;
        [SerializeField] private MapUIController mapUI;
        [SerializeField] private NPCDialogueUIController dialogueUI;

        [Header("Giao diện")]

        [SerializeField] private InventoryUIController inventoryUI;
        [SerializeField] private CombatUIController combatUI;
        [SerializeField] private TMP_Text feedbackText;

        private bool isBound;
        private bool isProcessing;

        private void OnEnable()
        {
            if (!ValidateReferences())
            {
                enabled = false;
                return;
            }

            Bind();
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // Kiểm tra cấu hình trước khi nhận yêu cầu.
        private bool ValidateReferences()
        {
            if (playerSession == null ||
                mapUI == null ||
                dialogueUI == null ||
                inventoryUI == null ||
                combatUI == null ||
                feedbackText == null)
            {
                Debug.LogError(
                    "[NPC Service] Thiếu reference trong Inspector.",
                    this
                );

                return false;
            }

            return true;
        }

        private void Bind()
        {
            if (isBound)
            {
                return;
            }

            dialogueUI.OnServiceRequested += HandleServiceRequested;

            isBound = true;
        }

        private void Unbind()
        {
            if (!isBound)
            {
                return;
            }

            if (dialogueUI != null)
            {
                dialogueUI.OnServiceRequested -= HandleServiceRequested;
            }

            isBound = false;
        }

        // Kiểm tra trạng thái trước khi thực thi chức năng.
        private bool CanUseService(
            NPCDataSO npc,
            NPCService service)
        {
            if (!isBound ||
                !isActiveAndEnabled ||
                !mapUI.isActiveAndEnabled ||
                !dialogueUI.isActiveAndEnabled)
            {
                return false;
            }

            if (npc == null ||
                !npc.IsValid() ||
                !npc.HasService ||
                npc.Service != service)
            {
                ShowFeedback(
                    "Dịch vụ NPC không hợp lệ.",
                    true
                );

                return false;
            }

            MapRuntime world = mapUI.Runtime;

            if (world == null ||
                world.IsTraveling ||
                !ReferenceEquals(npc.Map, world.CurrentMap))
            {
                ShowFeedback(
                    "Không thể sử dụng dịch vụ tại khu vực này.",
                    true
                );

                return false;
            }

            if (!playerSession.IsInitialized ||
                !ReferenceEquals(playerSession.Player, world.Player))
            {
                ShowFeedback(
                    "Dữ liệu nhân vật không đồng bộ.",
                    true
                );

                return false;
            }

            if (world.Player.Stats.IsDead)
            {
                ShowFeedback(
                    "Nhân vật đã tử trận.",
                    true
                );

                return false;
            }

            if (dialogueUI.IsDialogueOpen ||
                inventoryUI.IsOpen)
            {
                return false;
            }

            if (combatUI.gameObject.activeInHierarchy ||
                combatUI.IsProcessing ||
                combatUI.IsAwaitingContinue ||
                combatUI.HasPendingReward ||
                combatUI.State == CombatState.PlayerTurn ||
                combatUI.State == CombatState.EnemyTurn)
            {
                ShowFeedback(
                    "Không thể sử dụng dịch vụ khi đang chiến đấu.",
                    true
                );

                return false;
            }

            return true;
        }

        // Điều phối yêu cầu từ hội thoại NPC.
        private void HandleServiceRequested(
            NPCDataSO npc,
            NPCService service)
        {
            if (isProcessing)
            {
                return;
            }

            isProcessing = true;

            try
            {
                if (!CanUseService(npc, service))
                {
                    return;
                }

                switch (service)
                {
                    case NPCService.Inventory:
                        OpenInventory();
                        break;

                    case NPCService.Rest:
                        Rest();
                        break;

                    case NPCService.Shop:
                        ShowFeedback(
                            "Thương Hội hiện chưa mở giao dịch.",
                            false
                        );
                        break;

                    case NPCService.Alchemy:
                        ShowFeedback(
                            "Luyện Đan Các hiện chưa mở lò.",
                            false
                        );
                        break;

                    case NPCService.Cultivation:
                        ShowFeedback(
                            "Tu Luyện Điện hiện chưa mở cửa.",
                            false
                        );
                        break;

                    default:
                        ShowFeedback(
                            "Chức năng chưa khả dụng.",
                            true
                        );
                        break;
                }
            }
            finally
            {
                isProcessing = false;
            }
        }

        // Sử dụng chung hành trang của phiên chơi.
        private void OpenInventory()
        {
            if (inventoryUI.IsOpen)
            {
                return;
            }

            inventoryUI.Open();

            if (!inventoryUI.IsOpen)
            {
                ShowFeedback(
                    "Không thể mở hành trang.",
                    true
                );

                return;
            }

            ShowFeedback(
                "Đã mở hành trang tại Nội Các.",
                false
            );
        }

        // Nghỉ ngơi miễn phí tại Nghênh Khách Đình.
        private void Rest()
        {
            CharacterStats stats = mapUI.Runtime.Player.Stats;

            if (stats.IsDead)
            {
                return;
            }

            if (stats.CurrentHP >= stats.MaxHP &&
                stats.CurrentMP >= stats.MaxMP)
            {
                ShowFeedback(
                    "Sinh lực và nội lực đã đầy.",
                    false
                );

                return;
            }

            int previousHP = stats.CurrentHP;
            int previousMP = stats.CurrentMP;

            stats.RestoreFull();

            int restoredHP = stats.CurrentHP - previousHP;
            int restoredMP = stats.CurrentMP - previousMP;

            ShowFeedback(
                $"Đã nghỉ ngơi miễn phí. " +
                $"Hồi {restoredHP} HP và {restoredMP} MP.",
                false
            );
        }

        // Hiển thị phản hồi trên MapFooter.
        private void ShowFeedback(string message, bool warning)
        {
            feedbackText.text = message;

            feedbackText.color = warning
                ? new Color32(255, 145, 125, 255)
                : new Color32(216, 182, 117, 255);
        }

#if UNITY_EDITOR

        // Chỉ sử dụng để kiểm thử nghỉ ngơi trong Play Mode.
        [ContextMenu("Test/01 - Reduce HP and MP")]
        private void TestReduceHPAndMP()
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterStats stats = mapUI.Runtime.Player.Stats;

            int damage = Mathf.Min(
                100,
                Mathf.Max(0, stats.CurrentHP - 1)
            );

            int manaCost = Mathf.Min(30, stats.CurrentMP);

            stats.TakeDamage(damage);
            stats.TrySpendMP(manaCost);

            PrintStats();
        }

        [ContextMenu("Test/02 - Reduce HP Only")]
        private void TestReduceHPOnly()
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterStats stats = mapUI.Runtime.Player.Stats;

            int damage = Mathf.Min(
                100,
                Mathf.Max(0, stats.CurrentHP - 1)
            );

            stats.TakeDamage(damage);

            PrintStats();
        }

        [ContextMenu("Test/03 - Reduce MP Only")]
        private void TestReduceMPOnly()
        {
            if (!CanRunTest())
            {
                return;
            }

            CharacterStats stats = mapUI.Runtime.Player.Stats;

            stats.TrySpendMP(
                Mathf.Min(30, stats.CurrentMP)
            );

            PrintStats();
        }

        [ContextMenu("Test/04 - Print Player Stats")]
        private void TestPrintPlayerStats()
        {
            if (CanRunTest())
            {
                PrintStats();
            }
        }

        private bool CanRunTest()
        {
            if (!Application.isPlaying ||
                !isActiveAndEnabled ||
                !isBound ||
                isProcessing ||
                mapUI.Runtime == null ||
                mapUI.Runtime.IsTraveling ||
                !playerSession.IsInitialized ||
                !ReferenceEquals(
                    playerSession.Player,
                    mapUI.Runtime.Player) ||
                mapUI.Runtime.Player.Stats.IsDead ||
                dialogueUI.IsDialogueOpen ||
                inventoryUI.IsOpen ||
                combatUI.gameObject.activeInHierarchy ||
                combatUI.IsProcessing ||
                combatUI.IsAwaitingContinue ||
                combatUI.HasPendingReward ||
                combatUI.State == CombatState.PlayerTurn ||
                combatUI.State == CombatState.EnemyTurn)
            {
                Debug.LogWarning(
                    "[NPC Service Test] Trạng thái không hợp lệ.",
                    this
                );

                return false;
            }

            return true;
        }

        private void PrintStats()
        {
            CharacterStats stats = mapUI.Runtime.Player.Stats;

            Debug.Log(
                $"[NPC Service Test] " +
                $"HP: {stats.CurrentHP}/{stats.MaxHP} | " +
                $"MP: {stats.CurrentMP}/{stats.MaxMP}",
                this
            );
        }

#endif
    }
}