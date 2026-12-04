using Godot;
using System;
using System.Collections.Generic;


public partial class StateMachine : GenericStateMachine<IMovable>
{
    public override void _Ready()
    {
        StatePool.Register<IdleState>();
        StatePool.Register<MoveState>();
    }
}



// public partial class MovableState : State
// {
//     //new protected IMovable Body;

//     /// <summary>
//     /// Called when the state is entered.
//     /// </summary>
//     // public virtual void Enter(IMovable body)
//     // {
//     //     Body = body;
//     // }
// }