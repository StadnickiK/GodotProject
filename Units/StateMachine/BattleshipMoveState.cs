using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;

public partial class BattleshipMoveState : IMovable3DBaseState
{
    // bool TargetReached = false;

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public BattleshipMoveState(){}

    // void _on_NavigationFinished()
    // {
    //     TargetReached = true;
    // }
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
        Body.NavAgent3D.TargetPosition = Body.OrderQueue.currentTarget.Point;
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(Body.OrderQueue.currentTarget);
    }

    public override Type ProcessState(double delta)
    {
        var p = GetNextPathPosition();
        var quaternionToTarget = VelocityController.GetQuaternionToTarget(Body.GlobalTransform, p);
        CalculateAngularVelocity(quaternionToTarget);
        CalculateLinearVelocity(quaternionToTarget);
        return ProcessTransition();
    }

    private void CalculateLinearVelocity(Vector3 quaternionToTarget)
    {
        Vector3 dir = Body.GlobalTransform.Basis * Vector3.Forward;

        // Prevent tiny jitter if already at target
        var len = CurrentTarget.Point.DistanceTo(Body.GlobalPosition);
        if( len > Body.VelocityController.TurnDistance ||
        (Body.VelocityController.IsInRotationTolerance(quaternionToTarget.X) &&
            Body.VelocityController.IsInRotationTolerance(quaternionToTarget.Y)))
        {
            base.CalculateLinearVelocity();
        }else
            Body.Velocity = Vector3.Zero;
            
    }

    private void CalculateAngularVelocity(Vector3 quaternionToTarget)
    {
        Vector3 vector3 = Vector3.Zero;
        // vector3 = velocityController.GetAngularVelocity(Body.GlobalTransform, Target.Point);
        vector3 = Body.VelocityController.GetAngularVelocity(quaternionToTarget);
        // if(ClosestCollider == null && Target != null)
        //     vector3 = velocityController.GetAngularVelocity(Body.GlobalTransform, Target.Point);
        // else
        //     vector3 = velocityController.GetAvoidanceAngularVelocity(Body.GlobalTransform, ClosestIntersection, ClosestCollider);
        Body.AngularVelocity = vector3;
    }

    Type ProcessTransition()
    {
        if (IsNavigationFinished())
        {
            // Body.Velocity = Vector3.Zero;
            NextTarget();
            if (!HasTarget)
                return typeof(IdleState3D);
            return GetType();
        }

        return GetType();
    }

    // public void UpdateStat(IStat stat)
    // {
    //     velocityController.Stats[GlobalStatNames.Speed].CurrentValue = stat.CurrentValue;
    // }
}
