public enum StatTypes
{
    MaxHP,
    MaxStamina,
    StaminaRegen,
    Attack,
    Defense,
    Range,
    MoveSpeed,
    JumpForce,
    BonusResource
}

[System.Serializable]
public struct StatModifier
{
    public StatTypes stat;
    public float amount;
}
