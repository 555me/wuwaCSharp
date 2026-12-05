using System;
using System.Collections.Generic;

internal class ViewStateManager
{
	private readonly Stack<EBusinessSkipDefine> PushStateStack = new Stack<EBusinessSkipDefine>();

	private EBusinessSkipDefine CurrentStateInternal;

	private readonly Dictionary<EBusinessSkipDefine, ViewStateData> StateMap = new Dictionary<EBusinessSkipDefine, ViewStateData>();

	public EBusinessSkipDefine CurrentState => CurrentStateInternal;

	public ViewStateManager()
	{
		CurrentStateInternal = EBusinessSkipDefine.MainView;
		PushStateStack.Push(CurrentStateInternal);
	}

	public void RegisterViewState(EBusinessSkipDefine state, Action? exitFunc, Delegate? enterFunc)
	{
		ViewStateData value = new ViewStateData(state, exitFunc, enterFunc);
		StateMap[state] = value;
	}

	public void SwitchToState(EBusinessSkipDefine state, params object[] params_)
	{
		PushStateStack.Push(state);
		if (StateMap.TryGetValue(CurrentStateInternal, out ViewStateData value))
		{
			value.ExitFunc?.Invoke();
		}
		CurrentStateInternal = state;
		if (StateMap.TryGetValue(CurrentStateInternal, out ViewStateData value2))
		{
			value2.Params = params_;
			if (value2.EnterFunc is Action<object[]> action)
			{
				action(params_);
			}
			else if (value2.EnterFunc is Action action2)
			{
				action2();
			}
		}
	}

	public void BackToState(EBusinessSkipDefine state)
	{
		if (CurrentStateInternal == state)
		{
			return;
		}
		while (PushStateStack.Peek() != state)
		{
			EBusinessSkipDefine key = PushStateStack.Pop();
			if (StateMap.TryGetValue(key, out ViewStateData value))
			{
				value.ExitFunc?.Invoke();
			}
		}
		CurrentStateInternal = state;
		if (StateMap.TryGetValue(CurrentStateInternal, out ViewStateData value2))
		{
			if (value2.EnterFunc is Action<object[]> action)
			{
				action(value2.Params);
			}
			else if (value2.EnterFunc is Action action2)
			{
				action2();
			}
		}
	}

	public void BackToLastState()
	{
		EBusinessSkipDefine key = PushStateStack.Pop();
		if (StateMap.TryGetValue(key, out ViewStateData value))
		{
			value.ExitFunc?.Invoke();
		}
		CurrentStateInternal = PushStateStack.Peek();
		if (StateMap.TryGetValue(CurrentStateInternal, out ViewStateData value2))
		{
			if (value2.EnterFunc is Action<object[]> action)
			{
				action(value2.Params);
			}
			else if (value2.EnterFunc is Action action2)
			{
				action2();
			}
		}
	}
}
