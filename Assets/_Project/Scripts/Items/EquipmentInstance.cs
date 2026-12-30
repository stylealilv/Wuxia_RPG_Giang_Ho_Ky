// [NEW] EquipmentInstance.cs

using System;

namespace GiangHoKy.Items
{
    // Dữ liệu runtime của một món trang bị cụ thể.
    public sealed class EquipmentInstance
    {
        // ==============================
        // CONSTANTS
        // ==============================

        public const int MinEnhancementLevel = 0;

        public const int MaxEnhancementLevel = 5;

        // ==============================
        // PUBLIC PROPERTIES
        // ==============================

        // ID riêng của từng món trang bị.
        public string InstanceId { get; }

        // Cấu hình trang bị dùng chung.
        public EquipmentDataSO Data { get; }

        // ID của loại trang bị.
        public string ItemId => Data.ItemId;

        // Vị trí trang bị.
        public EquipmentSlot EquipmentSlot =>
            Data.EquipmentSlot;

        // Cấp cường hóa hiện tại.
        public int EnhancementLevel { get; private set; }

        // Kiểm tra đã đạt cấp cường hóa tối đa.
        public bool IsMaxEnhanced =>
            EnhancementLevel >= MaxEnhancementLevel;

        // Kiểm tra khả năng tăng thêm một cấp.
        public bool CanEnhance => !IsMaxEnhanced;

        // ==============================
        // CONSTRUCTOR
        // ==============================

        // Chỉ khởi tạo sau khi dữ liệu đã được kiểm tra.
        private EquipmentInstance(
            EquipmentDataSO data,
            string instanceId,
            int enhancementLevel)
        {
            Data = data;

            InstanceId = instanceId;

            EnhancementLevel = enhancementLevel;
        }

        // ==============================
        // CREATE
        // ==============================

        // Tạo một món trang bị mới với ID riêng và cấp +0.
        public static bool TryCreate(
            EquipmentDataSO data,
            out EquipmentInstance instance)
        {
            instance = null;

            if (data == null || !data.IsValid())
            {
                return false;
            }

            string instanceId =
                Guid.NewGuid().ToString("N");

            instance = new EquipmentInstance(
                data,
                instanceId,
                MinEnhancementLevel
            );

            return true;
        }

        // ==============================
        // RESTORE
        // ==============================

        // Khôi phục trang bị từ dữ liệu đã lưu.
        public static bool TryRestore(
            EquipmentDataSO data,
            string instanceId,
            int enhancementLevel,
            out EquipmentInstance instance)
        {
            instance = null;

            if (data == null || !data.IsValid())
            {
                return false;
            }

            if (!IsInstanceIdValid(instanceId))
            {
                return false;
            }

            if (!IsEnhancementLevelValid(enhancementLevel))
            {
                return false;
            }

            instance = new EquipmentInstance(
                data,
                instanceId,
                enhancementLevel
            );

            return true;
        }

        // ==============================
        // ENHANCEMENT
        // ==============================

        // Tăng một cấp cường hóa khi chưa đạt giới hạn.
        public bool TryEnhance()
        {
            if (!CanEnhance)
            {
                return false;
            }

            EnhancementLevel++;

            return true;
        }

        // ==============================
        // VALIDATION
        // ==============================

        // Kiểm tra định dạng ID của từng món trang bị.
        private static bool IsInstanceIdValid(
            string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
            {
                return false;
            }

            if (!Guid.TryParseExact(
                    instanceId,
                    "N",
                    out Guid guid))
            {
                return false;
            }

            if (guid == Guid.Empty)
            {
                return false;
            }

            return instanceId == guid.ToString("N");
        }

        // Kiểm tra cấp cường hóa trong phạm vi cho phép.
        private static bool IsEnhancementLevelValid(
            int enhancementLevel)
        {
            return enhancementLevel >= MinEnhancementLevel &&
                   enhancementLevel <= MaxEnhancementLevel;
        }
    }
}