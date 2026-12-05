using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LongShanTaskItem : GridProxyAbstract<LongShanTaskInfo>
{
	private class EComponents
	{
		public const int JumpBtn = 0;

		public const int GetBtn = 1;

		public const int DoingText = 2;

		public const int FinishItem = 3;

		public const int TxtName = 4;

		public const int ProgressText = 5;

		public const int RewardScroll = 6;

		public const int ItemLockPanel = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LongShanTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LongShanTaskItem longShanTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (longShanTaskItem.GetItem(7) == null)
					{
						goto IL_00c5;
					}
					longShanTaskItem.PanelLock = new FunctionalPanelConditionLock();
					UniTask val = longShanTaskItem.PanelLock.CreateByActorAsync(((UActorComponent)longShanTaskItem.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				longShanTaskItem.PanelLock.ButtonCallBack = longShanTaskItem.OnClickLockButton;
				longShanTaskItem.PanelLock.SetTextByTextId("QiqiuThemeUnlock");
				goto IL_00c5;
				IL_00c5:
				longShanTaskItem.RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(longShanTaskItem.GetScrollViewWithScrollbar(6), longShanTaskItem.CreatePropItem);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int TaskId;

	private LongShanTaskInfo? TaskInfo;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private FunctionalPanelConditionLock? PanelLock;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickJump));
		num++;
		span2[num] = (1, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(LongShanTaskInfo data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		TaskInfo = data;
		TaskId = data.Id;
		LongShanTask value = ConfigLongShanTaskById.GetConfig(TaskId, true).Value;
		List<TItem> list = new List<TItem>();
		for (int i = 0; i < value.TaskRewardLength; i++)
		{
			DicIntInt value2 = value.TaskReward(i).Value;
			int key = value2.Key;
			value2 = value.TaskReward(i).Value;
			int value3 = value2.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(data.IsFinished && !data.IsTaken);
		GetItem(3).SetUIActive(data.IsTaken);
		GetItem(2).SetUIActive(!data.IsFinished && value.JumpId == 0);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!data.IsFinished && data.UnlockConditionFinish && value.JumpId > 0);
		PanelLock?.SetUiActive(!data.IsFinished && !data.UnlockConditionFinish && value.JumpId > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value.TaskName);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "LongShanStage_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
	}

	private bool IsConditionFinished(int conditionId)
	{
		foreach (int finishCondition in TaskInfo.FinishConditions)
		{
			if (conditionId == finishCondition)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickLockButton()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		LongShanTaskInfo? taskInfo = TaskInfo;
		if (taskInfo != null && taskInfo.UnlockConditionFinish)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(TaskInfo.UnlockConditionId);
		foreach (int conditionId in groupConditionIds)
		{
			Condition value = ConditionConfig.Instance.GetConditionConfig(conditionId).Value;
			int accessType = -1;
			if (value.AccessId != 0)
			{
				AccessPath value2 = GetWayConfig.Instance.GetConfigById(value.AccessId).Value;
				accessType = value2.SkipName;
			}
			ActivityConditionData item = new ActivityConditionData
			{
				ConditionId = conditionId,
				ConditionTextId = value.Description,
				IsFinished = IsConditionFinished(conditionId),
				AccessId = value.AccessId,
				AccessType = accessType
			};
			list.Add(item);
		}
		ConditionGroupData param = new ConditionGroupData(TaskInfo.UnlockConditionId, list, null);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void OnClickJump()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LongShanTask value = ConfigLongShanTaskById.GetConfig(TaskId, true).Value;
		SkipTaskManager.RunByConfigId(value.JumpId);
	}

	private void OnClickGetButton()
	{
		ActivityLongShanController.Instance.TakeTaskReward(TaskId);
	}
}
