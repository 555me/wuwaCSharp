using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLimitTimeRewardView : UiTickViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int TaskScroll = 1;

		public const int TaskItem = 2;

		public const int SpecialTaskItem = 3;

		public const int DescriptText = 4;

		public const int LookBtn = 5;

		public const int TimeText = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLimitTimeRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolLimitTimeRewardView solarSchoolLimitTimeRewardView = _003C_003E4__this;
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
						goto IL_016b;
					}
					solarSchoolLimitTimeRewardView.ActivityData = solarSchoolLimitTimeRewardView.OpenParam as SolarSchoolActivityData;
					solarSchoolLimitTimeRewardView.CaptionItem = new SolarSchoolShortCaptionItem();
					val2 = solarSchoolLimitTimeRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLimitTimeRewardView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				solarSchoolLimitTimeRewardView.CaptionItem.SetNavCallbacks(solarSchoolLimitTimeRewardView.CloseSelf, solarSchoolLimitTimeRewardView.CloseSelf);
				string title = ConfigMultiTextLang.GetLocalTextNew("SolarSchoolLimitedTimeReward", (string)null) ?? "";
				solarSchoolLimitTimeRewardView.CaptionItem.SetTitle(title);
				solarSchoolLimitTimeRewardView.BottomItem = new SolarSchoolLimitTimeRewardBottomItem
				{
					OpenParam = solarSchoolLimitTimeRewardView.ActivityData
				};
				val2 = solarSchoolLimitTimeRewardView.BottomItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLimitTimeRewardView.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_016b;
				IL_016b:
				val.GetResult();
				solarSchoolLimitTimeRewardView.TaskLayout = new GenericScrollViewNew<SolarSchoolRewardTaskItem, ConditionTask>(solarSchoolLimitTimeRewardView.GetScrollViewWithScrollbar(1), solarSchoolLimitTimeRewardView.CreateTaskItem);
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

	private SolarSchoolShortCaptionItem? CaptionItem;

	private SolarSchoolLimitTimeRewardBottomItem? BottomItem;

	private GenericScrollViewNew<SolarSchoolRewardTaskItem, ConditionTask>? TaskLayout;

	private bool LimitTimeRewardOn = true;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(LookBtnClick));
		BtnBindInfo = list2;
	}

	private void LookBtnClick()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolActivityById.GetConfig(ActivityData.Id, true);
		if (config.HasValue)
		{
			SolarSchoolActivity value = config.Value;
			int limitAccDropId = value.LimitAccDropId;
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(limitAccDropId);
			ItemController.Instance.OpenItemTipsByItemId(dropPackagePreviewItemList[0].ItemData.ItemId);
		}
	}

	public SolarSchoolLimitTimeRewardView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SolarSchoolRewardTaskItem CreateTaskItem()
	{
		SolarSchoolRewardTaskItem solarSchoolRewardTaskItem = new SolarSchoolRewardTaskItem();
		solarSchoolRewardTaskItem.SetActivityDataAndType(ActivityData, (SolarSchoolTaskType)1);
		return solarSchoolRewardTaskItem;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnUpdateTaskInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnUpdateTaskInfo);
	}

	private void OnUpdateTaskInfo()
	{
		UpdateTaskScroll();
		BottomItem.RefreshView();
	}

	protected override void OnStart()
	{
		UpdateTaskScroll();
		TaskLayout?.PlayTurnAnimation();
		RefreshTimeText();
	}

	private void UpdateTaskScroll()
	{
		List<ConditionTask> taskListBySortId = ActivityData.GetTaskListBySortId((SolarSchoolTaskType)1);
		TaskLayout.RefreshByData(taskListBySortId);
	}

	protected override void OnAfterDestroy()
	{
		if (SolarSchoolGamePlayModel.Instance.IsInGamePlay)
		{
			SolarSchoolModel.Instance.ShowSettingView();
		}
	}

	protected override void OnTick(float delta)
	{
		if (LimitTimeRewardOn)
		{
			RefreshTimeText();
		}
	}

	private void RefreshTimeText()
	{
		if (!ActivityData.CheckIfInRewardTime())
		{
			LimitTimeRewardOn = false;
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
		else
		{
			string item = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData).Item2;
			GetText(6).SetText(item, true);
		}
	}
}
