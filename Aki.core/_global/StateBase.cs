using System;

public abstract class StateBase<TObject, TState> where TObject : class where TState : struct, Enum
{
	public readonly TObject Owner;

	public readonly TState State;

	protected StateMachine<TObject, TState>? StateMachine;

	public StateBase(TObject owner, TState state, StateMachine<TObject, TState>? stateMachine)
	{
		Owner = owner;
		State = state;
		StateMachine = stateMachine;
	}

	public StateBase<TObject, TState>? GetState(TState state)
	{
		return StateMachine?.GetState(state);
	}

	public void Create(IEntityArgs? args = null)
	{
		OnCreate(args);
	}

	public void Start()
	{
		OnStart();
	}

	public void Update(float delta)
	{
		OnUpdate(delta);
	}

	public void Enter(TState lastState)
	{
		OnEnter(lastState);
	}

	public void ReEnter()
	{
		OnReEnter();
	}

	public void Exit(TState nextState)
	{
		OnExit(nextState);
	}

	public void Destroy()
	{
		OnDestroy();
	}

	public virtual bool CanReEnter()
	{
		return false;
	}

	public virtual bool CanChangeFrom(TState fromState)
	{
		return true;
	}

	protected virtual void OnCreate(IEntityArgs? args = null)
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(float delta)
	{
	}

	protected virtual void OnEnter(TState? lastState)
	{
	}

	protected virtual void OnReEnter()
	{
	}

	protected virtual void OnExit(TState nextState)
	{
	}

	protected virtual void OnDestroy()
	{
	}
}
