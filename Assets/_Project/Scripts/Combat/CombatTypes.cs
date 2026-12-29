namespace GiangHoKy.Combat
{
    // Trạng thái hiện tại của trận đấu.
    public enum CombatState
    {
        None = 0,
        PlayerTurn = 1,
        EnemyTurn = 2,
        Victory = 3,
        Defeat = 4,
        Escaped = 5
    }

    // Các hành động của người chơi.
    public enum PlayerActionType
    {
        NormalAttack = 0,
        Skill = 1,
        Guard = 2,
        Escape = 3
    }

    // Kết quả khi người chơi yêu cầu thực hiện hành động.
    public enum CombatActionResult
    {
        Success = 0,
        InvalidState = 1,
        NotEnoughMP = 2,
        EscapeNotAllowed = 3,
        InvalidAction = 4
    }
}