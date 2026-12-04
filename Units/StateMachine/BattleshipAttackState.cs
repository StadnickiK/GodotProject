using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

public partial class BattleshipAttackState : IMovable3DBaseState
{

    float SafeDistance = 0;

    // bool TargetReached = false;

    float Tolerance;

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public BattleshipAttackState()
    {}

    // void _on_NavigationFinished()
    // {
    //     TargetReached = true;
    // }

    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
        SafeDistance = Body.VelocityController.TurnDistance * 1.2f;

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
        if(body.StatManager.HasStat(GlobalStatNames.Range)) 
            Tolerance = Body.VelocityController.Stats[GlobalStatNames.Range].CurrentValue;
        else
            Tolerance = Body.VelocityController.Stats[GlobalStatNames.Tolerance].CurrentValue;
        
        Body.NavAgent3D.TargetPosition = CurrentTarget.Point;
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(CurrentTarget);
    }

    public override Type ProcessState(double delta)
    {
        CalculateAngularVelocity();
        CalculateLinearVelocity();
        return ProcessTransition();
    }

    Type ProcessTransition()
    {
        var target = CurrentTarget?.TargetNode;

        // 1. Threat / Safe Distance Check
        // if (target != null && Body.GlobalPosition.DistanceTo(target.Position) <= SafeDistance)
        //     return typeof(PhysicsEvadeState);
        
        // 2. Target / Waypoint Arrival Check
        if (target == null || IsNavigationFinished())
        {
            // Body.Velocity = Vector3.Zero;
            NextTarget();

            if (!Body.OrderQueue.HasTarget)
                return typeof(IdleState3D);

            return target == null ? typeof(PhysicsMoveState) : GetType();
        }
        return GetType();
    }

    // public void UpdateStat(IStat stat)
    // {
    //     velocityController.Stats[GlobalStatNames.Speed].CurrentValue = stat.CurrentValue;
    // }
}
