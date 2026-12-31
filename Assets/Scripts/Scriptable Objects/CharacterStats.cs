using UnityEngine;

[CreateAssetMenu(fileName = "Character Data", menuName = "CharacterData/Character Stats")]
public class CharacterStats : ScriptableObject
{
    public string characterName;

    [Header("Base Stats")]
    public int maxHP = 10;
    public float staminaRegen = 15f;
    public float maxStamina = 100f;
    public float defense;
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float attackDamage = 10f;
    public float attackRange = 5f;
    public float bonusResource = 0f; //preparing for the future in case of character unique mechanics
}
