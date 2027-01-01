using UnityEngine;

public class IdleState : EntityBaseState
{
    public IdleState(Entity entity) : base(entity) {}

    private float idleTimer;
    private float idleDuration;

    public override void EnterState()
    {
        base.EnterState();
        entity._rb.linearVelocity = Vector2.zero;
        idleDuration = 3;
        idleTimer = 0;
    }

    public override void UpdateState()
    {
        base.UpdateState();
        
        idleTimer += Time.deltaTime;
        if (idleTimer >= idleDuration)
        {
            entity.ChangeState(States.Run);
        }
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
