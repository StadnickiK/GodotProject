using Godot;
using System;

public partial class BattleshipStateMachine : GenericStateMachine<IMovable3D>
{
    public override void _Ready()
    {
        StatePool.Register<IdleState3D>();
        StatePool.Register<BattleshipMoveState>();
        StatePool.Register<BattleshipAttackState>();
        BaseState = StatePool.Rent<IdleState3D>();
    }

    public override void Evaluate()
    {
        if(Body.OrderQueue.currentTarget.TargetNode == null)
            Enter(StatePool.Rent<BattleshipMoveState>());
        else
            Enter(StatePool.Rent<BattleshipAttackState>());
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
