// [MODIFIED] NPCDialogueUIController.cs

using System;
using System.Collections.Generic;
using GiangHoKy.World;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GiangHoKy.UI.World
{
    public sealed class NPCDialogueUIController : MonoBehaviour
    {
        [Serializable]
        private sealed class NPCView
        {
            [SerializeField] private NPCDataSO npc;
            [SerializeField] private Button button;

            private UnityAction clickAction;

            public NPCDataSO NPC => npc;
            public Button Button => button;

            public bool IsValid()
            {
                return npc != null &&
                       npc.IsValid() &&
                       button != null;
            }

            // Liên kết công trình với NPC phụ trách.
            public void Bind(Action<NPCDataSO> callback)
            {
                clickAction = () => callback(npc);

                button.onClick.AddListener(clickAction);
            }

            public void Unbind()
            {
                if (clickAction == null)
                {
                    return;
                }

                button.onClick.RemoveListener(clickAction);

                clickAction = null;
            }

            // Hiển thị công trình thuộc Map hiện tại.
            public void Refresh(MapDataSO currentMap)
            {
                button.gameObject.SetActive(
                    ReferenceEquals(npc.Map, currentMap)
                );
            }
        }

        [Header("Map")]

        [SerializeField] private MapUIController mapUI;
        [SerializeField] private CanvasGroup interactionGroup;
        [SerializeField] private CanvasGroup footerGroup;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject combatPanel;

        [Header("Công trình và NPC")]

        [SerializeField] private NPCView[] npcViews;

        [Header("Cửa sổ hội thoại")]

        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Image portraitImage;
        [SerializeField] private TMP_Text npcNameText;
        [SerializeField] private TMP_Text npcTitleText;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private TMP_Text lineCounterText;

        [Header("Nút hội thoại")]

        [SerializeField] private Button nextButton;
        [SerializeField] private Button serviceButton;
        [SerializeField] private TMP_Text serviceButtonText;
        [SerializeField] private Button leaveButton;

        private MapRuntime world;
        private DialogueRuntime dialogue;

        private Sprite portraitPlaceholder;
        private Color portraitPlaceholderColor;

        private bool isInitialized;
        private bool isBound;

        public event Action<NPCDataSO, NPCService>
            OnServiceRequested;

        public bool IsDialogueOpen =>
            dialogue != null && dialogue.IsOpen;

        // Đợi MapUIController khởi tạo MapRuntime.
        private void Start()
        {
            if (!Initialize())
            {
                enabled = false;
                return;
            }

            Bind();
        }

        private void OnEnable()
        {
            if (isInitialized)
            {
                Bind();
            }
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void OnDestroy()
        {
            Unbind();

            OnServiceRequested = null;
        }

        private bool Initialize()
        {
            if (!ValidateReferences())
            {
                return false;
            }

            world = mapUI.Runtime;

            if (world == null)
            {
                Debug.LogError(
                    "[NPC UI] MapRuntime chưa được khởi tạo.",
                    this
                );

                return false;
            }

            portraitPlaceholder = portraitImage.sprite;
            portraitPlaceholderColor = portraitImage.color;

            isInitialized = true;

            return true;
        }

        // Kiểm tra cấu hình công trình và hội thoại.
        private bool ValidateReferences()
        {
            if (mapUI == null ||
                interactionGroup == null ||
                footerGroup == null ||
                inventoryPanel == null ||
                combatPanel == null ||
                dialoguePanel == null ||
                portraitImage == null ||
                npcNameText == null ||
                npcTitleText == null ||
                dialogueText == null ||
                lineCounterText == null ||
                nextButton == null ||
                serviceButton == null ||
                serviceButtonText == null ||
                leaveButton == null)
            {
                Debug.LogError(
                    "[NPC UI] Thiếu reference trong Inspector.",
                    this
                );

                return false;
            }

            if (npcViews == null || npcViews.Length == 0)
            {
                Debug.LogError(
                    "[NPC UI] Chưa cấu hình công trình.",
                    this
                );

                return false;
            }

            HashSet<string> ids = new HashSet<string>();
            HashSet<Button> buttons = new HashSet<Button>();

            for (int i = 0; i < npcViews.Length; i++)
            {
                NPCView view = npcViews[i];

                if (view == null || !view.IsValid())
                {
                    Debug.LogError(
                        $"[NPC UI] Element {i} không hợp lệ.",
                        this
                    );

                    return false;
                }

                if (!ids.Add(view.NPC.NpcId) ||
                    !buttons.Add(view.Button))
                {
                    Debug.LogError(
                        $"[NPC UI] Trùng NPC hoặc Button tại Element {i}.",
                        this
                    );

                    return false;
                }
            }

            return true;
        }

        // Đăng ký sự kiện khi giao diện hoạt động.
        private void Bind()
        {
            if (isBound || !isInitialized)
            {
                return;
            }

            dialogue = new DialogueRuntime(world);

            dialogue.OnDialogueChanged += RefreshDialogue;
            dialogue.OnDialogueClosed += HideDialogue;
            dialogue.OnServiceRequested += HandleServiceRequested;

            world.OnMapChanged += HandleMapChanged;

            foreach (NPCView view in npcViews)
            {
                view.Bind(HandleNPCClicked);
            }

            nextButton.onClick.AddListener(HandleNext);
            serviceButton.onClick.AddListener(HandleService);
            leaveButton.onClick.AddListener(HandleLeave);

            isBound = true;

            HideDialogue();
            RefreshNPCs();
        }

        // Giải phóng listener và runtime hội thoại.
        private void Unbind()
        {
            if (!isBound)
            {
                return;
            }

            world.OnMapChanged -= HandleMapChanged;

            foreach (NPCView view in npcViews)
            {
                view.Unbind();
            }

            nextButton.onClick.RemoveListener(HandleNext);
            serviceButton.onClick.RemoveListener(HandleService);
            leaveButton.onClick.RemoveListener(HandleLeave);

            dialogue.OnDialogueChanged -= RefreshDialogue;
            dialogue.OnDialogueClosed -= HideDialogue;
            dialogue.OnServiceRequested -= HandleServiceRequested;

            dialogue.Dispose();
            dialogue = null;

            isBound = false;

            HideDialogue();
        }

        private void RefreshNPCs()
        {
            foreach (NPCView view in npcViews)
            {
                view.Refresh(world.CurrentMap);
            }
        }

        private void HandleMapChanged(
            MapDataSO previousMap,
            MapDataSO currentMap)
        {
            RefreshNPCs();
        }

        // Click công trình để gặp NPC phụ trách.
        private void HandleNPCClicked(NPCDataSO npc)
        {
            if (!isBound ||
                inventoryPanel.activeInHierarchy ||
                combatPanel.activeInHierarchy ||
                dialogue.IsOpen)
            {
                return;
            }

            DialogueResult result = dialogue.TryStart(npc);

            if (result != DialogueResult.Success)
            {
                Debug.LogWarning(
                    $"[NPC UI] Không thể mở hội thoại: {result}",
                    this
                );
            }
        }

        // Cập nhật chân dung, lời thoại và lựa chọn.
        private void RefreshDialogue()
        {
            if (!IsDialogueOpen)
            {
                return;
            }

            NPCDataSO npc = dialogue.CurrentNPC;

            SetMapInteraction(false);

            dialoguePanel.SetActive(true);

            npcNameText.text = npc.NpcName;
            npcTitleText.text = npc.Title;
            dialogueText.text = dialogue.CurrentLine;

            lineCounterText.text =
                $"{dialogue.CurrentLineIndex + 1}/{npc.LineCount}";

            bool hasPortrait = npc.Portrait != null;

            portraitImage.sprite = hasPortrait
                ? npc.Portrait
                : portraitPlaceholder;

            portraitImage.color = hasPortrait
                ? Color.white
                : portraitPlaceholderColor;

            nextButton.gameObject.SetActive(
                !dialogue.IsLastLine
            );

            serviceButton.gameObject.SetActive(
                dialogue.CanSelectService
            );

            serviceButtonText.text = GetServiceLabel(npc.Service);
        }

        private void HideDialogue()
        {
            dialoguePanel.SetActive(false);

            SetMapInteraction(true);
        }

        // Khóa công trình, cổng và hành trang khi hội thoại.
        private void SetMapInteraction(bool available)
        {
            interactionGroup.interactable = available;
            interactionGroup.blocksRaycasts = available;

            footerGroup.interactable = available;
            footerGroup.blocksRaycasts = available;
        }

        private void HandleNext()
        {
            if (IsDialogueOpen)
            {
                dialogue.TryNext();
            }
        }

        private void HandleLeave()
        {
            if (IsDialogueOpen)
            {
                dialogue.TryCancel();
            }
        }

        private void HandleService()
        {
            if (IsDialogueOpen && dialogue.CanSelectService)
            {
                dialogue.TrySelectService();
            }
        }

        // Step 13F tiếp nhận yêu cầu chức năng.
        private void HandleServiceRequested(
            NPCDataSO npc,
            NPCService service)
        {
            Debug.Log(
                $"[NPC Service] {npc.NpcName} | {service}",
                this
            );

            OnServiceRequested?.Invoke(npc, service);
        }

        private static string GetServiceLabel(NPCService service)
        {
            switch (service)
            {
                case NPCService.Shop:
                    return "Thương Hội";

                case NPCService.Inventory:
                    return "Hành trang";

                case NPCService.Alchemy:
                    return "Luyện đan";

                case NPCService.Rest:
                    return "Nghỉ ngơi";

                case NPCService.Cultivation:
                    return "Tu luyện";

                default:
                    return string.Empty;
            }
        }
    }
}