// [NEW] EquipmentInstanceTester.cs

using System;
using GiangHoKy.Items;
using UnityEngine;

namespace GiangHoKy.Testing
{
    public class EquipmentInstanceTester : MonoBehaviour
    {
        // ==============================
        // TEST SETTINGS
        // ==============================

        [Header("Dữ liệu kiểm thử")]

        [SerializeField]
        private EquipmentDataSO weaponData;

        [SerializeField]
        private EquipmentDataSO armorData;

        [SerializeField]
        private EquipmentDataSO accessoryData;

        [Header("Cấu hình kiểm thử")]

        [SerializeField]
        private bool showPassedTests = true;

        // ==============================
        // TEST RESULTS
        // ==============================

        private int passedTests;

        private int totalTests;

        // ==============================
        // RUN ALL TESTS
        // ==============================

        // Chạy toàn bộ kiểm thử EquipmentInstance.
        [ContextMenu("Run Equipment Instance Tests")]
        private void RunEquipmentInstanceTests()
        {
            passedTests = 0;

            totalTests = 0;

            Debug.Log(
                "===== EQUIPMENT INSTANCE TEST START =====",
                this
            );

            if (!ValidateTestData())
            {
                Debug.LogError(
                    "Dữ liệu kiểm thử chưa hợp lệ. " +
                    "Hãy kiểm tra Inspector.",
                    this
                );

                PrintSummary();

                return;
            }

            TestCreation();

            TestIndependentInstances();

            TestEquipmentSlots();

            TestEnhancement();

            TestRestore();

            TestInvalidCreation();

            TestInvalidRestore();

            PrintSummary();
        }

        // ==============================
        // GROUP A - TEST DATA
        // ==============================

        // Kiểm tra các asset được gán trong Inspector.
        private bool ValidateTestData()
        {
            bool weaponValid =
                weaponData != null &&
                weaponData.IsValid() &&
                weaponData.EquipmentSlot ==
                    EquipmentSlot.Weapon;

            bool armorValid =
                armorData != null &&
                armorData.IsValid() &&
                armorData.EquipmentSlot ==
                    EquipmentSlot.Armor;

            bool accessoryValid =
                accessoryData != null &&
                accessoryData.IsValid() &&
                accessoryData.EquipmentSlot ==
                    EquipmentSlot.Accessory;

            Check(
                weaponValid,
                "A01 - Dữ liệu vũ khí hợp lệ"
            );

            Check(
                armorValid,
                "A02 - Dữ liệu áo giáp hợp lệ"
            );

            Check(
                accessoryValid,
                "A03 - Dữ liệu phụ kiện hợp lệ"
            );

            return weaponValid &&
                   armorValid &&
                   accessoryValid;
        }

        // ==============================
        // GROUP B - CREATION
        // ==============================

        // Kiểm tra khởi tạo trang bị mới.
        private void TestCreation()
        {
            bool created = EquipmentInstance.TryCreate(
                weaponData,
                out EquipmentInstance instance
            );

            Check(
                created && instance != null,
                "B01 - Tạo trang bị thành công"
            );

            if (!created || instance == null)
            {
                return;
            }

            Check(
                instance.Data == weaponData,
                "B02 - Giữ đúng tham chiếu EquipmentDataSO"
            );

            Check(
                instance.ItemId == weaponData.ItemId,
                "B03 - ItemId khớp với dữ liệu gốc"
            );

            Check(
                Guid.TryParseExact(
                    instance.InstanceId,
                    "N",
                    out Guid guid
                ) &&
                guid != Guid.Empty &&
                guid.ToString("N") == instance.InstanceId,
                "B04 - InstanceId hợp lệ"
            );

            Check(
                instance.EnhancementLevel == 0,
                "B05 - Cấp cường hóa ban đầu bằng 0"
            );

            Check(
                instance.CanEnhance,
                "B06 - Trang bị mới có thể cường hóa"
            );

            Check(
                !instance.IsMaxEnhanced,
                "B07 - Trang bị mới chưa đạt cấp tối đa"
            );
        }

        // ==============================
        // GROUP C - INDEPENDENT INSTANCES
        // ==============================

        // Kiểm tra hai trang bị cùng loại hoạt động độc lập.
        private void TestIndependentInstances()
        {
            int originalAttackBonus =
                weaponData.AttackBonus;

            bool createdA = EquipmentInstance.TryCreate(
                weaponData,
                out EquipmentInstance instanceA
            );

            bool createdB = EquipmentInstance.TryCreate(
                weaponData,
                out EquipmentInstance instanceB
            );

            Check(
                createdA &&
                createdB &&
                instanceA != null &&
                instanceB != null,
                "C01 - Tạo hai trang bị cùng loại"
            );

            if (instanceA == null || instanceB == null)
            {
                return;
            }

            Check(
                !ReferenceEquals(instanceA, instanceB),
                "C02 - Hai đối tượng runtime độc lập"
            );

            Check(
                instanceA.InstanceId != instanceB.InstanceId,
                "C03 - Hai InstanceId khác nhau"
            );

            Check(
                instanceA.ItemId == instanceB.ItemId,
                "C04 - Hai trang bị cùng ItemId"
            );

            Check(
                instanceA.Data == instanceB.Data,
                "C05 - Dùng chung EquipmentDataSO"
            );

            bool enhancedA = instanceA.TryEnhance();

            Check(
                enhancedA &&
                instanceA.EnhancementLevel == 1,
                "C06 - Trang bị A được cường hóa lên +1"
            );

            Check(
                instanceB.EnhancementLevel == 0,
                "C07 - Trang bị B vẫn giữ cấp +0"
            );

            Check(
                weaponData.AttackBonus ==
                    originalAttackBonus,
                "C08 - Chỉ số asset gốc không thay đổi"
            );
        }

