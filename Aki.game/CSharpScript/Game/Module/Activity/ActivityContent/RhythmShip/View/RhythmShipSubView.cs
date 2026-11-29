using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipSubView rhythmShipSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = rhythmShipSubView.GetItem(0);
					rhythmShipSubView.TitleComponent = new ActivityTitleTypeA();
					list.Add(rhythmShipSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = rhythmShipSubView.GetItem(1);
					rhythmShipSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					list.Add(rhythmShipSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = rhythmShipSubView.GetItem(2);
					rhythmShipSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(rhythmShipSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					RhythmShipData activityBaseData = rhythmShipSubView.ActivityBaseData;
					UUIItem item4 = rhythmShipSubView.GetItem(3);
					rhythmShipSubView.BottomComponent = new ActivityFunctionalTypeA(activityBaseData);
					list.Add(rhythmShipSubView.BottomComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					UUIItem item5 = rhythmShipSubView.GetItem(4);
					rhythmShipSubView.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
					list.Add(rhythmShipSubView.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				rhythmShipSubView.RewardListComponent.InitGridLayout(rhythmShipSubView.RewardListComponent.InitCommonGridItem);
				rhythmShipSubView.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(rhythmShipSubView.OnRecommendBtnClick);
				rhythmShipSubView.BottomComponent.FunctionButton.SetFunction(rhythmShipSubView.OnGotoBtnClick);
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? BottomComponent;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	protected new RhythmShipData? ActivityBaseData => base.ActivityBaseData as RhythmShipData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickTaskBtn)),
			(5, new Action(OnClickTaskLimitBtn))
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
		RefreshTitle();
		RefreshDescription();
		RefreshRewardList();
		RefreshBottom();
		RefreshBottomTimeText();
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RhythmShipTask, GetItem(10));
		RedDotController.Instance.BindRedDot(ERedDotName.RhythmShipTimeLimitTask, GetItem(9));
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTask, GetItem(10));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTimeLimitTask, GetItem(9));
	}

	protected override void OnRefreshView()
	{
		GetText(8).SetText(RhythmShipModel.Instance.GetTaskProgressString(0), true);
		GetText(7).SetText(RhythmShipModel.Instance.GetTaskProgressString(1), true);
		RefreshBottom();
		RefreshRecommendQuestTips();
	}

	private void RefreshTitle()
	{
		string title = ActivityBaseData.GetTitle();
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(title);
		RefreshTimeTitle();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimeTitle();
		RefreshBottomTimeText();
	}

	private void RefreshTimeTitle()
	{
		RhythmShipData activityBaseData = ActivityBaseData;
		var (flag, timeTextByText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(activityBaseData);
		if (activityBaseData.EndShowTime != 0L && (double)activityBaseData.EndShowTime < TimeUtil.Instance.GetServerTime())
		{
			TitleComponent.SetTimeTextVisible(bVisible: false);
			return;
		}
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshBottomTimeText()
	{
		bool uIActive = ActivityBaseData.CheckIfInLimitTime();
		GetItem(11).SetUIActive(uIActive);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndRewardTime, "{0}");
		GetText(13).SetText(remainTimeText ?? "", true);
	}

	private void RefreshDescription()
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

	private void RefreshRewardList()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshBottom()
	{
		RhythmShipData activityBaseData = ActivityBaseData;
		bool flag = activityBaseData.IsUnLock();
		ActivityFunctionAreaParams activityFunctionAreaParams = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = OnGotoBtnClick
		};
		if (!flag)
		{
			BottomComponent.RefreshGeneralPerformance(activityFunctionAreaParams);
			return;
		}
		BottomComponent.SetGeneralUnlockPerformance(activityFunctionAreaParams);
		BottomComponent.SetPanelConditionVisible(!flag);
		BottomComponent.FunctionButton.SetUiActive(flag);
		BottomComponent.SetFunctionRedDotVisible(activityBaseData.GetGotoRhythmShipBtnRedDotActive());
	}

	private void OnGotoBtnClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				RhythmShipChoseLevelViewData param = new RhythmShipChoseLevelViewData
				{
					OpenShowType = ERhythmShipPlanetType.Normal
				};
				UiManager.Instance.OpenView(EUiViewName.RhythmShipChoseLevelView, param);
			}
		});
	}

	private void OnClickTaskBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipTaskView);
	}

	private void OnClickTaskLimitBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipLimitTaskView);
	}

	private void OnRecommendBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DirectTrainRecommendQuest);
		Action value = () =>
		{
			int recommendQuestId = ActivityBaseData.GetRecommendQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, recommendQuestId);
		};
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RefreshRecommendQuestTips()
	{
		bool flag = !ActivityBaseData.IsRecommendQuestFinish();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId(ActivityBaseData.GetRecommendQuestIdTips());
		}
	}
}
