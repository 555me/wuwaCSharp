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

public class ActivityRegressMainLineActivityInfoPanel : UiPanelBase
{
	private enum EComponents
	{
		ComActivityTitle,
		ComActivityDesc,
		ComActivityReward,
		ComActivityBottom
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainLineActivityInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainLineActivityInfoPanel activityRegressMainLineActivityInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityRegressMainLineActivityInfoPanel.GetItem(0);
					activityRegressMainLineActivityInfoPanel.ActivityTitlePanel = new ActivityTitleTypeA();
					UUIItem item2 = activityRegressMainLineActivityInfoPanel.GetItem(1);
					activityRegressMainLineActivityInfoPanel.ActivityDescPanel = new ActivityDescriptionTypeB();
					UUIItem item3 = activityRegressMainLineActivityInfoPanel.GetItem(2);
					activityRegressMainLineActivityInfoPanel.ActivityRewardListPanel = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = activityRegressMainLineActivityInfoPanel.GetItem(3);
					activityRegressMainLineActivityInfoPanel.ActivityBottom = new ActivityFunctionalTypeA(null);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activityRegressMainLineActivityInfoPanel.ActivityTitlePanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						activityRegressMainLineActivityInfoPanel.ActivityDescPanel.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						activityRegressMainLineActivityInfoPanel.ActivityRewardListPanel.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						activityRegressMainLineActivityInfoPanel.ActivityBottom.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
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

	private Nullable Config;

	private ActivityTitleTypeA? ActivityTitlePanel;

	private ActivityDescriptionTypeB? ActivityDescPanel;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? ActivityRewardListPanel;

	private ActivityFunctionalTypeA? ActivityBottom;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		ActivityBottom.FunctionButton.SetFunction(OnGotoToMainLineBtnClick);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
		ActivityBottom.FunctionButton.SetText(localTextNew ?? "");
		ActivityRewardListPanel.InitGridLayout(ActivityRewardListPanel.InitCommonGridItem);
		ActivityTitlePanel.SetTimeTextVisible(bVisible: false);
	}

	public void RefreshByData(RegressBase config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RefreshTitle();
		RefreshDesc();
		RefreshReward();
		RefreshFuncBtn();
	}

	private void RefreshTitle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityTitleTypeA? activityTitlePanel = ActivityTitlePanel;
		RegressBase value = Config.Value;
		activityTitlePanel.SetTitleByTextId(value.Title);
	}

	private void RefreshDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RegressBase value = Config.Value;
		string subTitle = value.SubTitle;
		value = Config.Value;
		string description = value.Description;
		bool flag = !StringUtils.IsEmpty(subTitle);
		ActivityTitlePanel.SetSubTitleVisible(flag);
		if (flag)
		{
			ActivityTitlePanel.SetSubTitleByTextId(subTitle);
		}
		ActivityDescPanel.SetContentByTextId(description);
	}

	private void RefreshReward()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> regressBaseRewardPreviewItemList = ActivityRegressModel.Instance.GetRegressBaseRewardPreviewItemList(Config.Value);
		ActivityRewardListPanel.RefreshItemLayout(regressBaseRewardPreviewItemList, RefreshRewardState);
	}

	private void RefreshRewardState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		bool receivedVisible = ActivityRegressModel.Instance.IsMainLineTaskFinish(Config.Value);
		CommonItemSmallItemGrid[] layoutItemList = ActivityRewardListPanel.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Length; i++)
		{
			layoutItemList[i].SetReceivedVisible(receivedVisible);
		}
	}

	private void RefreshFuncBtn()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityRegressModel.Instance.IsMainLineTaskFinish(Config.Value);
		ActivityBottom.FunctionButton.SetUiActive(!flag);
		ActivityBottom.SetActivatePanelConditionVisible(flag);
		if (flag)
		{
			ActivityBottom.SetActivateTextByTextId("RecallActivity_Finish");
		}
		else
		{
			ActivityBottom.FunctionButton.SetLocalTextNew("RecallActivity_Go");
		}
	}

	private void OnGotoToMainLineBtnClick()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		int? num = ActivityRegressModel.Instance.GetFirstUnFinishTask(Config.Value);
		if (num.HasValue)
		{
			ActivityRegressHelper.ReportRecallLog1024(EReportLogEventType.NewMainLine, num.Value);
		}
		else
		{
			num = ActivityRegressModel.Instance.GetFirstUnFinishMainQuestId();
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Role_Precondition");
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, num);
	}
}
