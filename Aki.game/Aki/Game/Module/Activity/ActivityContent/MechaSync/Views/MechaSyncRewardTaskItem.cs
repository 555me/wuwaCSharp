using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncRewardTaskItem : GridProxyAbstract<ConditionTask>
{
	private enum EComponents
	{
		ItemSelf,
		TxtName,
		TxtNum,
		HorizontalScroll,
		RewardItem,
		PnlRight,
		BtnClaim,
		PnlDoing,
		PnlDone
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncRewardTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncRewardTaskItem mechaSyncRewardTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncRewardTaskItem.BtnClaimItem = new ButtonItem();
					mechaSyncRewardTaskItem.BtnClaimItem.SetFunction(mechaSyncRewardTaskItem.OnClickBtnClaim);
					UniTask val = mechaSyncRewardTaskItem.BtnClaimItem.OnlyCreateByActorAsync(((UActorComponent)mechaSyncRewardTaskItem.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private ButtonItem? BtnClaimItem;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			Func<ActivitySmallItemGrid> gridProxyCreateFunction = () => new ActivitySmallItemGrid();
			UUIItem? item = GetItem(4);
			AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
			RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		}
	}

	protected override void OnBeforeDestroy()
	{
		RewardScrollView = null;
		BtnClaimItem = null;
	}

	public override void Refresh(ConditionTask data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSyncTask = MechaSyncConfig.Instance.GetMechaSyncTask(data.Id);
		if (!mechaSyncTask.HasValue)
		{
			ClearRow();
			return;
		}
		MechaSyncTask value = mechaSyncTask.Value;
		RefreshName(value.TaskName);
		RefreshProgress(data);
		value = mechaSyncTask.Value;
		RefreshReward(value.DropId, data.Status);
		RefreshState(data.Status);
	}

	private void ClearRow()
	{
		SetBtnClaimState(canClaim: false);
		GetText(1).SetText(string.Empty, true);
		GetText(2).SetText(string.Empty, true);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		RewardScrollView?.RefreshByData(new List<IItemGridData>());
	}

	private void RefreshName(string? taskName)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), taskName);
	}

	private void RefreshProgress(ConditionTask data)
	{
		GetText(2).SetText($"{Math.Min(data.Current, data.Target)}/{data.Target}", true);
	}

	private void RefreshState(ConditionTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		bool uIActive = (int)status == 0;
		bool btnClaimState = (int)status == 1;
		bool uIActive2 = (int)status == 2;
		SetBtnClaimState(btnClaimState);
		GetItem(7).SetUIActive(uIActive);
		GetItem(8).SetUIActive(uIActive2);
	}

	private void SetBtnClaimState(bool canClaim)
	{
		BtnClaimItem?.SetUiActive(canClaim);
		BtnClaimItem?.SetRedDotVisible(canClaim);
	}

	private void RefreshReward(int dropId, ConditionTaskState status)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (RewardScrollView == null)
		{
			return;
		}
		bool hasClaimed = (int)status == 2;
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(dropId))
		{
			list.Add(new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = hasClaimed
			});
		}
		RewardScrollView.RefreshByData(list);
	}

	private void OnClickBtnClaim(int _)
	{
		List<int> list = ActivityMechaSyncController.Instance.MyActivityData?.GetClaimableTaskIds();
		if (list != null && list.Count != 0)
		{
			ActivityMechaSyncController.Instance.RequestBatchReward(ActivityMechaSyncController.Instance.MyActivityId, list);
		}
	}
}
