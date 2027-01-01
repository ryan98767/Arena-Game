using System.Reflection;
using UnityEngine;

public class RunState : EntityBaseState
{
    public RunState(Entity entity) : base (entity) {}
   
    private float runTimer;
    private float runDuration;

    public override void EnterState()
    {
        base.EnterState();
        runDuration = 3f;
        runTimer = 0;
    }

    public override void UpdateState()
    {
        base.UpdateState();
        runTimer += Time.deltaTime;

        entity._rb.linearVelocity = new Vector2(1, entity._rb.linearVelocityY);

        if (runTimer >= runDuration)
        {
            entity.ChangeState(States.Idle);
        }
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
