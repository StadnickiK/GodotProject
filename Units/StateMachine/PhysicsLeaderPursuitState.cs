using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;

public partial class PhysicsLeaderPursuitState : State<IMovable>
{

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    OrderQueue.Target Target;

    IMovable Movable;

    public PhysicsLeaderPursuitState(){}

    private void CalculateAngularVelocity()
    {
        Vector3 vector3 = GetInterceptAngularVelocity(Body.GlobalTransform);
        Body.AngularVelocity = vector3;
    }

    public Vector3 GetInterceptAngularVelocity(Transform3D currentTransform)
    {
        Vector3 upDir = new Vector3(0, 1, 0);

        var toEvader = Movable.Position - Body.Position;

        var targetSpeed = Movable.StatManager.GetStat<float>(GlobalStatNames.Speed).CurrentValue;
        float LookAheadTime = toEvader.Length() / (targetSpeed + Body.VelocityController.Stats[GlobalStatNames.Speed].CurrentValue);

        var targetPosition = Movable.Position + Movable.Velocity * LookAheadTime;

        return Body.VelocityController.GetAngularVelocity(currentTransform, targetPosition);
    }

    public override void Enter(IMovable body)
    {
        base.Enter(body);
        Target = Body.OrderQueue.currentTarget;
        Movable = (IMovable)Body.OrderQueue.currentTarget.TargetNode;
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(Target);
    }

    public override Type ProcessState(double delta)
    {
        CalculateAngularVelocity();
        Vector3 toTarget = Target.TargetNode.Position - Body.GlobalPosition;
        CalculateLinearVelocity(toTarget);
        return ProcessTransition(toTarget);
    }

    private void CalculateLinearVelocity(Vector3 toTarget)
    {
        Vector3 dir = Body.GlobalTransform.Basis * Vector3.Forward;
        

        // Prevent tiny jitter if already at target
        var len = toTarget.Length();
        var speed = len / 0.6f;
        speed = Mathf.Min(speed, Body.VelocityController.Stats[GlobalStatNames.Speed].CurrentValue);

        Body.Velocity = dir.Normalized() * speed;
    }

    protected Type ProcessTransition(Vector3 toTarget)
    {
        var len = toTarget.Length();
        if (len < Body.VelocityController.Stats[GlobalStatNames.Tolerance].CurrentValue)
        {
            Body.Velocity = Vector3.Zero;
            Body.OrderQueue.NextTarget();
            if (!Body.OrderQueue.HasTarget)
                return typeof(IdleState3D);
        }
        return GetType();
    }
}
