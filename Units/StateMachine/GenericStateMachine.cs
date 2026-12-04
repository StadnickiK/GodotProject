using Godot;
using System;
using System.Collections.Generic;


public partial class GenericStateMachine<T> : Node, ISavingNode
{
    private State<T> _currentState;

    public State<T> BaseState { get; set; }

    public event Node3DPool.SaveNodeEventHandler SaveNode;

    public T Body { get; set; }

    public StatePool<T> StatePool { get; private set; } = new();

    public GenericStateMachine(){}

    public GenericStateMachine(T ship, State<T> state){
        Body = ship;
        _currentState = state;
        _currentState.Enter(ship);
    }

    public State<T> CurrentState { set {_currentState = value;} get { return _currentState;}}

    public Node GetAsNode { get {return this;} }

    public void Enter(State<T> state) { state.Enter(Body); CurrentState = state; }

    // public override void _Process(double delta)
    // {
    //     if(Body != null) Update(delta);
    // }

    public void Update(double delta)
    {
        // Process the current state and possibly get a new state.
        var stateType = _currentState.ProcessState(delta);

        // If a state transition is triggered...
        if (stateType != _currentState.GetType())
        {
            // Exit the current state.
            _currentState.Exit();

            // Switch to the new state.
            _currentState = StatePool.Rent(stateType);

            // Enter the new state.
            _currentState.Enter(Body);
        }
    }

    public void InvokeSaveNode()
    {
        SaveNode?.Invoke(this);
    }

    public virtual void BeforeSave()
    {
        Body = default;
        CurrentState = default;
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled);
    }

    public virtual void BeforeRent()
    {
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Inherit);
    }

    public virtual void Evaluate()
    {}

    public virtual void Initialize(T body)
    {
        Body = body;
        CurrentState = BaseState;
    }
}