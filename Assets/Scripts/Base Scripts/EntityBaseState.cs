using UnityEngine;

public enum States
{
    Idle,
    Run,
    Air,
    Attack,
    Stunned,
    Grabbed,
    Block,
    Dodge,
    Defeated
}

public abstract class EntityBaseState 
{
    protected readonly Entity entity;
    
    protected EntityBaseState(Entity entity)
    {
        this.entity = entity;
    }
    public virtual void EnterState(){}
    public virtual void UpdateState(){}
    public virtual void FixedUpdateState(){}
    public virtual void ExitState(){}

    
}
