using System;
using System.Collections.Generic;

public abstract class FloroRanchFsmBase<TType, TState> where TType : struct where TState : FloroRanchStateBase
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
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanchFsmBase 注册状态失败", new ReadOnlySpan<(string, object)>(("stateType", (object)type)));
		}
		else
		{
			StateMap.Add(type, state);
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
		if (!StateMap.ContainsKey(stateType))
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanchStageFsm 获取状态实例失败", new ReadOnlySpan<(string, object)>(("stateType", (object)stateType)));
			return null;
		}
		return StateMap[stateType];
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
