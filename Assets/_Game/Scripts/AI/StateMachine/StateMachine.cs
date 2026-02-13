using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    private readonly Dictionary<System.Type, IState> _states = new Dictionary<System.Type, IState>();
    private IState _currentState;
    private System.Type _currentStateType;

    public void RegisterState(IState state)
    {
        _states[state.GetType()] = state;
    }

    public void ChangeState<T>() where T : IState
    {
        var newStateType = typeof(T);
        if (_states.TryGetValue(newStateType, out IState newState))
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentStateType = newStateType;
            _currentState.Enter();
        }
        else
        {
            Debug.LogError($"State {newStateType.Name} not registered!");
        }
    }

    public void Update()
    {
        _currentState?.Execute();
    }

    public T GetState<T>() where T : IState
    {
        if (_states.TryGetValue(typeof(T), out IState state))
        {
            return (T)state;
        }

        return default(T);
    }

    public bool IsInState<T>() where T : IState
    {
        return _currentState != null && _currentState.GetType() == typeof(T);
    }

    public System.Type GetCurrentStateType()
    {
        return _currentStateType;
    }

    public IState GetCurrentState()
    {
        return _currentState;
    }
}