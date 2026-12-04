using Godot;
using System;

public partial class FighterStateMachine : GenericStateMachine<IMovable3D>
{
    public override void _Ready()
    {
        StatePool.Register<IdleState3D>();
        StatePool.Register<PhysicsMoveState>();
        StatePool.Register<FighterAttackState>();
        StatePool.Register<PhysicsEvadeState>();
        BaseState = StatePool.Rent<IdleState3D>();
    }

    public override void Evaluate()
    {
        if(Body.OrderQueue.currentTarget.TargetNode == null)
            Enter(StatePool.Rent<PhysicsMoveState>());
        else
            Enter(StatePool.Rent<FighterAttackState>());
    }

    public override void BeforeRent()
    {
        base.BeforeRent();
    }

    public override void BeforeSave()
    {
        base.BeforeSave();
    }
}
