using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WuWuLogisticsActivitySubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWuLogisticsActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWuLogisticsActivitySubView wuWuLogisticsActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val6;
				if (num != 0)
				{
					UUIItem item = wuWuLogisticsActivitySubView.GetItem(0);
					wuWuLogisticsActivitySubView.TitleComponent = new ActivityTitleTypeA();
					UniTask val = wuWuLogisticsActivitySubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					UUIVerticalLayout verticalLayout = wuWuLogisticsActivitySubView.GetVerticalLayout(1);
					wuWuLogisticsActivitySubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UniTask val2 = wuWuLogisticsActivitySubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)verticalLayout).GetOwner());
					UUIItem item2 = wuWuLogisticsActivitySubView.GetItem(3);
					wuWuLogisticsActivitySubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UniTask val3 = wuWuLogisticsActivitySubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					wuWuLogisticsActivitySubView.DisabledBarPanel = new FunctionalPanelConditionLock();
					UniTask val4 = wuWuLogisticsActivitySubView.DisabledBarPanel.CreateByActorAsync(((UActorComponent)wuWuLogisticsActivitySubView.GetItem(5)).GetOwner());
					UniTask val5 = UniTask.WhenAll(new UniTask[4] { val, val2, val3, val4 });
					val6 = val5.GetAwaiter();
					if (!val6.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val6;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val6, ref this);
						return;
					}
				}
				else
				{
					val6 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val6.GetResult();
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

	protected WuWuLogisticsActivityData? ActivityData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	protected ButtonItem? ConfirmQuick;

	private FunctionalPanelConditionLock? DisabledBarPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, RefreshConfirmButtonRedPoint);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, RefreshConfirmButtonRedPoint);
	}

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as WuWuLogisticsActivityData;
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
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData activityBaseData = ActivityBaseData;
		TitleComponent?.SetActivityBaseData(activityBaseData);
		TitleComponent?.SetTitleByText(activityBaseData.GetTitle());
		Activity value = activityBaseData.LocalConfig.Value;
		string descTheme = value.DescTheme;
		if (!StringUtils.IsEmpty(descTheme))
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		ActivityDescriptionTypeA? descriptionComponent = DescriptionComponent;
		if (descriptionComponent != null)
		{
			value = activityBaseData.LocalConfig.Value;
			descriptionComponent.SetContentByTextId(value.Desc);
		}
		InitButtonState();
		RefreshDisabledBar();
	}

	protected override void OnRefreshView()
	{
		RefreshRewardComponent();
		RefreshTimerText();
		RefreshCurProgress();
		RefreshConfirmButtonRedPoint();
		RefreshDisabledBar();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected void InitButtonState()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ConfirmQuick = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(6)).RootUIComp));
		ConfirmQuick.SetFunction(OnClickedForwardButton);
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshRewardComponent()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void OnClickedForwardButton(int data)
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
				UiManager.Instance.OpenView(EUiViewName.WuWuLogisticsMissionView);
			}
		});
	}

	private void RefreshDisabledBar()
	{
		ActivityBaseData data = ActivityBaseData;
		FunctionalPanelConditionLock disabledBarPanel = DisabledBarPanel;
		UUIItem item = GetItem(5);
		if (data == null || disabledBarPanel == null || item == null)
		{
			return;
		}
		if (!data.IsUnLock())
		{
			item.SetUIActive(true);
			disabledBarPanel.SetSpriteVisible(bVisible: true);
			disabledBarPanel.SetButtonVisible(bVisible: true);
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(data.ConditionGroupId);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				disabledBarPanel.SetTextByTextId(conditionGroupHintText);
			}
			disabledBarPanel.ButtonCallBack = () =>
			{
				ActivityController.Instance.OpenActivityConditionView(data.Id);
			};
			ConfirmQuick?.SetUiActive(visibility: false);
		}
		else if (!data.GetPreGuideQuestFinishState())
		{
			item.SetUIActive(true);
			disabledBarPanel.SetSpriteVisible(bVisible: false);
			disabledBarPanel.SetButtonVisible(bVisible: false);
			string preShowGuideQuestName = data.GetPreShowGuideQuestName();
			disabledBarPanel.SetTextByTextId("Text_ActivityNeedPreGiideQuest_Text", preShowGuideQuestName);
			disabledBarPanel.ButtonCallBack = null;
			ConfirmQuick?.SetUiActive(visibility: false);
		}
		else
		{
			item.SetUIActive(false);
			ConfirmQuick?.SetUiActive(visibility: true);
		}
	}

	private void RefreshCurProgress()
	{
		int value = WuWuLogisticsConfig.Instance.GetAllTaskPackage()?.Count ?? 0;
		int completedPackCount = ActivityData.GetCompletedPackCount();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{completedPackCount}/{value}", true);
		}
	}

	private void RefreshConfirmButtonRedPoint(int uid = 0)
	{
		bool redDotVisible = ActivityData?.RedPointShowState ?? false;
		ConfirmQuick?.SetRedDotVisible(redDotVisible);
	}
}
