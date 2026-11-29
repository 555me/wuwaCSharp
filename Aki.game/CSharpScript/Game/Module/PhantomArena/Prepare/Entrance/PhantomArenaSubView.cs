using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int InfoItem = 0;

		public const int BtnLeft = 1;

		public const int RewardRedDot = 2;

		public const int BtnLimit = 3;

		public const int BtnLevel = 4;

		public const int PanelTips = 5;

		public const int ItemSpine = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSubView phantomArenaSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					phantomArenaSubView.InfoComponent = new ActivitySubViewGeneralInfo();
					phantomArenaSubView.InfoComponent.SetData(phantomArenaSubView.ActivityBaseData);
					phantomArenaSubView.InfoComponent.SetClickFunc(phantomArenaSubView.OnClickConfirm);
					val2 = phantomArenaSubView.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)phantomArenaSubView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fc;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0168:
					val.GetResult();
					phantomArenaSubView.BtnLevel = new ButtonItem();
					phantomArenaSubView.BtnLevel.SetFunction(phantomArenaSubView.OnClickLevel);
					val2 = phantomArenaSubView.BtnLevel.CreateThenShowByActorAsync(((UActorComponent)phantomArenaSubView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01fc;
					IL_00c1:
					val.GetResult();
					phantomArenaSubView.InfoComponent.HideRemainTime();
					phantomArenaSubView.SetButtonUiActive(1, value: false);
					phantomArenaSubView.BtnLimit = new ButtonItem();
					phantomArenaSubView.BtnLimit.SetFunction(phantomArenaSubView.OnClickTask);
					val2 = phantomArenaSubView.BtnLimit.CreateThenShowByActorAsync(((UActorComponent)phantomArenaSubView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0168;
					IL_01fc:
					val.GetResult();
					phantomArenaSubView.RecommendQuestTips = new ActivityQuestTipsItem();
					val2 = phantomArenaSubView.RecommendQuestTips.CreateThenShowByActorAsync(((UActorComponent)phantomArenaSubView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				phantomArenaSubView.RecommendQuestTips.SetRewardButtonFunction(phantomArenaSubView.OnClickRecommend);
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

	private ActivitySubViewGeneralInfo? InfoComponent;

	private ActivityQuestTipsItem? RecommendQuestTips;

	private ButtonItem? BtnLimit;

	private ButtonItem? BtnLevel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(USpineSkeletonAnimationComponent))
		};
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

	protected override void OnBeforeShow()
	{
		string text = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "IdleF" : "IdleM");
		GetSpine(6).SetAnimation(0, text, true);
		RefreshInfo();
		BindRedDot();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnEventRefresh);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)CrossDayRefresh);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnEventQuestChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnEventRefresh));
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)CrossDayRefresh);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnEventQuestChange));
	}

	protected override void OnRefreshView()
	{
		RefreshInfo();
		BindRedDot();
	}

	private void RefreshInfo()
	{
		InfoComponent.SetBtnText("PhantomBattle_1103");
		InfoComponent?.RefreshFunction();
		var (flag, text) = PhantomArenaModel.Instance.IsInLimitTime(ActivityBaseData.Id);
		BtnLimit?.SetUiActive(flag);
		if (flag)
		{
			BtnLimit?.SetText(text);
		}
		RefreshRecommend();
		RefreshLevel();
	}

	private void RefreshRecommend()
	{
		PhantomArenaActivityData phantomArenaActivityData = ActivityBaseData as PhantomArenaActivityData;
		RecommendQuestTips.SetContentByTextId(phantomArenaActivityData.RecommendQuestTips);
		RecommendQuestTips.SetUiActive(phantomArenaActivityData.RecommendQuestId > 0 && !QuestNewModel.Instance.CheckQuestFinished(phantomArenaActivityData.RecommendQuestId));
	}

	private void RefreshLevel()
	{
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		int masterLevel = instance.GetMasterLevel(ActivityBaseData.Id);
		int masterLevelMax = instance.GetMasterLevelMax(ActivityBaseData.Id);
		BtnLevel?.SetLocalTextNew("PhantomBattle_1025", masterLevel, masterLevelMax);
	}

	private void OnClickConfirm(ActivityBaseData? data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, (ActivityViewJumpClickLogData logData) =>
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaEntranceView, ActivityBaseData.Id);
			logData.i_scene = 3;
		});
	}

	private void OnClickTask(int _)
	{
		BattleShopViewOpenParam param = new BattleShopViewOpenParam
		{
			TabViewName = EUiTabViewName.PhantomArenaEntranceTaskTabView,
			ActivityId = ActivityBaseData.Id
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaEntranceShopMainView, param);
	}

	private void OnClickLevel(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMasterInfoView, ActivityBaseData.Id);
	}

	private void OnClickRecommend()
	{
		PhantomArenaActivityData phantomArenaActivityData = ActivityBaseData as PhantomArenaActivityData;
		if (phantomArenaActivityData.RecommendQuestId > 0 && !QuestNewModel.Instance.CheckQuestFinished(phantomArenaActivityData.RecommendQuestId))
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, phantomArenaActivityData.RecommendQuestId);
		}
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	private void CrossDayRefresh()
	{
		RefreshInfo();
	}

	private void OnEventRefresh(int activityId)
	{
		RefreshInfo();
	}

	private void OnEventQuestChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state >= 3)
		{
			RefreshInfo();
		}
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		BtnLimit.BindRedDot(ERedDotName.RedDotPhantomArenaLimitReward, ActivityBaseData.Id);
		BtnLevel.BindRedDot(ERedDotName.RedDotPhantomArenaLevelReward, ActivityBaseData.Id);
		InfoComponent?.GetFunctional()?.FunctionButton?.BindRedDot(ERedDotName.RedDotPhantomArenaActivity, ActivityBaseData.Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
	}

	private void UnBindRedDot()
	{
		BtnLimit.UnBindRedDot();
		BtnLevel.UnBindRedDot();
		InfoComponent?.GetFunctional()?.FunctionButton?.UnBindRedDot();
	}

	protected override void OnTimer(float gap)
	{
		var (flag, text) = PhantomArenaModel.Instance.IsInLimitTime(ActivityBaseData.Id);
		BtnLimit?.SetUiActive(flag);
		if (flag)
		{
			BtnLimit?.SetText(text);
		}
	}
}
