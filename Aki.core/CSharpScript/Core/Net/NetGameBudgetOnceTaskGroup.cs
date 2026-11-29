using System;
using UnrealEngine;

namespace CSharpScript.Core.Net;

public class NetGameBudgetOnceTaskGroup : IGameBudgetOnceTaskGroup
{
	private FName GroupIdInternal;

	private int PriorityInternal;

	private Func<bool>? IsEmptyFuncInternal;

	private Action? ConsumeAction;

	public FName GroupId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GroupIdInternal;
		}
	}

	public int Priority => PriorityInternal;

	public bool IsEmpty()
	{
		return IsEmptyFuncInternal?.Invoke() ?? true;
	}

	public void Consume()
	{
		ConsumeAction?.Invoke();
	}

	public NetGameBudgetOnceTaskGroup(FName groupId, int priority, Func<bool> isEmptyFunc, Action consumeAction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GroupIdInternal = groupId;
		PriorityInternal = priority;
		IsEmptyFuncInternal = isEmptyFunc;
		ConsumeAction = consumeAction;
	}
}
