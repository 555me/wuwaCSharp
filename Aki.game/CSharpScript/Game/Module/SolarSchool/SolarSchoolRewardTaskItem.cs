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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRewardTaskItem : GridProxyAbstract<ConditionTask>
{
	private class EComponents
	{
		public const int NameText = 0;

		public const int NumText = 1;

		public const int RewardScroll = 2;

		public const int RewardItem = 3;

		public const int DoingItem = 4;

		public const int GetBtn = 5;

		public const int FinishItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRewardTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRewardTaskItem solarSchoolRewardTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolRewardTaskItem.GetButtonItem = new SolarSchoolBtnItem();
					UniTask val = solarSchoolRewardTaskItem.GetButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolRewardTaskItem.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				solarSchoolRewardTaskItem.GetButtonItem.SetClickCallback(solarSchoolRewardTaskItem.OnClickGetButton);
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

	private SolarSchoolActivityData? ActivityData;

	private Nullable TaskType;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private UUIExtendToggle? RootToggle;

	private SolarSchoolBtnItem? GetButtonItem;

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
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickGetButton()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		List<ConditionTask> taskList = ActivityData.GetTaskList(TaskType.Value);
		List<int> list = new List<int>();
		foreach (ConditionTask item in taskList)
		{
			if ((int)item.Status == 1)
			{
				list.Add(item.Id);
			}
		}
		if (list.Count > 0)
		{
			SolarSchoolController.Instance.GetRewardTaskReward(TaskType.Value, list);
		}
	}

	public void SetActivityDataAndType(SolarSchoolActivityData data, SolarSchoolTaskType taskType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ActivityData = data;
		TaskType = taskType;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		RootToggle = (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
		UUIExtendToggle? rootToggle = RootToggle;
		if (rootToggle != null)
		{
			rootToggle.SetToggleGroup((AActor)null);
		}
		UUIExtendToggle? rootToggle2 = RootToggle;
		if (rootToggle2 != null)
		{
			rootToggle2.SetToggleStateForce((EToggleState)0, false, true, false);
		}
		UUIExtendToggle? rootToggle3 = RootToggle;
		if (rootToggle3 != null)
		{
			rootToggle3.CanExecuteChange.Bind((Func<bool>)(() => false));
		}
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(2), InitGridItem);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? rootToggle = RootToggle;
		if (rootToggle != null)
		{
			((FScriptDelegate)rootToggle.CanExecuteChange).Unbind();
		}
		RootToggle = null;
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	public override void Refresh(ConditionTask data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolTaskById.GetConfig(data.Id, true);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			SolarSchoolTask value = config.Value;
			instance.SetLocalTextNew(text, value.TaskName);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SolarSchoolRewardCounting", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
			ConditionTaskState status = data.Status;
			bool uIActive = (int)status == 0;
			bool flag = (int)status == 1;
			bool flag2 = (int)status == 2;
			GetItem(4).SetUIActive(uIActive);
			GetButtonItem?.SetUiActive(flag);
			GetButtonItem?.SetRedDotVisible(flag);
			GetItem(6).SetUIActive(flag2);
			value = config.Value;
			RefreshReward(value.DropId, flag2);
		}
	}

	private void RefreshReward(int dropId, bool hasClaimed)
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			ItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = hasClaimed
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
	}
}
