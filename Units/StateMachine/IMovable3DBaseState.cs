using Godot;
using System;
using System.Data;
using System.Text;

public partial class IMovable3DBaseState : State<IMovable3D>
{

    protected Vector3 NextPathPosition;

    protected StringBuilder stringBuilder = new();

    protected OrderQueue.Target CurrentTarget { get { return Body.OrderQueue.currentTarget; } }

    protected bool HasTarget { get {return Body.OrderQueue.HasTarget;} }

    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
    }

    protected void NextTarget()
    {
        Body.OrderQueue.NextTarget();
    }

    protected virtual void CalculateLinearVelocity()
    {
        Body.Velocity = Body.VelocityController.CalculateLinearVelocity();
        Body.NavAgent3D.Velocity = Body.Velocity;
    }

    protected Vector3 GetNextPathPosition()
    {
        return Body.NavAgent3D.GetNextPathPosition();;
    }

    protected bool IsNavigationFinished()
    {
        return Body.NavAgent3D.IsNavigationFinished();
    }

    protected virtual void CalculateAngularVelocity()
    {
        Vector3 vector3 = Vector3.Zero;
        var NextPathPosition = Body.NavAgent3D.GetNextPathPosition();
        // vector3 = velocityController.GetAngularVelocity(Body.GlobalTransform, Target.Point);
        if(NextPathPosition != Body.GlobalPosition)
            vector3 = Body.VelocityController.GetAngularVelocity(Body.GlobalTransform, NextPathPosition);
        // if(ClosestCollider == null && Target != null)
        //     vector3 = velocityController.GetAngularVelocity(Body.GlobalTransform, Target.Point);
        // else
        //     vector3 = velocityController.GetAvoidanceAngularVelocity(Body.GlobalTransform, ClosestIntersection, ClosestCollider);
        Body.AngularVelocity = vector3;
    }

    protected virtual void UpdateTargetPosition()
    {
        if(Body.NavAgent3D.TargetPosition != Body.OrderQueue.currentTarget.TargetNode.Position)
            Body.NavAgent3D.TargetPosition = Body.OrderQueue.currentTarget.TargetNode.Position;
    }

    public void TargetNodeSaved(ISavingNode savingNode)
    {
        if (savingNode == CurrentTarget)
        {
            
        }
    }

}
