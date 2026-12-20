using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityCondition;

internal sealed class ActivityConditionGroup : ActivityConditionBase
{
	private List<ActivityConditionBase> Children = new List<ActivityConditionBase>();

	private EActivityConditionLogic Logic;

	protected override bool CanListenInternal
	{
		get
		{
			if (Children.Count == 0)
			{
				return false;
			}
			foreach (ActivityConditionBase child in Children)
			{
				if (!child.CanListen)
				{
					return false;
				}
			}
			return true;
		}
	}

	internal bool Initialize(int groupId, EActivityConditionLogic logic, List<ActivityConditionBase> children)
	{
		return InitializeCore(groupId, () => InitializeChildren(groupId, logic, children));
	}

	protected override bool OnCheck()
	{
		if (Children.Count == 0)
		{
			return false;
		}
		foreach (ActivityConditionBase child in Children)
		{
			ThrowIfChildInvalid(child);
		}
		if (Logic == EActivityConditionLogic.Or)
		{
			foreach (ActivityConditionBase child2 in Children)
			{
				bool flag = ActivityConditionCenter.Instance.Check(child2);
				ThrowIfChildInvalid(child2);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}
		foreach (ActivityConditionBase child3 in Children)
		{
			bool flag2 = ActivityConditionCenter.Instance.Check(child3);
			ThrowIfChildInvalid(child3);
			if (!flag2)
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnClear()
	{
		for (int num = Children.Count - 1; num >= 0; num--)
		{
			ActivityConditionCenter.Instance.Release(Children[num]);
		}
		Children.Clear();
		Logic = EActivityConditionLogic.And;
	}

	private bool InitializeChildren(int groupId, EActivityConditionLogic logic, List<ActivityConditionBase> children)
	{
		Children = children;
		if (Children.Count == 0)
		{
			return false;
		}
		if (logic != EActivityConditionLogic.And && logic != EActivityConditionLogic.Or)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("groupId", groupId);
			buffer[1] = ("logic", logic);
			instance.Error((ELogModule)124, (ELogAuthor)59, "[ActivityCondition] 条件组逻辑类型非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Logic = logic;
		Action finishCallback = Recheck;
		foreach (ActivityConditionBase child in Children)
		{
			if (!child.SetFinishCallback(finishCallback))
			{
				return false;
			}
		}
		return true;
	}

	private static void ThrowIfChildInvalid(ActivityConditionBase child)
	{
		if (child.State != EActivityConditionState.Active)
		{
			throw new InvalidOperationException($"ActivityConditionGroup 子条件状态异常，ChildUniqueId:{child.UniqueId}, State:{child.State}");
		}
	}
}
