// [NEW] NPCDataSO.cs

using UnityEngine;

namespace GiangHoKy.World
{
    // Chức năng chính của NPC.
    public enum NPCService
    {
        None = 0,
        Shop = 1,
        Inventory = 2,
        Alchemy = 3,
        Rest = 4,
        Cultivation = 5
    }

    [CreateAssetMenu(
        fileName = "NewNPCData",
        menuName = "Giang Ho Ky/World/NPC Data")]
    public sealed class NPCDataSO : ScriptableObject
    {
        [Header("Thông tin NPC")]

        [SerializeField]
        private string npcId;

        [SerializeField]
        private string npcName;

        [SerializeField]
        private string title;

        [SerializeField]
        [TextArea(2, 4)]
        private string description;

        [Header("Khu vực")]

        [SerializeField]
        private MapDataSO map;

        [Header("Hình ảnh")]

        [SerializeField]
        private Sprite characterSprite;

        [SerializeField]
        private Sprite portrait;

        [Header("Chức năng")]

        [SerializeField]
        private NPCService service;

        [Header("Hội thoại")]

        [SerializeField]
        [TextArea(2, 5)]
        private string[] dialogueLines = new string[1];

        public string NpcId => npcId;

        public string NpcName => npcName;

        public string Title => title;

        public string Description => description;

        public MapDataSO Map => map;

        public Sprite CharacterSprite => characterSprite;

        public Sprite Portrait => portrait;

        public NPCService Service => service;

        public int LineCount =>
            dialogueLines != null ? dialogueLines.Length : 0;

        public bool HasService => service != NPCService.None;

        // Lấy lời thoại theo vị trí.
        public string GetLine(int index)
        {
            if (index < 0 || index >= LineCount)
            {
                return string.Empty;
            }

            return dialogueLines[index];
        }

        // Kiểm tra toàn bộ cấu hình NPC.
        public bool IsValid()
        {
            if (!IsValidId(npcId) ||
                string.IsNullOrWhiteSpace(npcName) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                return false;
            }

            if (map == null || !map.IsValid())
            {
                return false;
            }

            if (!System.Enum.IsDefined(
                    typeof(NPCService),
                    service))
            {
                return false;
            }

            if (LineCount == 0)
            {
                return false;
            }

            foreach (string line in dialogueLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    return false;
                }
            }

            return true;
        }

        // ID ổn định, không phụ thuộc tên hiển thị.
        private static bool IsValidId(string id)
        {
            if (string.IsNullOrWhiteSpace(id) ||
                !id.StartsWith(
                    "npc_",
                    System.StringComparison.Ordinal) ||
                id.Length <= 4)
            {
                return false;
            }

            foreach (char character in id)
            {
                bool isLetter =
                    character >= 'a' && character <= 'z';

                bool isNumber =
                    character >= '0' && character <= '9';

                if (!isLetter &&
                    !isNumber &&
                    character != '_')
                {
                    return false;
                }
            }

            return true;
        }

        // Kiểm tra trực tiếp trong Inspector.
        [ContextMenu("Validate NPC Data")]
        private void ValidateNPCData()
        {
            if (!IsValid())
            {
                Debug.LogError(
                    $"[FAIL] NPC không hợp lệ: {name}",
                    this
                );

                return;
            }

            Debug.Log(
                $"[PASS] {NpcName} | " +
                $"ID: {NpcId} | " +
                $"Map: {Map.MapName} | " +
                $"Service: {Service} | " +
                $"Lines: {LineCount}",
                this
            );
        }
    }
}