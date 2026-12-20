using System;
using System.Collections.Generic;

public class StateMachine<TObject, TState> where TObject : class where TState : struct, Enum
{
	public readonly TObject Owner;

	private readonly Dictionary<TState, StateBase<TObject, TState>> StateMap = new Dictionary<TState, StateBase<TObject, TState>>();

	private StateBase<TObject, TState>? CurrentNode;

	private readonly Action<TState, TState>? OnSwitchState;

	[StaticVariableRuleIgnore]
	private static readonly Stat Stat0 = Stat.Create("StateMachine.Stat0");

	[StaticVariableRuleIgnore]
	private static readonly Stat Stat1 = Stat.Create("StateMachine.Stat1");

	[StaticVariableRuleIgnore]
	private static readonly Stat Stat2 = Stat.Create("StateMachine.Stat2");

	[StaticVariableRuleIgnore]
	private static readonly Stat Stat3 = Stat.Create("StateMachine.Stat3");

	public bool IsStarted => CurrentNode != null;

	public TState? CurrentState => (CurrentNode != null) ? CurrentNode.State : default(TState);

	public StateMachine(TObject owner, Action<TState, TState>? onSwitchState = null)
	{
		Owner = owner;
		OnSwitchState = onSwitchState;
	}

	public bool Start(TState state)
	{
		if (CurrentNode != null)
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)11, "状态机重复启动", ("state", (object)state));
			return false;
		}
		CurrentNode = GetState(state);
		if (CurrentNode == null)
		{
			return false;
		}
		CurrentNode.Start();
		if (OnSwitchState != null)
		{
			OnSwitchState(state, state);
		}
		return true;
	}

	public void Destroy()
	{
		foreach (StateBase<TObject, TState> value in StateMap.Values)
		{
			value.Destroy();
		}
	}

	public bool Switch(TState state)
	{
		if (CurrentNode == null)
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)11, "状态机没有开始", ("state", (object)state));
			return false;
		}
		StateBase<TObject, TState> state2 = GetState(state);
		if (state2 == null)
		{
			return false;
		}
		if (EqualityComparer<TState>.Default.Equals(state, CurrentNode.State))
		{
			if (!CurrentNode.CanReEnter())
			{
				return false;
			}
			CurrentNode.ReEnter();
			return true;
		}
		TState state3 = CurrentNode.State;
		if (!state2.CanChangeFrom(state3))
		{
			return false;
		}
		CurrentNode.Exit(state);
		CurrentNode = state2;
		CurrentNode.Enter(state3);
		if (OnSwitchState != null)
		{
			OnSwitchState(state3, state);
		}
		return true;
	}

	public void Update(float delta)
	{
		if (CurrentNode != null)
		{
			CurrentNode.Update(delta);
		}
	}

	public void AddState<T>(TState state, IEntityArgs? args = null) where T : StateBase<TObject, TState>
	{
		if (StateMap.ContainsKey(state))
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)11, "状态重复添加", ("state", (object)state));
			return;
		}
		T val = Activator.CreateInstance(typeof(T), Owner, state, this) as T;
		StateMap[state] = val;
		val.Create(args);
	}

	public StateBase<TObject, TState>? GetState(TState state)
	{
		if (StateMap.TryGetValue(state, out StateBase<TObject, TState> value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)26, (ELogAuthor)11, "状态不存在", ("state", (object)state));
		return null;
	}
}
