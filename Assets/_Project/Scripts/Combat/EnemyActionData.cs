using System;
using UnityEngine;

namespace GiangHoKy.Combat
{
    // Các loại hành động của kẻ địch.
    public enum EnemyActionType
    {
        NormalAttack = 0,
        HeavyAttack = 1,
        Guard = 2,
        Charge = 3
    }

    [Serializable]
    public class EnemyActionData
    {
        [Header("Loại hành động")]

        [SerializeField]
        private EnemyActionType actionType =
            EnemyActionType.NormalAttack;

        [Header("Thông số hành động")]

        [SerializeField, Min(0f)]
        [Tooltip("1 = 100% ATK, 2 = 200% ATK")]
        private float damageMultiplier = 1f;

        [SerializeField, Range(0f, 1f)]
        [Tooltip("0.6 = Giảm 60% sát thương nhận vào")]
        private float damageReduction = 0.6f;

        // Loại hành động hiện tại.
        public EnemyActionType ActionType => actionType;

        // Chỉ các hành động tấn công mới gây sát thương.
        public float DamageMultiplier =>
            IsAttack ? Mathf.Max(0f, damageMultiplier) : 0f;

        // Chỉ hành động Guard mới giảm sát thương.
        public float DamageReduction =>
            actionType == EnemyActionType.Guard
                ? Mathf.Clamp01(damageReduction)
                : 0f;

        // Kiểm tra hành động có phải đòn tấn công hay không.
        public bool IsAttack =>
            actionType == EnemyActionType.NormalAttack ||
            actionType == EnemyActionType.HeavyAttack;
    }
}