        // ==============================
        // GROUP D - EQUIPMENT SLOTS
        // ==============================

        // Kiểm tra vị trí trang bị.
        private void TestEquipmentSlots()
        {
            bool weaponCreated =
                EquipmentInstance.TryCreate(
                    weaponData,
                    out EquipmentInstance weapon
                );

            bool armorCreated =
                EquipmentInstance.TryCreate(
                    armorData,
                    out EquipmentInstance armor
                );

            bool accessoryCreated =
                EquipmentInstance.TryCreate(
                    accessoryData,
                    out EquipmentInstance accessory
                );

            Check(
                weaponCreated &&
                weapon != null &&
                weapon.EquipmentSlot ==
                    EquipmentSlot.Weapon,
                "D01 - Đúng vị trí Weapon"
            );

            Check(
                armorCreated &&
                armor != null &&
                armor.EquipmentSlot ==
                    EquipmentSlot.Armor,
                "D02 - Đúng vị trí Armor"
            );

            Check(
                accessoryCreated &&
                accessory != null &&
                accessory.EquipmentSlot ==
                    EquipmentSlot.Accessory,
                "D03 - Đúng vị trí Accessory"
            );
        }

        // ==============================
        // GROUP E - ENHANCEMENT
        // ==============================

        // Kiểm tra cường hóa và giới hạn cấp +5.
        private void TestEnhancement()
        {
            bool created = EquipmentInstance.TryCreate(
                weaponData,
                out EquipmentInstance instance
            );

            Check(
                created && instance != null,
                "E01 - Tạo trang bị để kiểm tra cường hóa"
            );

            if (!created || instance == null)
            {
                return;
            }

            string originalInstanceId =
                instance.InstanceId;

            for (int level = 1; level <= 5; level++)
            {
                bool enhanced = instance.TryEnhance();

                Check(
                    enhanced &&
                    instance.EnhancementLevel == level,
                    $"E0{level + 1} - Cường hóa lên +{level}"
                );
            }

            Check(
                instance.IsMaxEnhanced,
                "E07 - Nhận diện cấp tối đa +5"
            );

            Check(
                !instance.CanEnhance,
                "E08 - Không thể tiếp tục cường hóa"
            );

            bool extraEnhancement =
                instance.TryEnhance();

            Check(
                !extraEnhancement,
                "E09 - Từ chối cường hóa vượt +5"
            );

            Check(
                instance.EnhancementLevel == 5,
                "E10 - Giữ nguyên cấp +5 sau khi bị từ chối"
            );

            Check(
                instance.InstanceId == originalInstanceId,
                "E11 - Cường hóa không làm thay đổi ID"
            );
        }

        // ==============================
        // GROUP F - RESTORE
        // ==============================

        // Kiểm tra khôi phục trang bị từ dữ liệu đã lưu.
        private void TestRestore()
        {
            string savedInstanceId =
                Guid.NewGuid().ToString("N");

            bool restored = EquipmentInstance.TryRestore(
                armorData,
                savedInstanceId,
                3,
                out EquipmentInstance instance
            );

            Check(
                restored && instance != null,
                "F01 - Khôi phục trang bị cấp +3"
            );

            if (!restored || instance == null)
            {
                return;
            }

            Check(
                instance.InstanceId == savedInstanceId,
                "F02 - Giữ nguyên InstanceId đã lưu"
            );

            Check(
                instance.Data == armorData &&
                instance.ItemId == armorData.ItemId,
                "F03 - Khôi phục đúng loại trang bị"
            );

            Check(
                instance.EnhancementLevel == 3,
                "F04 - Giữ đúng cấp cường hóa +3"
            );

            Check(
                instance.TryEnhance() &&
                instance.EnhancementLevel == 4,
                "F05 - Tiếp tục cường hóa sau khôi phục"
            );

            bool restoredMin =
                EquipmentInstance.TryRestore(
                    weaponData,
                    Guid.NewGuid().ToString("N"),
                    0,
                    out EquipmentInstance minInstance
                );

            Check(
                restoredMin &&
                minInstance != null &&
                minInstance.EnhancementLevel == 0,
                "F06 - Khôi phục cấp tối thiểu +0"
            );

            bool restoredMax =
                EquipmentInstance.TryRestore(
                    accessoryData,
                    Guid.NewGuid().ToString("N"),
                    5,
                    out EquipmentInstance maxInstance
                );

            Check(
                restoredMax &&
                maxInstance != null &&
                maxInstance.IsMaxEnhanced &&
                !maxInstance.CanEnhance,
                "F07 - Khôi phục cấp tối đa +5"
            );
        }

