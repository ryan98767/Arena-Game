using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Rendering.Universal;
//using UnityEngine.UI;
using Unity.VisualScripting;
using System.Collections.Generic;
using JetBrains.Annotations;
//using UnityEditor.U2D.Animation;
//using DG.Tweening;
//using DG.Tweening.Core;
//using DG.Tweening.Core.Easing;

//[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public partial class Entity : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    public Rigidbody2D _rb => rb;
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer sr;
    const string HURTBOX = "Hurtbox";
    const string HITBOX = "Hitbox";
    protected Collider2D _hitboxCollider;
	protected Collider2D _hurtboxCollider;

    [Header("Stats")]
    [SerializeField] private CharacterStats data;
    [SerializeField] private Gear[] gear;
    private readonly Dictionary<StatTypes, float> stats = new();

    #region //State Machine
    private readonly Dictionary<States, EntityBaseState> states = new();
    private EntityBaseState currentState;
    private EntityBaseState previousState;
    #endregion
    
    #region //stat access
    public int MaxHP => Mathf.RoundToInt(stats[StatTypes.MaxHP]);
    public float MaxStamina => stats[StatTypes.MaxStamina];
    public int CurrentHP { get; private set; }
    public float CurrentStamina { get; private set; }
    public float StaminaRegen => stats[StatTypes.StaminaRegen];
    public float Attack => stats[StatTypes.Attack];
    public float Defense => stats[StatTypes.Defense];
    public float Range => stats[StatTypes.Range];
    public float MoveSpeed => stats[StatTypes.MoveSpeed];
    public float JumpForce => stats[StatTypes.JumpForce];
    public float MaxBonusResource => stats[StatTypes.BonusResource];
    public float CurrentBonusResource {get; private set;}
    public bool IsExhausted { get; private set; }
    public bool IsDead => CurrentHP <= 0;
    #endregion

    public event Action<int, int> OnHealthChanged;       // current, max
    public event Action<float, float> OnStaminaChanged;
    public event Action OnDied;
    
    void InitializeStats()
    {
        //setting the stats in the dictionary to the stats in of the entity in the given ScriptableObject
        stats[StatTypes.MaxHP] = data.maxHP;
        stats[StatTypes.MaxStamina] = data.maxStamina;
        stats[StatTypes.StaminaRegen] = data.staminaRegen;
        stats[StatTypes.Attack] = data.attackDamage;
        stats[StatTypes.Defense] = data.defense;
        stats[StatTypes.Range] = data.attackRange;
        stats[StatTypes.MoveSpeed] = data.moveSpeed;
        stats[StatTypes.JumpForce] = data.jumpForce;
        stats[StatTypes.BonusResource] = data.bonusResource;

        //going through each piece of gear
        foreach (Gear item in gear)
        {
            if (item == null) continue;
            
            //going through every stat modifier on each piece of gear
            foreach (StatModifier mod in item.modifiers)
            {
                stats[mod.stat] += mod.amount;
            }
        }

        CurrentHP = MaxHP;
        CurrentStamina = MaxStamina;
        CurrentBonusResource = MaxBonusResource;
    }

    void Awake()
    {
        InitializeStats();
        states[States.Idle] = new IdleState(this);
        states[States.Run] = new RunState(this);

        ChangeState(States.Idle);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RegenStamina();
    }

    void FixedUpdate()
    {
        currentState.UpdateState();
    }


    #region // Public Functions
    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        float reduced = damage * 100f / (100f + Defense);
        CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(1, Mathf.RoundToInt(reduced)));
        OnHealthChanged?.Invoke(CurrentHP, MaxHP);

        if(IsDead) OnDied?.Invoke();
    }

    public void SpendStamina(float amount)
    {
        CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        if (CurrentStamina <= 0f) IsExhausted = true;
        OnStaminaChanged?.Invoke(CurrentStamina, MaxStamina);
    }
    
    public void Move(Vector2 direction)
    {
        rb.linearVelocity = direction * MoveSpeed * Time.deltaTime;
    }
    
    public void ChangeState(States state)
    {
        previousState = currentState;
        currentState?.ExitState();
        currentState = states[state];
        currentState?.EnterState();
    }
    #endregion 

    #region // Private Functions
    void RegenStamina()
    {
        if (IsDead || CurrentStamina >= MaxStamina) return;

        CurrentStamina = Mathf.Min(MaxStamina, CurrentStamina + StaminaRegen * Time.deltaTime);
        if (CurrentStamina >= MaxStamina) IsExhausted = false;
        OnStaminaChanged?.Invoke(CurrentStamina, MaxStamina);
    }

    
    #endregion
    
}
