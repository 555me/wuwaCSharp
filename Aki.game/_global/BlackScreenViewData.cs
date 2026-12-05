using System;
using System.Collections.Generic;

public class BlackScreenViewData
{
	public enum EState
	{
		None,
		ShowWithOutAnim,
		Show,
		HideWithOutAnim,
		Hide
	}

	private EState State;

	private readonly Dictionary<EState, Action> StateDelegateMap = new Dictionary<EState, Action>();

	private void TriggerStateDelegate(EState state)
	{
		if (StateDelegateMap.TryGetValue(state, out Action value))
		{
			value();
		}
	}

	public void RegisterStateDelegate(EState state, Action @delegate)
	{
		StateDelegateMap[state] = @delegate;
	}

	public void TriggerCurrentStateDelegate()
	{
		TriggerStateDelegate(State);
	}

	public bool SwitchState(EState state)
	{
		if (State == state)
		{
			return false;
		}
		State = state;
		TriggerStateDelegate(state);
		return true;
	}
}
