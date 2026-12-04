using Godot;
using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

public partial class PhysicsEvadeState : IMovable3DBaseState
{

    // INode3D Movable;

    float SafeDistance = 0;

    /// <summary>
    /// Creates a new state instance with the given target position.
    /// </summary>

    public PhysicsEvadeState(){}

    protected override void CalculateAngularVelocity()
    {
        //Body.AngularVelocity = GetEvadeAngularVelocity(Body.GlobalTransform);
        Body.AngularVelocity = GetAngularVelocity();
    }

    private Vector3 GetAngularVelocity()
    {
        Vector3 vector3 = Vector3.Zero;
        NextPathPosition = GetNextPathPosition();
        // vector3 = velocityController.GetAngularVelocity(Body.GlobalTransform, Target.Point);

        if (NextPathPosition != Body.GlobalPosition)
            {

                // Direction from enemy to our desired position
                var enemyDirectionToTarget = NextPathPosition - CurrentTarget.TargetNode.GlobalPosition;
                
                enemyDirectionToTarget = enemyDirectionToTarget.Normalized();

                var threatForward = -CurrentTarget.TargetNode.GlobalTransform.Basis.Z;
                threatForward = threatForward.Normalized();

                // Check whether the target position is in front of the enemy
                float dot = enemyDirectionToTarget.Dot(threatForward);

                if (dot > 0)
                {
                    // Project target direction onto the enemy's side/rear boundary
                    var sideDirection = enemyDirectionToTarget - threatForward * dot;

                    sideDirection = sideDirection.Normalized();

                    // Keep the original distance from the enemy
                    float distance = (NextPathPosition - CurrentTarget.TargetNode.GlobalPosition).Length();
                    
                    Body.NavAgent3D.TargetPosition = CurrentTarget.TargetNode.GlobalPosition + sideDirection * distance;
                }

                vector3 = Body.VelocityController.GetAngularVelocity(
                    Body.GlobalTransform, NextPathPosition);
            }

        return vector3;
    }

    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
        body.NavAgent3D.AvoidanceEnabled = true;
        body.NavObstacle3D.AvoidanceEnabled = false;
        SafeDistance = Body.VelocityController.TurnDistance * 3;
        UpdateTargetPosition();
        MoveStateExited += Body.OnExitPhysicsMoveState;
        // Optionally: play a walking or moving animation.
    }


    protected override void UpdateTargetPosition()
    {
        var away = CurrentTarget.TargetNode.GlobalPosition.DirectionTo(Body.GlobalPosition);
        away = Body.GlobalPosition + away * SafeDistance;
        
        var enemyDirectionToTarget = CurrentTarget.TargetNode.GlobalPosition.DirectionTo(away);
                
        enemyDirectionToTarget = enemyDirectionToTarget.Normalized();

        var threatForward = -CurrentTarget.TargetNode.GlobalTransform.Basis.Z;
        threatForward = threatForward.Normalized();

        // Check whether the target position is in front of the enemy
        float dot = enemyDirectionToTarget.Dot(threatForward);

        if (dot > 0)
        {
            // Project target direction onto the enemy's side/rear boundary
            var sideDirection = enemyDirectionToTarget - threatForward * dot;

            sideDirection = sideDirection.Normalized();

            // Keep the original distance from the enemy
            float distance = (NextPathPosition - CurrentTarget.TargetNode.GlobalPosition).Length();
            
            away = CurrentTarget.TargetNode.GlobalPosition + sideDirection * distance;
        }


        Body.NavAgent3D.TargetPosition = away;
    }

    public override void Exit()
    {
        base.Exit();
        InvokeMoveStateExited(new OrderQueue.Target(CurrentTarget.TargetNode));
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
        // will need to check if target is alive
        if(CurrentTarget.TargetNode == null)
        {
            NextTarget();

            if (!HasTarget)
                return typeof(IdleState3D);

            return CurrentTarget.TargetNode != null
                ? typeof(FighterAttackState)
                : typeof(PhysicsMoveState);
        }

        if (Body.GlobalPosition.DistanceTo(CurrentTarget.TargetNode.Position) > SafeDistance)
            return typeof(FighterAttackState);

        // update target position if changed
        if(Body.NavAgent3D.TargetPosition != CurrentTarget.TargetNode.Position)
            UpdateTargetPosition();
        
        return GetType();
    }

    public override void Initialize(object[] data)
    {
        base.Initialize(data);
    }

    public override string ToString()
    {
        stringBuilder.Clear();
        stringBuilder.AppendLine(base.ToString());
        stringBuilder.AppendLine($"NextPathPosition: {NextPathPosition}");
        return stringBuilder.ToString();
    }
}
