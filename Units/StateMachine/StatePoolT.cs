using System;
using System.Collections.Generic;

public sealed class StatePool<T>
{
    private readonly Dictionary<Type, Stack<State<T>>> _pools = new();

    public void Register<TState>()
        where TState : State<T>
    {
        _pools[typeof(TState)] = new Stack<State<T>>();
    }

    public TState Rent<TState>()
        where TState : new()
    {
        var pool = _pools[typeof(TState)];

        if (pool.Count == 0)
            return new TState();

        var state = pool.Pop();

        return state is TState typedState
            ? typedState
            : throw new InvalidCastException(
                $"State is {state.GetType()}, not {typeof(TState).Name}.");
    }

    public State<T> Rent(Type type)
    {
        var pool = _pools[type];

        if (pool.Count > 0)
            return (State<T>)pool.Pop();

        return (State<T>)Activator.CreateInstance(type);
    }

    public void Return(State<T> state)
    {
        //state.Reset();
        _pools[state.GetType()].Push(state);
    }
}
