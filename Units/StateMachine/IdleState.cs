using Godot;
using System;

public partial class IdleState : State<IMovable>
{
    //public IdleState(){}

    public IdleState(IMovable body)
    {
        Body = body;
    }
    
    public override void Enter(IMovable body)
    {
        base.Enter(body);
        // Optionally: play an idle animation.
    }

    public override Type ProcessState(double delta)
    {
        // Stop horizontal movement (preserving the Y velocity).
        Body.Velocity = new Vector3(0, 0, 0);
        Body.AngularVelocity = new Vector3(0, 0, 0);
        return GetType();
    }
}

public partial class IdleState3D : State<IMovable3D>
{
    //public IdleState(){}

    public IdleState3D()
    {}
    
    public override void Enter(IMovable3D body)
    {
        base.Enter(body);
        body.NavAgent3D.AvoidanceEnabled = false;
        body.NavObstacle3D.AvoidanceEnabled = true;
        // Optionally: play an idle animation.
    }

    public override Type ProcessState(double delta)
    {
        // Stop horizontal movement (preserving the Y velocity).
        Body.Velocity = Vector3.Zero;
        Body.AngularVelocity = Vector3.Zero;
        return GetType();
    }
}