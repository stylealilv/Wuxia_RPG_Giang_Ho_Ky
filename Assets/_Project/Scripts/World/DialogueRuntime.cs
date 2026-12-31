// [NEW] DialogueRuntime.cs

using System;

namespace GiangHoKy.World
{
    // Kết quả yêu cầu tương tác hội thoại.
    public enum DialogueResult
    {
        Success = 0,
        InvalidNPC = 1,
        WrongMap = 2,
        AlreadyOpen = 3,
        NotOpen = 4,
        LastLine = 5,
        NotLastLine = 6,
        NoService = 7,
        PlayerDead = 8,
        Busy = 9,
        Disposed = 10
    }

    // Quản lý một hội thoại tại một thời điểm.
    public sealed class DialogueRuntime : IDisposable
    {
        private readonly MapRuntime world;

        private bool isProcessing;
        private bool isDisposed;

        public NPCDataSO CurrentNPC { get; private set; }

        public int CurrentLineIndex { get; private set; } = -1;

        public bool IsOpen => CurrentNPC != null;

        public bool IsLastLine =>
            IsOpen &&
            CurrentLineIndex == CurrentNPC.LineCount - 1;

        public string CurrentLine =>
            IsOpen
                ? CurrentNPC.GetLine(CurrentLineIndex)
                : string.Empty;

        public bool CanSelectService =>
            IsLastLine &&
            CurrentNPC.HasService &&
            !world.Player.Stats.IsDead &&
            !world.IsTraveling &&
            !isDisposed;

        // UI đọc lại NPC và lời thoại hiện tại.
        public event Action OnDialogueChanged;

        // Thông báo kết thúc hội thoại.
        public event Action OnDialogueClosed;

        // Chuyển yêu cầu cho hệ thống chức năng tương ứng.
        public event Action<NPCDataSO, NPCService>
            OnServiceRequested;

        public DialogueRuntime(MapRuntime world)
        {
            this.world = world ??
                throw new ArgumentNullException(nameof(world));

            world.OnMapChanged += HandleMapChanged;
        }

        // Kiểm tra NPC trước khi mở hội thoại.
        public DialogueResult CanStart(NPCDataSO npc)
        {
            if (isDisposed)
            {
                return DialogueResult.Disposed;
            }

            if (isProcessing || world.IsTraveling)
            {
                return DialogueResult.Busy;
            }

            if (IsOpen)
            {
                return DialogueResult.AlreadyOpen;
            }

            if (npc == null || !npc.IsValid())
            {
                return DialogueResult.InvalidNPC;
            }

            if (world.Player.Stats.IsDead)
            {
                return DialogueResult.PlayerDead;
            }

            if (!ReferenceEquals(npc.Map, world.CurrentMap))
            {
                return DialogueResult.WrongMap;
            }

            return DialogueResult.Success;
        }

        // Bắt đầu tại lời thoại đầu tiên.
        public DialogueResult TryStart(NPCDataSO npc)
        {
            DialogueResult result = CanStart(npc);

            if (result != DialogueResult.Success)
            {
                return result;
            }

            isProcessing = true;

            try
            {
                CurrentNPC = npc;
                CurrentLineIndex = 0;

                OnDialogueChanged?.Invoke();

                return DialogueResult.Success;
            }
            finally
            {
                isProcessing = false;
            }
        }

        // Chuyển sang lời thoại tiếp theo.
        public DialogueResult TryNext()
        {
            DialogueResult result = ValidateOpenDialogue();

            if (result != DialogueResult.Success)
            {
                return result;
            }

            if (IsLastLine)
            {
                return DialogueResult.LastLine;
            }

            isProcessing = true;

            try
            {
                CurrentLineIndex++;

                OnDialogueChanged?.Invoke();

                return DialogueResult.Success;
            }
            finally
            {
                isProcessing = false;
            }
        }

        // Chọn chức năng sau khi đọc lời thoại cuối.
        public DialogueResult TrySelectService()
        {
            DialogueResult result = ValidateOpenDialogue();

            if (result != DialogueResult.Success)
            {
                return result;
            }

            if (!IsLastLine)
            {
                return DialogueResult.NotLastLine;
            }

            if (!CurrentNPC.HasService)
            {
                return DialogueResult.NoService;
            }

            isProcessing = true;

            try
            {
                NPCDataSO npc = CurrentNPC;
                NPCService service = npc.Service;

                // Đóng trước để tránh thực hiện chức năng hai lần.
                CloseInternal();

                // Kiểm tra lại nếu callback đóng làm thay đổi Map.
                if (isDisposed)
                {
                    return DialogueResult.Disposed;
                }

                if (!ReferenceEquals(npc.Map, world.CurrentMap))
                {
                    return DialogueResult.WrongMap;
                }

                if (world.Player.Stats.IsDead)
                {
                    return DialogueResult.PlayerDead;
                }

                OnServiceRequested?.Invoke(npc, service);

                return DialogueResult.Success;
            }
            finally
            {
                isProcessing = false;
            }
        }

        // Hủy hội thoại mà không thực hiện chức năng.
        public DialogueResult TryCancel()
        {
            if (isDisposed)
            {
                return DialogueResult.Disposed;
            }

            if (isProcessing)
            {
                return DialogueResult.Busy;
            }

            if (!IsOpen)
            {
                return DialogueResult.NotOpen;
            }

            isProcessing = true;

            try
            {
                CloseInternal();

                return DialogueResult.Success;
            }
            finally
            {
                isProcessing = false;
            }
        }

        private DialogueResult ValidateOpenDialogue()
        {
            if (isDisposed)
            {
                return DialogueResult.Disposed;
            }

            if (isProcessing || world.IsTraveling)
            {
                return DialogueResult.Busy;
            }

            if (!IsOpen)
            {
                return DialogueResult.NotOpen;
            }

            if (world.Player.Stats.IsDead)
            {
                return DialogueResult.PlayerDead;
            }

            if (!ReferenceEquals(
                    CurrentNPC.Map,
                    world.CurrentMap))
            {
                return DialogueResult.WrongMap;
            }

            return DialogueResult.Success;
        }

        // Xóa trạng thái trước khi phát event đóng.
        private void CloseInternal()
        {
            CurrentNPC = null;
            CurrentLineIndex = -1;

            OnDialogueClosed?.Invoke();
        }

        // Không giữ hội thoại thuộc khu vực cũ.
        private void HandleMapChanged(
            MapDataSO previousMap,
            MapDataSO currentMap)
        {
            if (isDisposed || !IsOpen)
            {
                return;
            }

            bool previousProcessing = isProcessing;

            isProcessing = true;

            try
            {
                CloseInternal();
            }
            finally
            {
                isProcessing = previousProcessing;
            }
        }

        // Kết thúc vòng đời và giải phóng event.
        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;

            world.OnMapChanged -= HandleMapChanged;

            CurrentNPC = null;
            CurrentLineIndex = -1;

            OnDialogueChanged = null;
            OnDialogueClosed = null;
            OnServiceRequested = null;
        }
    }
}