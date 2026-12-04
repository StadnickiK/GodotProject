using System;

public class State<T>
{
    protected T Body;

    public delegate void MoveStateExitedEventHandler(OrderQueue.Target target);

    public event MoveStateExitedEventHandler MoveStateExited;

    protected void InvokeMoveStateExited(OrderQueue.Target target)
    {
        MoveStateExited?.Invoke(target);
    }

    /// <summary>
    /// Called when the state is entered.
    /// </summary>
    public virtual void Enter(T body)
    {
        Body = body;
    }

    /// <summary>
    /// Called when the state is exited.
    /// </summary>
    public virtual void Exit() { }

    /// <summary>
    /// Processes the state logic.
    /// Return a new state (or the same state) to indicate if a state change is required.
    /// </summary>
    public virtual Type ProcessState(double delta) { return GetType(); }

	public virtual void Initialize(Object[] data) {}

}
