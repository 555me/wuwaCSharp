using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchLimitRewardView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int TextureCardImage = 1;

		public const int TextCardName = 2;

		public const int ScrollLayoutTask = 3;

		public const int ItemTask = 4;

		public const int ButtonCardDetail = 5;

		public const int LayoutTab = 6;

		public const int ItemTab = 7;

		public const int ItemProgress = 8;

		public const int TextRemainTime = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchLimitRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Expected Obj, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchLimitRewardView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals24.ActivityData = FloroRanchModel.Instance.GetActivityData();
					PopupCaptionItem popupCaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals24.GetItem(0));
					popupCaptionItem.SetTitle(CS_0024_003C_003E8__locals24.ActivityData.GetTitle());
					popupCaptionItem.SetHelpBtnActive(state: false);
					popupCaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals24.OnCloseBtnClick);
					CS_0024_003C_003E8__locals24.TabLayout = new GenericLayout<FloroRanchTaskTabItem, FloroRanchTaskTab>((UUILayoutBase)(object)CS_0024_003C_003E8__locals24.GetHorizontalLayout(6), CS_0024_003C_003E8__locals24.CreateTabItem);
					CS_0024_003C_003E8__locals24.TaskLayout = new GenericScrollViewNew<FloroRanchTaskItem, FloroRanchTaskData>(CS_0024_003C_003E8__locals24.GetScrollViewWithScrollbar(3), CS_0024_003C_003E8__locals24.CreateTaskItem);
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals24.ProgressItem = new FloroRanchMilestoneItem();
					list.Add(CS_0024_003C_003E8__locals24.ProgressItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals24.ProgressItem.OnClickToGet = CS_0024_003C_003E8__locals24.OnClickGetProgressReward;
					CS_0024_003C_003E8__locals24.AddChild(CS_0024_003C_003E8__locals24.ProgressItem);
					List<FloroRanchTaskTab> taskTabList = FloroRanchModel.Instance.GetTaskTabList();
					list.Add(CS_0024_003C_003E8__locals24.TabLayout.RefreshByDataAsync(taskTabList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals24.RefreshTaskLayout();
				CS_0024_003C_003E8__locals24.RefreshProgressItem();
				CS_0024_003C_003E8__locals24.TabLayout.SelectGridProxy(0);
				CS_0024_003C_003E8__locals24.RefreshTimeText();
				CS_0024_003C_003E8__locals24.TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
				{
					CS_0024_003C_003E8__locals24.RefreshTimeText();
				}), 1000f, 1f, (Stat)null, (string)null, true);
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

	private FloroRanchActivityData ActivityData;

	private EFloroRanchTaskTabType CurTaskTabType = EFloroRanchTaskTabType.Dungeon;

	private GenericLayout<FloroRanchTaskTabItem, FloroRanchTaskTab> TabLayout;

	private GenericScrollViewNew<FloroRanchTaskItem, FloroRanchTaskData> TaskLayout;

	private TimerHandle TimerHandle;

	private FloroRanchMilestoneItem ProgressItem;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnCardDetailBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshView));
	}

	private void RefreshTaskLayout()
	{
		List<FloroRanchTaskData> taskDataByTabType = FloroRanchModel.Instance.GetActivityData().GetTaskDataByTabType(CurTaskTabType);
		TaskLayout.RefreshByData(taskDataByTabType, () =>
		{
			TaskLayout.ScrollToTop(0);
		}, playGridAnim: true);
	}

	private void RefreshProgressItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		List<FloroRanchMilestoneData> floroRanchMilestoneDataList = ActivityData.GetFloroRanchMilestoneDataList();
		int milestoneItemCount = ActivityData.GetMilestoneItemCount();
		ProgressItem.RefreshProgressItem(milestoneItemCount, floroRanchMilestoneDataList);
	}

	private void RefreshTimeText()
	{
		if (!ActivityData.IsInLimitTime())
		{
			RemoveTimeHandle();
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
			return;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.GetLimitTimeActivityEndTime(), localTextNew);
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void RemoveTimeHandle()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimeHandle();
	}

	private void OnRefreshView(int activityId)
	{
		if (ActivityData.Id == activityId)
		{
			TabLayout.RefreshWithoutDataSync();
			RefreshTaskLayout();
			RefreshProgressItem();
		}
	}

	private void OnTabClickCallBack(int gridIndex, EFloroRanchTaskTabType taskTabType)
	{
		TabLayout.SelectGridProxy(gridIndex);
		CurTaskTabType = taskTabType;
		RefreshTaskLayout();
	}

	private void OnTaskClickCallBack()
	{
		List<int> floroRanchReceivableTaskIds = ActivityData.GetFloroRanchReceivableTaskIds(isLimitTask: true, CurTaskTabType);
		FloroRanchController.Instance.RequestTaskReward(floroRanchReceivableTaskIds.ToArray());
	}

	private void OnClickGetProgressReward()
	{
		List<int> floroRanchReceivableMilestoneIds = ActivityData.GetFloroRanchReceivableMilestoneIds();
		if (floroRanchReceivableMilestoneIds.Count > 0)
		{
			FloroRanchController.Instance.RequestMilestoneReward(floroRanchReceivableMilestoneIds.ToArray());
		}
	}

	private FloroRanchTaskTabItem CreateTabItem()
	{
		return new FloroRanchTaskTabItem
		{
			OnToggleCallBack = OnTabClickCallBack
		};
	}

	private FloroRanchTaskItem CreateTaskItem()
	{
		return new FloroRanchTaskItem
		{
			OnGetBtnClick = OnTaskClickCallBack
		};
	}

	private void OnCardDetailBtnClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchActivity floroRanchParamConfig = ActivityData.GetFloroRanchParamConfig();
		int cardItemId = floroRanchParamConfig.CardItemId;
		ItemController.Instance.OpenItemTipsByItemId(cardItemId);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
