using System;
using System.Collections.Generic;

public abstract class GuessJokerFsmBase<TType, TState> where TState : GuessJokerStageBase
{
	protected TState? CurrentState;

	protected TType CurrentStateType;

	protected Dictionary<TType, TState> StateMap = new Dictionary<TType, TState>();

	public void Init()
	{
		InitStateInstance();
	}

	public void Tick(float deltaTime)
	{
		if (CurrentState != null)
		{
			CurrentState.Tick(deltaTime);
		}
	}

	protected void RegisterState(TType type, TState state)
	{
		if (StateMap.ContainsKey(type))
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)79, "GuessJokerFsmBase 注册状态失败", new ReadOnlySpan<(string, object)>(("stateType", (object)type)));
		}
		else
		{
			StateMap[type] = state;
		}
	}

	public void ChangeState(TType stateType)
	{
		if (!CheckCanChangeState(CurrentStateType, stateType))
		{
			return;
		}
		TState stateInstance = GetStateInstance(stateType);
		if (stateInstance != null)
		{
			if (CurrentState != null)
			{
				CurrentState.Exit();
			}
			CurrentStateType = stateType;
			CurrentState = stateInstance;
			CurrentState.Enter();
		}
	}

	private TState? GetStateInstance(TType stateType)
	{
		if (!StateMap.TryGetValue(stateType, out var value))
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)79, "GuessJokerFsmBase 获取状态实例失败", new ReadOnlySpan<(string, object)>(("stateType", (object)stateType)));
			return null;
		}
		return value;
	}

	public TType GetCurrentStateType()
	{
		return CurrentStateType;
	}

	public TState? GetCurrentState()
	{
		return CurrentState;
	}

	protected abstract void InitStateInstance();

	protected abstract bool CheckCanChangeState(TType curStateType, TType nextStateType);
}
