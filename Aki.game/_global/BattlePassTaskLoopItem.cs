using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassTaskLoopItem : GridProxyAbstract<BattlePassTaskData>
{
	private enum EComponents
	{
		TaskDescriptionText,
		CompleteText,
		SprDone,
		RunningTip,
		SkipToBtn,
		CommonItem,
		TakeRewardBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsyncInternal_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassTaskLoopItem _003C_003E4__this;

		public BattlePassTaskData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassTaskLoopItem battlePassTaskLoopItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0152;
					}
					battlePassTaskLoopItem.DataCache = data;
					battlePassTaskLoopItem.CommonItemGrid.Refresh(data.RewardItemList[0]);
					if (battlePassTaskLoopItem.SkipToButtonItem != null)
					{
						goto IL_00ce;
					}
					battlePassTaskLoopItem.SkipToButtonItem = new BattlePassTaskLoopItemButton();
					val2 = battlePassTaskLoopItem.SkipToButtonItem.CreateByActorAsync(((UActorComponent)battlePassTaskLoopItem.GetButton(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsyncInternal_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_00ce;
				IL_00ce:
				if (battlePassTaskLoopItem.RewardButtonItem == null)
				{
					battlePassTaskLoopItem.RewardButtonItem = new BattlePassTaskLoopItemButton();
					val2 = battlePassTaskLoopItem.RewardButtonItem.CreateByActorAsync(((UActorComponent)battlePassTaskLoopItem.GetButton(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsyncInternal_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0152;
				}
				goto IL_0159;
				IL_0152:
				val.GetResult();
				goto IL_0159;
				IL_0159:
				battlePassTaskLoopItem.SkipToButtonItem.RefreshTextByTextId("CollectActivity_Button_ahead");
				battlePassTaskLoopItem.RewardButtonItem.RefreshTextByTextId("CollectActivity_state_CanRecive");
				((ULGUIBehaviour)battlePassTaskLoopItem.GetButton(4)).RootUIComp.Get().SetUIActive(data.TaskState == EBattlePassTaskState.Running && data.SkipId.HasValue);
				((ULGUIBehaviour)battlePassTaskLoopItem.GetButton(6)).RootUIComp.Get().SetUIActive(data.TaskState == EBattlePassTaskState.WaitTakeReward);
				((UUIItem)battlePassTaskLoopItem.GetText(3)).SetUIActive(data.TaskState == EBattlePassTaskState.Running && !data.SkipId.HasValue);
				((UUIItem)battlePassTaskLoopItem.GetSprite(2)).SetUIActive(data.TaskState == EBattlePassTaskState.FinishedAndHasTaken);
				battlePassTaskLoopItem.TaskId = data.TaskId;
				BattlePassTask value = BattlePassConfig.Instance.GetBattlePassTask(battlePassTaskLoopItem.TaskId).Value;
				string taskName = value.TaskName;
				LguiUtil.Instance.SetLocalTextNew(battlePassTaskLoopItem.GetText(0), taskName);
				battlePassTaskLoopItem.GetText(1).SetText(data.CurrentProgress + "/" + data.TargetProgress, true);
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

	private CommonItemSmallItemGrid? CommonItemGrid;

	private BattlePassTaskLoopItemButton? SkipToButtonItem;

	private BattlePassTaskLoopItemButton? RewardButtonItem;

	private int TaskId;

	private BattlePassTaskData? DataCache;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickSkipToBtn));
		num++;
		span2[num] = (6, new Action(OnClickTakeRewardBtn));
		BtnBindInfo = list2;
	}

	private void OnClickSkipToBtn()
	{
		int? num = DataCache?.SkipId;
		if (num.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.OnBattlePassSkip, num.Value);
		}
	}

	private void OnClickTakeRewardBtn()
	{
		BattlePassController.Instance.TryRequestTaskList(new List<int> { TaskId });
	}

	protected override void OnStart()
	{
		CommonItemGrid = new CommonItemSmallItemGrid();
		CommonItemGrid.Initialize(((UActorComponent)GetItem(5)).GetOwner());
	}

	public override void Refresh(BattlePassTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsyncInternal(data));
	}

	[AsyncStateMachine(typeof(_003CRefreshAsyncInternal_003Ed__11))]
	private UniTask RefreshAsyncInternal(BattlePassTaskData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsyncInternal_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsyncInternal_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
