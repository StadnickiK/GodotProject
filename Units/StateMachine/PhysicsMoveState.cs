using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;


public partial class PhysicsMoveState : IMovable3DBaseState
{
    // bool TargetReached = false;

    float Tolerance;

    

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public PhysicsMoveState(){}

    // void _on_NavigationFinished()
    // {
    //     TargetReached = true;
    // }
    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
        body.NavAgent3D.AvoidanceEnabled = true;
        body.NavObstacle3D.AvoidanceEnabled = false;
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
        Body.NavAgent3D.TargetPosition = Body.OrderQueue.currentTarget.Point;
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(Body.OrderQueue.currentTarget);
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

    protected override void CalculateAngularVelocity()
    {
        base.CalculateAngularVelocity();
    }

    Type ProcessTransition()
    {
        if (Body.NavAgent3D.IsNavigationFinished())
        {
            // Body.Velocity = Vector3.Zero;
            Body.OrderQueue.NextTarget();
            if (!Body.OrderQueue.HasTarget)
                return typeof(IdleState3D);
        }

        return GetType();
    }

    public override string ToString()
    {
        stringBuilder.Clear();
        stringBuilder.AppendLine(base.ToString());
        stringBuilder.AppendLine($"NextPathPosition: {NextPathPosition}");
        return stringBuilder.ToString();
    }

    // public void UpdateStat(IStat stat)
    // {
    //     velocityController.Stats[GlobalStatNames.Speed].CurrentValue = stat.CurrentValue;
    // }
}
