using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.VehicleStream.StateMachine.States;

namespace CSharpScript.Game.Module.VehicleStream.StateMachine;

public class VehicleStateMachine
{
	private readonly Dictionary<EVehicleStateType, VehicleStateBase> StateMap = new Dictionary<EVehicleStateType, VehicleStateBase>();

	private VehicleStateBase? CurrentNode;

	public bool Start(EVehicleStateType state)
	{
		if (CurrentNode != null)
		{
			Log.Instance.Error((ELogModule)306, (ELogAuthor)19, "状态机重复启动", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return false;
		}
		CurrentNode = GetState(state);
		if (CurrentNode == null)
		{
			return false;
		}
		CurrentNode.Enter(EVehicleStateType.None);
		return true;
	}

	public void Destroy()
	{
		foreach (VehicleStateBase value in StateMap.Values)
		{
			value.Destroy();
		}
	}

	public void Update(float delta)
	{
		if (CurrentNode != null)
		{
			CurrentNode.Update(delta);
		}
	}

	public void OnEnterPlayerRange()
	{
		if (CurrentNode != null)
		{
			CurrentNode.OnEnterPlayerRange();
		}
	}

	public void OnLeavePlayerRange()
	{
		if (CurrentNode != null)
		{
			CurrentNode.OnLeavePlayerRange();
		}
	}

	public bool Switch(EVehicleStateType state, string? reason = null)
	{
		if (CurrentNode == null)
		{
			Log.Instance.Error((ELogModule)306, (ELogAuthor)19, "状态机没有开始", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return false;
		}
		VehicleStateBase state2 = GetState(state);
		if (state2 == null)
		{
			return false;
		}
		EVehicleStateType state3 = CurrentNode.State;
		CurrentNode.Exit(state);
		CurrentNode = state2;
		CurrentNode.Enter(state3, reason);
		return true;
	}

	public void AddState(EVehicleStateType stateType, VehicleStateBase state)
	{
		if (StateMap.ContainsKey(stateType))
		{
			Log.Instance.Error((ELogModule)306, (ELogAuthor)19, "状态重复添加", new ReadOnlySpan<(string, object)>(("state", (object)stateType)));
		}
		else
		{
			StateMap[stateType] = state;
		}
	}

	public VehicleStateBase? GetState(EVehicleStateType state)
	{
		if (!StateMap.TryGetValue(state, out VehicleStateBase value))
		{
			Log.Instance.Error((ELogModule)306, (ELogAuthor)19, "状态不存在", new ReadOnlySpan<(string, object)>(("state", (object)state)));
		}
		return value;
	}

	public EVehicleStateType GetCurrentState()
	{
		return CurrentNode?.State ?? EVehicleStateType.None;
	}
}