        // ==============================
        // GROUP G - INVALID CREATION
        // ==============================

        // Kiểm tra tạo trang bị với dữ liệu không hợp lệ.
        private void TestInvalidCreation()
        {
            bool created = EquipmentInstance.TryCreate(
                null,
                out EquipmentInstance nullInstance
            );

            Check(
                !created && nullInstance == null,
                "G01 - Từ chối EquipmentDataSO null"
            );

            EquipmentDataSO invalidData =
                ScriptableObject.CreateInstance<
                    EquipmentDataSO>();

            try
            {
                bool invalidCreated =
                    EquipmentInstance.TryCreate(
                        invalidData,
                        out EquipmentInstance invalidInstance
                    );

                Check(
                    !invalidCreated &&
                    invalidInstance == null,
                    "G02 - Từ chối cấu hình trang bị rỗng"
                );

                bool invalidRestored =
                    EquipmentInstance.TryRestore(
                        invalidData,
                        Guid.NewGuid().ToString("N"),
                        0,
                        out EquipmentInstance restoredInstance
                    );

                Check(
                    !invalidRestored &&
                    restoredInstance == null,
                    "G03 - Từ chối khôi phục từ cấu hình rỗng"
                );
            }
            finally
            {
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(invalidData);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(
                        invalidData
                    );
                }
            }
        }

        // ==============================
        // GROUP H - INVALID RESTORE
        // ==============================

        // Kiểm tra dữ liệu khôi phục không hợp lệ.
        private void TestInvalidRestore()
        {
            string validId =
                Guid.NewGuid().ToString("N");

            CheckRestoreRejected(
                null,
                validId,
                0,
                "H01 - Từ chối dữ liệu trang bị null"
            );

            CheckRestoreRejected(
                weaponData,
                null,
                0,
                "H02 - Từ chối InstanceId null"
            );

            CheckRestoreRejected(
                weaponData,
                string.Empty,
                0,
                "H03 - Từ chối InstanceId rỗng"
            );

            CheckRestoreRejected(
                weaponData,
                "   ",
                0,
                "H04 - Từ chối InstanceId chỉ có khoảng trắng"
            );

            CheckRestoreRejected(
                weaponData,
                "invalid_id",
                0,
                "H05 - Từ chối InstanceId sai định dạng"
            );

            CheckRestoreRejected(
                weaponData,
                Guid.Empty.ToString("N"),
                0,
                "H06 - Từ chối Guid.Empty"
            );

            CheckRestoreRejected(
                weaponData,
                Guid.NewGuid().ToString("D"),
                0,
                "H07 - Từ chối GUID có dấu gạch ngang"
            );

            CheckRestoreRejected(
                weaponData,
                "ABCDEFABCDEFABCDEFABCDEFABCDEFAB",
                0,
                "H08 - Từ chối GUID viết hoa"
            );

            CheckRestoreRejected(
                weaponData,
                validId,
                -1,
                "H09 - Từ chối cấp cường hóa âm"
            );

            CheckRestoreRejected(
                weaponData,
                validId,
                6,
                "H10 - Từ chối cấp cường hóa vượt +5"
            );
        }

        // ==============================
        // TEST HELPERS
        // ==============================

        // Kiểm tra thao tác khôi phục bị từ chối an toàn.
        private void CheckRestoreRejected(
            EquipmentDataSO data,
            string instanceId,
            int enhancementLevel,
            string testName)
        {
            bool restored = EquipmentInstance.TryRestore(
                data,
                instanceId,
                enhancementLevel,
                out EquipmentInstance instance
            );

            Check(
                !restored && instance == null,
                testName
            );
        }

        // Ghi nhận kết quả của từng bài kiểm thử.
        private void Check(bool condition, string testName)
        {
            totalTests++;

            if (condition)
            {
                passedTests++;

                if (showPassedTests)
                {
                    Debug.Log(
                        $"[PASS] {testName}",
                        this
                    );
                }

                return;
            }

            Debug.LogError(
                $"[FAIL] {testName}",
                this
            );
        }

        // ==============================
        // TEST SUMMARY
        // ==============================

        // In tổng kết kiểm thử.
        private void PrintSummary()
        {
            int failedTests =
                totalTests - passedTests;

            string summary =
                "===== EQUIPMENT INSTANCE TEST RESULT =====\n" +
                $"Passed: {passedTests}/{totalTests}\n" +
                $"Failed: {failedTests}";

            if (failedTests == 0)
            {
                Debug.Log(summary, this);
            }
            else
            {
                Debug.LogError(summary, this);
            }
        }
    }
}