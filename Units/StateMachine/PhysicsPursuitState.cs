using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;

public partial class PhysicsPursuitState : State<IMovable>
{

    IMovable Movable;

    [Export]
    public HashSet<string> StatNames { get; set; } = new HashSet<string>() { "Speed" };

    NavAgent3d NavAgent3D;

    VelocityController velocityController;
       

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public PhysicsPursuitState(){}

    public PhysicsPursuitState(NavAgent3d navAgent3D, IMovable target, VelocityController VelocityController)
    {
        Movable = target;
        NavAgent3D = navAgent3D;
        velocityController = VelocityController;
    }

    private void CalculateAngularVelocity()
    {
        Body.AngularVelocity = GetPursuitAngularVelocity(Body.GlobalTransform);;
    }

    public Vector3 GetPursuitAngularVelocity(Transform3D currentTransform)
    {
        Vector3 upDir = new Vector3(0, 1, 0);

        var toEvader = Movable.Position - Body.Position;
        var heading = Body.Velocity.Normalized();
        var RelativeHeading = heading.Dot(toEvader);

        if ((toEvader.Dot(heading) > 0) &&
            (RelativeHeading < -0.95)){ //acos(0.95)=18 degs
            return velocityController.GetAngularVelocity(currentTransform, Movable.Position);
        }

        var targetSpeed = Movable.StatManager.GetStat<float>(GlobalStatNames.Speed).CurrentValue;
        float LookAheadTime = toEvader.Length() / (targetSpeed + velocityController.Stats[GlobalStatNames.Speed].CurrentValue);

        var targetPosition = Movable.Velocity + Movable.Position * LookAheadTime;

        return velocityController.GetAngularVelocity(currentTransform, targetPosition);
    }

    public override void Enter(IMovable body)
    {
        base.Enter(body);
        // Optionally: play a walking or moving animation.
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(new OrderQueue.Target(Movable));
    }

    public override Type ProcessState(double delta)
    {
        CalculateAngularVelocity();
        CalculateLinearVelocity();
        return ProcessTransition();
    }

    float ang = 0;

    private void CalculateLinearVelocity()
    {
        Body.Velocity = velocityController.CalculateLinearVelocity();
    }

    Type ProcessTransition()
    {
        Vector3 toTarget = Body.OrderQueue.currentTarget.Point - Body.GlobalPosition;
        var len = toTarget.Length();

        if (NavAgent3D.IsNavigationFinished())
        {
            Body.Velocity = Vector3.Zero;
            Body.OrderQueue.NextTarget();
            if (!Body.OrderQueue.HasTarget)
                return typeof(IdleState3D);
            NavAgent3D.TargetPosition = Body.OrderQueue.currentTarget.Point;
        }
        return GetType();
    }
}
