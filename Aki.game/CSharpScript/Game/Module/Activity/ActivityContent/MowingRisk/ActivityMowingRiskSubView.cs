using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class ActivityMowingRiskSubView : ActivitySubViewBase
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

		public const int BtnRewardItem = 8;

		public const int BtnEnter = 9;

		public const int TxtTime = 10;

		public const int PnlButton = 11;

		public const int RedDot = 12;

		public const int TxtCondition = 13;

		public const int TxtConfirm = 14;

		public const int BtnCircle = 15;

		public const int RewardText = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnClickBtnEnter_003Eb__20_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingRiskSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMowingRiskSubView activityMowingRiskSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityMowingRiskSubView.OnClickBtnEnterAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickBtnEnter_003Eb__20_1_003Ed>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingRiskSubView _003C_003E4__this;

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
			ActivityMowingRiskSubView activityMowingRiskSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityMowingRiskSubView.GetItem(6);
					activityMowingRiskSubView.FunctionalComponent = new ActivityFunctionalArea(activityMowingRiskSubView.ActivityBaseData);
					UniTask val = activityMowingRiskSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				RedDotController.Instance.BindRedDot(ERedDotName.RedDotMowingRiskReward, activityMowingRiskSubView.GetItem(12));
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnClickBtnEnterAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMowingRiskSubView _003C_003E4__this;

		private MowingRiskModel _003Cmodel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMowingRiskSubView activityMowingRiskSubView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				_003Cmodel_003E5__2 = MowingRiskModel.Instance;
				Nullable config = ConfigRiskHarvestActivityInfoByActivityId.GetConfig(activityMowingRiskSubView.ActivityBaseData.Id, true);
				if (config.HasValue)
				{
					QuestNewModel instance = QuestNewModel.Instance;
					RiskHarvestActivityInfo value = config.Value;
					if (!instance.CheckQuestFinished(value.QuestId))
					{
						InstanceDungeonEntranceController instance2 = InstanceDungeonEntranceController.Instance;
						value = config.Value;
						val = instance2.EnterEntrance(value.EntranceId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickBtnEnterAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00c8;
					}
					WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
					value = config.Value;
					worldMapViewOpenParams.MarkId = value.MarkId;
					worldMapViewOpenParams.MarkType = EMarkType.None;
					worldMapViewOpenParams.OpenFogId = 0;
					WorldMapViewOpenParams data = worldMapViewOpenParams;
					WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
					goto IL_0195;
				}
				if (_003Cmodel_003E5__2.IsPreQuestFinished)
				{
					WorldMapViewOpenParams data2 = new WorldMapViewOpenParams
					{
						MarkId = _003Cmodel_003E5__2.MapMarkId,
						MarkType = (EMarkType)_003Cmodel_003E5__2.MapMarkType,
						OpenFogId = 0
					};
					WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
					goto IL_0195;
				}
				UiManager.Instance.OpenView(EUiViewName.QuestView, _003Cmodel_003E5__2.UnFinishPreGuideQuestId);
				goto end_IL_000e;
				IL_00c8:
				val.GetResult();
				goto IL_0195;
				IL_0195:
				_003Cmodel_003E5__2.SetCurrentInstancesOld();
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, _003Cmodel_003E5__2.ActivityData.Id);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private ActivityFunctionalArea? FunctionalComponent;

	protected override void OnRegisterComponent()
	{
		int num = 17;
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
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnClickBtnReward));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotMowingRiskReward, GetItem(12));
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreatePropItem);
		FunctionalComponent.SetRewardButtonFunction(OnClickBtnReward);
		FunctionalComponent.FunctionButton.SetFunction(OnClickBtnEnter);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	protected override void OnSetData()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MowingRiskOnGetReward, (Action)RefreshRewardCountText);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MowingRiskOnGetReward, (Action)RefreshRewardCountText);
	}

	protected override void OnRefreshView()
	{
		RefreshText();
		RefreshRewards();
		RefreshState();
		RefreshRedDot();
		TryShowNewInstanceTips();
		RefreshRewardCountText();
	}

	private void TryShowNewInstanceTips()
	{
		MowingRiskModel instance = MowingRiskModel.Instance;
		if (instance.IsNewInstanceOpen && instance.IsPreQuestFinished)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityMowing_Newlevelunlock");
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
		MowingRiskModel instance = MowingRiskModel.Instance;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), instance.ActivityTitleTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), instance.ActivityDescriptionTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "CollectActivity_Button_ahead");
	}

	public void RefreshRewardCountText()
	{
		(int, int) rewardCount = MowingRiskModel.Instance.GetRewardCount();
		UUIText? text = GetText(16);
		if (text != null)
		{
			text.SetText($"{rewardCount.Item1}/{rewardCount.Item2}", true);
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
		MowingRiskModel instance = MowingRiskModel.Instance;
		FunctionalComponent.SetRewardRedDotVisible(instance.HasAnyReward);
		FunctionalComponent.FunctionButton.SetRedDotVisible(instance.IsNewInstanceOpen);
		EventSystem.Instance.Emit(EEventName.MowingRiskOnRefreshRewardRedDot);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
	}

	private void OnClickBtnReward()
	{
		MowingRiskModel instance = MowingRiskModel.Instance;
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, instance.BuildActivityRewardViewData(), (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.IsViewOpen(EUiViewName.CommonActivityView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}

	private void OnClickBtnEnter()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			UiAsyncTask task = new UiAsyncTask("ActivityMowingRiskSubView.OnClickBtnEnterAsync", [AsyncStateMachine(typeof(_003C_003COnClickBtnEnter_003Eb__20_1_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003COnClickBtnEnter_003Eb__20_1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003COnClickBtnEnter_003Eb__20_1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		});
	}

	[AsyncStateMachine(typeof(_003COnClickBtnEnterAsync_003Ed__21))]
	private UniTask OnClickBtnEnterAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickBtnEnterAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickBtnEnterAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
