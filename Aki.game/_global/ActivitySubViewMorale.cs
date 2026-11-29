using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Morale;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewMorale : ActivitySubViewBase
{
	private static class EChildType
	{
		public const int ItemCommonPanel = 0;

		public const int ItemTipsRoot = 1;

		public const int TxtTips = 2;

		public const int ItemProgressRoot = 3;

		public const int ItemProgressPanel = 4;

		public const int ItemFinishTipsPanel = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewMorale _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewMorale activitySubViewMorale = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				AActor owner;
				UUIItem item;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)activitySubViewMorale).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c2;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0129:
					val.GetResult();
					activitySubViewMorale.CommonInfoPanel.HideRemainTime();
					activitySubViewMorale.CommonInfoPanel.SetBtnText("Morale_title_19");
					activitySubViewMorale.ScoreProgressPanel = new MoraleScoreProgressActivityPanel();
					val2 = activitySubViewMorale.ScoreProgressPanel.Init(activitySubViewMorale.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01c2;
					IL_007f:
					val.GetResult();
					activitySubViewMorale.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewMorale.CommonInfoPanel.SetData(activitySubViewMorale.ActivityBaseData);
					activitySubViewMorale.CommonInfoPanel.SetClickFunc(activitySubViewMorale.ClickCommonInfo);
					owner = ((UActorComponent)activitySubViewMorale.GetItem(0)).GetOwner();
					val2 = activitySubViewMorale.CommonInfoPanel.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0129;
					IL_01c2:
					val.GetResult();
					item = activitySubViewMorale.GetItem(5);
					activitySubViewMorale.FinishTipsSubPanel = new RecommendQuestTipsSubPanel();
					val2 = activitySubViewMorale.FinishTipsSubPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				activitySubViewMorale.FinishTipsSubPanel.SetTipsTxtByTextId("Morale_title_33");
				activitySubViewMorale.FinishTipsSubPanel.BindClickBtnTipsCallBack(activitySubViewMorale.OnTipsFinishNeedGetRewardHelpCallback);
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	public MoraleScoreProgressActivityPanel ScoreProgressPanel;

	public RecommendQuestTipsSubPanel FinishTipsSubPanel;

	protected new ActivityMoraleData? ActivityBaseData => (ActivityMoraleData)base.ActivityBaseData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, EventCloseView);
		CommonInfoPanel?.GetFunctional()?.FunctionButton?.BindRedDot(ERedDotName.Morale);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(EventCloseView));
		CommonInfoPanel?.GetFunctional()?.FunctionButton?.UnBindGivenUid(0);
	}

	protected override void OnRefreshView()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("Morale_title_20");
		}
		ScoreProgressPanel.UpdateData();
		UpdateTipsFinishNeedGetReward();
		UpdateGuideQuestState();
	}

	private void ClickCommonInfo(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
		});
	}

	public void UpdateTipsFinishNeedGetReward()
	{
		bool uiActive = IsShowFinishTips();
		FinishTipsSubPanel.SetUiActive(uiActive);
	}

	private bool IsShowFinishTips()
	{
		if (ActivityBaseData == null || !ActivityBaseData.IsUnLock())
		{
			return false;
		}
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			return false;
		}
		return MoraleModel.Instance.IsProgressScoreReachTarget();
	}

	private void OnTipsFinishNeedGetRewardHelpCallback()
	{
		HelpController.Instance.OpenHelpById(322);
	}

	private void EventCloseView(EUiViewName viewName, int _)
	{
		if (viewName == EUiViewName.MoraleAreaSumView)
		{
			UpdateTipsFinishNeedGetReward();
		}
	}

	public void UpdateGuideQuestState()
	{
		if (ActivityBaseData != null && ActivityBaseData.IsUnLock())
		{
			bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
			GetItem(3).SetUIActive(preGuideQuestFinishState);
			if (!preGuideQuestFinishState)
			{
				CommonInfoPanel.SetBtnText("Morale_title_36");
				string preShowGuideQuestName = ActivityBaseData.GetPreShowGuideQuestName();
				ActivityFunctionalTypeA? activityFunctionalTypeA = CommonInfoPanel?.GetFunctional();
				activityFunctionalTypeA?.FunctionButton?.SetUiActive(visibility: true);
				activityFunctionalTypeA?.SetPanelConditionVisible(bVisible: true);
				activityFunctionalTypeA?.SetLockSpriteVisible(bVisible: false);
				activityFunctionalTypeA?.SetLockConditionButtonVisible(bVisible: false);
				activityFunctionalTypeA?.SetLockTextByTextId("Morale_title_35", preShowGuideQuestName);
			}
		}
	}
}
