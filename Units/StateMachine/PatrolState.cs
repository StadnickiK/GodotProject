using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;

public partial class PatrolState : IMovable3DBaseState
{
    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public PatrolState(){}

    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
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
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(Body.OrderQueue.currentTarget);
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
            Body.Velocity = Vector3.Zero;
            Body.OrderQueue.AddTarget(Body.OrderQueue.currentTarget);
            Body.OrderQueue.NextTarget();
            if (!Body.OrderQueue.HasTarget)
                return typeof(IdleState3D);
        }
        base.UpdateTargetPosition();
        
        return GetType();
    }

    // public void UpdateStat(IStat stat)
    // {
    //     velocityController.Stats[GlobalStatNames.Speed].CurrentValue = stat.CurrentValue;
    // }
}
