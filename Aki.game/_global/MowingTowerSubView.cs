using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MowingTowerSubView : ActivitySubViewBase
{
	private enum EComponent
	{
		TitleItem,
		DescItem,
		RewardItem,
		FunctionalAreaItem,
		RewardBtn,
		ScoreText,
		RewardRedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingTowerSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingTowerSubView mowingTowerSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = mowingTowerSubView.GetItem(0);
					mowingTowerSubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = mowingTowerSubView.GetItem(1);
					mowingTowerSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = mowingTowerSubView.GetItem(2);
					mowingTowerSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = mowingTowerSubView.GetItem(3);
					mowingTowerSubView.FunctionalComponent = new ActivityFunctionalTypeA(mowingTowerSubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						mowingTowerSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						mowingTowerSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						mowingTowerSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						mowingTowerSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				mowingTowerSubView.RewardListComponent.InitGridLayout(mowingTowerSubView.RewardListComponent.InitCommonGridItem);
				mowingTowerSubView.FunctionalComponent.FunctionButton.SetFunction(mowingTowerSubView.FunctionExecute);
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

	private MowingTowerData? MowingTowerData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickBtnReward)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshMowingTowerData, (Action)OnMowingTowerDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshMowingTowerData, (Action)OnMowingTowerDataUpdate);
	}

	private void OnMowingTowerDataUpdate()
	{
		RefreshRedDot();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		MowingTowerData = ActivityBaseData as MowingTowerData;
	}

	protected override void OnBeforeShow()
	{
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		RemoveRedDot();
	}

	protected override void OnRefreshView()
	{
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			RefreshDesc();
			RefreshTitle();
			RefreshReward();
			RefreshFunctionalComponent();
			RefreshRedDot();
			RefreshState();
			RefreshScoreText();
			TryShowNewUnlockTips();
		}
	}

	private void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.MowingTowerReward, GetItem(6), null, MowingTowerData.Id);
	}

	private void RemoveRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.MowingTowerReward, GetItem(6), MowingTowerData.Id);
	}

	private void TryShowNewUnlockTips()
	{
		if (MowingTowerData.GetNewUnlockState())
		{
			MowingTowerData.CacheNewUnlock();
			DifficultUnlockTipsData difficultUnlockTipsData = new DifficultUnlockTipsData();
			difficultUnlockTipsData.Text = "MowTowerNewLevelTips";
			UiManager.Instance.OpenView(EUiViewName.DifficultUnlockTipView, difficultUnlockTipsData);
		}
	}

	private void RefreshState()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		FunctionalComponent.FunctionButton.SetUiActive(flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
	}

	private void RefreshScoreText()
	{
		MowingTowerData mowingTowerData = ActivityBaseData as MowingTowerData;
		GetText(5).SetText(mowingTowerData.GetFullScore().ToString() ?? "", true);
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		value = localConfig.Value;
		string desc = value.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		DescriptionComponent.SetContentByTextId(desc);
	}

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("BossRushCollectReward");
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	protected override void OnTimer(float gap)
	{
		base.OnTimer(gap);
		RefreshTitle();
	}

	private void OnClickBtnReward()
	{
		MowingTowerModel.Instance.CurrentSelectActivityId = ActivityBaseData.Id;
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MowingTowerRewardView))
		{
			UiManager.Instance.OpenView(EUiViewName.MowingTowerRewardView);
		}
	}

	private void RefreshFunctionalComponent()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("BossRushEnterText", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				MowingTowerController.Instance.OpenMowingTowerView(ActivityBaseData.Id);
			}
		});
	}

	private void RefreshRedDot()
	{
		bool flag = MowingTowerData.EntranceRedDot();
		bool preGuideQuestFinishState = MowingTowerData.GetPreGuideQuestFinishState();
		FunctionalComponent.FunctionButton.SetRedDotVisible(preGuideQuestFinishState & flag);
	}
}
