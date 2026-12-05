using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityMowingSubView : ActivitySubViewBase
{
	private class EActivityMowingComponents
	{
		public const int TitleItem = 0;

		public const int TxtTitle = 1;

		public const int DescItem = 2;

		public const int TxtDesc = 3;

		public const int RewardItem = 4;

		public const int RewardScrollView = 5;

		public const int FunctionItem = 6;

		public const int PnlAactive = 7;

		public const int RewardButtonItem = 8;

		public const int BtnEnter = 9;

		public const int TxtTime = 10;

		public const int PnlButton = 11;

		public const int RedDot = 12;

		public const int TxtCondition = 13;

		public const int TxtConfirm = 14;

		public const int BtnReward = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMowingSubView activityMowingSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityMowingSubView.GetItem(6);
					activityMowingSubView.FunctionalComponent = new ActivityFunctionalArea(activityMowingSubView.ActivityBaseData);
					UniTask val = activityMowingSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private ActivityMowingData? MowingData;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private ActivityFunctionalArea? FunctionalComponent;

	private readonly Func<CommonItemSmallItemGrid> CreatePropItem = () => new CommonItemSmallItemGrid();

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnClickBtnReward));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreatePropItem);
		FunctionalComponent.SetRewardButtonFunction(OnClickBtnReward);
		FunctionalComponent.FunctionButton.SetFunction(OnClickBtnEnter);
	}

	protected override void OnSetData()
	{
		MowingData = ActivityBaseData as ActivityMowingData;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnRefreshView()
	{
		RefreshText();
		RefreshRewards();
		RefreshState();
		RefreshRedDot();
		NewInstanceCheck();
	}

	private void NewInstanceCheck()
	{
		bool flag = MowingData.IsNewInstanceOpen();
		bool preGuideQuestFinishState = MowingData.GetPreGuideQuestFinishState();
		if (flag & preGuideQuestFinishState)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityMowing_Newlevelunlock", (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
		}
	}

	protected override void OnTimer(float gap)
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UUIItem)GetText(10)).SetUIActive(flag);
		if (flag)
		{
			GetText(10).SetText(text, true);
		}
	}

	private void RefreshText()
	{
		string title = MowingData.GetTitle();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(title, true);
		}
		string desc = MowingData.GetDesc();
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(desc, true);
		}
		UUIText? text3 = GetText(14);
		if (text3 != null)
		{
			text3.ShowTextNew("CollectActivity_Button_ahead");
		}
	}

	private void RefreshRewards()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardScrollView.RefreshByData(previewReward);
	}

	private void RefreshState()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	private void RefreshRedDot()
	{
		bool rewardRedDotVisible = MowingData.IsHaveRewardToGet();
		FunctionalComponent.SetRewardRedDotVisible(rewardRedDotVisible);
		bool flag = MowingData.IsNewInstanceOpen();
		bool preGuideQuestFinishState = MowingData.GetPreGuideQuestFinishState();
		FunctionalComponent.FunctionButton.SetRedDotVisible(preGuideQuestFinishState & flag);
	}

	private void OnClickBtnReward()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, MowingData.GetRewardViewData());
	}

	private void OnClickBtnEnter()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!MowingData.GetPreGuideQuestFinishState())
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, MowingData.GetUnFinishPreGuideQuestId());
			}
			else
			{
				WorldMapViewOpenParams data = new WorldMapViewOpenParams
				{
					MarkId = ConfigCommonParamById.GetIntConfig("MowingMark").GetValueOrDefault(),
					MarkType = (EMarkType)ConfigCommonParamById.GetIntConfig("MowingMarkType").GetValueOrDefault(),
					OpenFogId = 0
				};
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
				MowingData.ReadNewInstance();
			}
		});
	}
}
