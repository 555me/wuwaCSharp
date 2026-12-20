using System;
using System.Collections.Generic;

namespace CSharpScript.Core.Utils.StateMachine;

public abstract class StateMachineCommon<TObject, TState>
{
	public readonly TObject Owner;

	public readonly TState State;

	public TState? FirstState;

	private Dictionary<TState, StateMachineCommon<TObject, TState>>? StateMap;

	private bool HasSubNodeInternal;

	private bool ActivatedInternal;

	public StateMachineCommon<TObject, TState>? CurrentNode;

	public StateMachineCommon<TObject, TState>? Parent;

	public bool HasSubNode => HasSubNodeInternal;

	public bool Activated => ActivatedInternal;

	public virtual StateMachineCommon<TObject, TState> CurrentLeafNode
	{
		get
		{
			if (CurrentNode == null)
			{
				return this;
			}
			return CurrentNode.CurrentLeafNode;
		}
	}

	public StateMachineCommon<TObject, TState> Root
	{
		get
		{
			if (Parent == null)
			{
				return this;
			}
			return Parent.Root;
		}
	}

	public StateMachineCommon(TObject owner, TState state, StateMachineCommon<TObject, TState>? parent = null)
	{
		Owner = owner;
		State = state;
		Parent = parent;
	}

	public void Tick(float delta)
	{
		CurrentNode?.Tick(delta);
		OnTick(delta);
	}

	public void Start(params object[] pairs)
	{
		if (Parent != null)
		{
			Parent.Start();
			Parent.CurrentNode = this;
		}
		Enter(null, triggerEvent: true, triggerSubNode: false, pairs);
	}

	public void Enter(StateMachineCommon<TObject, TState>? lastState = null, bool triggerEvent = true, bool triggerSubNode = true, params object[] pairs)
	{
		ActivatedInternal = true;
		OnActivate(lastState, pairs);
		if (triggerEvent)
		{
			OnEnter(lastState, pairs);
		}
		if (!triggerSubNode || !HasSubNodeInternal || FirstState == null)
		{
			return;
		}
		CurrentNode = GetState(FirstState);
		if (CurrentNode != null)
		{
			CurrentNode.Enter(null, triggerEvent, triggerSubNode: true, pairs);
			if (new Action<StateMachineCommon<TObject, TState>, StateMachineCommon<TObject, TState>>(OnSwitchState) != null)
			{
				OnSwitchState(null, CurrentNode);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)14, "状态机切换失败，子节点查找失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void ReEnter()
	{
		OnReEnter();
	}

	public void Exit(StateMachineCommon<TObject, TState>? nextState = null, bool triggerEvent = true, bool triggerSubNode = true, params object[] pairs)
	{
		if (triggerSubNode && CurrentNode != null)
		{
			OnSwitchState(CurrentNode, null);
			CurrentNode.Exit(nextState, triggerEvent, triggerSubNode, pairs);
		}
		OnDeactivate(nextState, pairs);
		OnExit(nextState, pairs);
		ActivatedInternal = false;
		CurrentNode = null;
	}

	public void Clear()
	{
		if (StateMap != null)
		{
			foreach (StateMachineCommon<TObject, TState> value in StateMap.Values)
			{
				value.Clear();
			}
		}
		OnClear();
		StateMap?.Clear();
		Parent = null;
		FirstState = default;
	}

	public virtual bool CanReEnter()
	{
		return false;
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnEnter(StateMachineCommon<TObject, TState>? lastState = null, params object[] pairs)
	{
	}

	protected virtual void OnReEnter()
	{
	}

	protected virtual void OnExit(StateMachineCommon<TObject, TState>? nextState = null, params object[] pairs)
	{
	}

	protected virtual void OnClear()
	{
	}

	protected virtual void OnActivate(StateMachineCommon<TObject, TState>? last = null, params object[] pairs)
	{
	}

	protected virtual void OnDeactivate(StateMachineCommon<TObject, TState>? next = null, params object[] pairs)
	{
	}

	protected virtual void OnSwitchState(StateMachineCommon<TObject, TState>? lastState, StateMachineCommon<TObject, TState>? nextState)
	{
	}

	public StateMachineCommon<TObject, TState>? GetState(TState state)
	{
		if (StateMap != null && StateMap.TryGetValue(state, out StateMachineCommon<TObject, TState> value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)26, (ELogAuthor)11, "状态不存在", ("state", (object)state));
		return null;
	}

	public void AddState(TState state, Func<TObject, TState, StateMachineCommon<TObject, TState>, StateMachineCommon<TObject, TState>> ctor)
	{
		if (FirstState == null || EqualityComparer<TState>.Default.Equals(FirstState, default))
		{
			FirstState = state;
		}
		StateMachineCommon<TObject, TState> value = ctor(Owner, state, this);
		if (StateMap == null)
		{
			StateMap = new Dictionary<TState, StateMachineCommon<TObject, TState>>();
		}
		if (!StateMap.TryAdd(state, value))
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)14, "状态重复添加", ("state", (object)state));
		}
		HasSubNodeInternal = true;
	}

	public void AddStateInstance(TState state, StateMachineCommon<TObject, TState> node)
	{
		if (FirstState == null || EqualityComparer<TState>.Default.Equals(FirstState, default))
		{
			FirstState = state;
		}
		if (StateMap == null)
		{
			StateMap = new Dictionary<TState, StateMachineCommon<TObject, TState>>();
		}
		if (!StateMap.TryAdd(state, node))
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)14, "状态重复添加", ("state", (object)state));
		}
		HasSubNodeInternal = true;
	}

	public bool Switch(TState state, bool triggerEvent = true, bool triggerSubNode = true, params object[] pairs)
	{
		if (CurrentNode == null)
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)14, "状态机没有启动", ("state", (object)state));
			return false;
		}
		StateMachineCommon<TObject, TState> state2 = GetState(state);
		if (state2 == null)
		{
			Log.Instance.Error((ELogModule)26, (ELogAuthor)14, "状态机切换失败，目标节点不存在", ("state", (object)state));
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
		StateMachineCommon<TObject, TState> currentNode = CurrentNode;
		currentNode.Exit(state2, triggerEvent, triggerSubNode, pairs);
		CurrentNode = state2;
		state2.Enter(currentNode, triggerEvent, triggerSubNode, pairs);
		OnSwitchState(currentNode, state2);
		return true;
	}
}
