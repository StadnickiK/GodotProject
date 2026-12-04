using Godot;
using System;
using System.Text;

public partial class FighterAttackState : IMovable3DBaseState
{

    float SafeDistance = 0;

    float AttackDistance = 0;

    // bool TargetReached = false;

    float Tolerance;

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public FighterAttackState()
    {}

    // void _on_NavigationFinished()
    // {
    //     TargetReached = true;
    // }

    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
        body.NavAgent3D.AvoidanceEnabled = true;
        body.NavObstacle3D.AvoidanceEnabled = false;
        SafeDistance = Body.VelocityController.TurnDistance * 1.5f;
        AttackDistance = Body.VelocityController.TurnDistance * 2.5f;
        MoveStateExited += Body.OnExitPhysicsMoveState;

        // if(Target != null)
        //     if (Target.TargetNode != null){
        //         if (Target.TargetNode is IMapObjectController controller)
        //             if (controller.Controller.PlayerID != body.Controller.PlayerID)
        //             {
        //                 if(body.StatManager.HasStat(GlobalStatNames.Range)) Tolerance = velocityController.Stats[GlobalStatNames.Range].CurrentValue;
        //             }
        //     }
        //     else
        //     {
        //         Tolerance = velocityController.Stats[GlobalStatNames.Tolerance].CurrentValue;
        //     }
        Tolerance = Body.VelocityController.Stats[GlobalStatNames.Tolerance].CurrentValue;
        Body.NavAgent3D.TargetPosition = CurrentTarget.Point;
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(CurrentTarget);
        MoveStateExited -= Body.OnExitPhysicsMoveState;
    }

    public override Type ProcessState(double delta)
    {
        CalculateAngularVelocity();
        CalculateLinearVelocity();
        return ProcessTransition();
    }

    protected override void CalculateLinearVelocity()
    {
        base.CalculateLinearVelocity();
    }

    Type ProcessTransition()
    {
        var target = CurrentTarget?.TargetNode;

        // 1. Threat / Safe Distance Check
        
        if (target != null)
        {
            var distance = Body.GlobalPosition.DistanceTo(target.Position);
            if(distance <= SafeDistance)
            {
                var threatForward = CurrentTarget.TargetNode.GlobalTransform.Basis.Z;
                threatForward = threatForward.Normalized();
                Body.NavAgent3D.TargetPosition = target.Position + threatForward * AttackDistance;
                return GetType();
            }
            if(distance >= AttackDistance)
            {
                Body.NavAgent3D.TargetPosition = CurrentTarget.TargetNode.Position;
                return GetType();
            }
        }else     
        // 2. Target / Waypoint Arrival Check
        {
            // Body.Velocity = Vector3.Zero;
            NextTarget();

            if (!HasTarget)
                return typeof(IdleState3D);
            return target == null ? typeof(PhysicsMoveState) : GetType();
        }

        base.UpdateTargetPosition();
        return GetType();
    }

    protected override void CalculateAngularVelocity()
    {
        base.CalculateAngularVelocity();
    }

    public override string ToString()
    {
        stringBuilder.Clear();
        stringBuilder.AppendLine(base.ToString());
        stringBuilder.AppendLine($"NexPathPosition: {NextPathPosition}");
        return stringBuilder.ToString();
    }

    // public void UpdateStat(IStat stat)
    // {
    //     velocityController.Stats[GlobalStatNames.Speed].CurrentValue = stat.CurrentValue;
    // }
}
