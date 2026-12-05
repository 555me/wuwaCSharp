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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RewardItem = 2;

		public const int FunctionalAreaItem = 3;

		public const int RewardBtn = 4;

		public const int FinishLevelText = 5;

		public const int MaxLevelText = 6;

		public const int RewardRedDotItem = 7;

		public const int PreOpenTipsItem = 8;

		public const int RewardBtnText1 = 9;

		public const int RewardBtnText2 = 10;

		public const int FinishLevelItem = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiMotorSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiMotorSubView multiMotorSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					multiMotorSubView.TitleComponent = new ActivityTitleTypeA();
					multiMotorSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					multiMotorSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					multiMotorSubView.FunctionalComponent = new ActivityFunctionalTypeA(multiMotorSubView.ActivityBaseData);
					multiMotorSubView.RecommendQuestTipsSubPanelInst = new RecommendQuestTipsSubPanel();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						multiMotorSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)multiMotorSubView.GetItem(0)).GetOwner()),
						multiMotorSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)multiMotorSubView.GetItem(1)).GetOwner()),
						multiMotorSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)multiMotorSubView.GetItem(2)).GetOwner()),
						multiMotorSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)multiMotorSubView.GetItem(3)).GetOwner()),
						multiMotorSubView.RecommendQuestTipsSubPanelInst.CreateThenShowByActorAsync(((UActorComponent)multiMotorSubView.GetItem(8)).GetOwner())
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
				multiMotorSubView.RewardListComponent.InitGridLayout(multiMotorSubView.RewardListComponent.InitCommonGridItem);
				multiMotorSubView.FunctionalComponent.FunctionButton.SetFunction(multiMotorSubView.FunctionExecute);
				multiMotorSubView.RecommendQuestTipsSubPanelInst.BindClickBtnTipsCallBack(multiMotorSubView.OnRecommendBtnClick);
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

	private ActivityFunctionalTypeA? FunctionalComponent;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanelInst;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnReward));
		BtnBindInfo = list2;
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
			RefreshState();
			RefreshRewardRedDot();
			RefreshLevelCount();
			RefreshRecommendQuestTips();
			RefreshRewardText();
		}
	}

	private void RefreshRecommendQuestTips()
	{
		bool flag = IsShowPreOpenTips();
		RecommendQuestTipsSubPanelInst.SetUiActive(flag);
		if (flag)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("MultiMotorPreQuestTips");
			RecommendQuestTipsSubPanelInst.SetTipsTxtByTextId(stringConfig);
		}
	}

	private bool IsShowPreOpenTips()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool flag2 = ActivityBaseData.CanPreOpen();
		return !flag & flag2;
	}

	private void RefreshLevelCount()
	{
		MultiMotorData multiMotorData = ActivityBaseData as MultiMotorData;
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(multiMotorData.FinishedLevelCount.ToString(), true);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText("/" + multiMotorData.TotalLevelCount, true);
		}
	}

	private void RefreshRewardRedDot()
	{
		MultiMotorData multiMotorData = ActivityBaseData as MultiMotorData;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(multiMotorData?.HasAnyRewardRedDot ?? false);
		}
	}

	private void RefreshRewardText()
	{
		Dictionary<int, MultiMotorTaskData> dictionary = (ActivityBaseData as MultiMotorData)?.TaskDataMap;
		int num = 0;
		int num2 = 0;
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, MultiMotorTaskData> item in dictionary)
			{
				num++;
				if (item.Value.IsReceived)
				{
					num2++;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "MultRacing_RewardCollectedlAmount", new _003C_003Ez__ReadOnlySingleElementList<object>(num2.ToString()));
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "MultRacing_RewardTotalAmount", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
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

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("BossRushCollectReward");
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshFunctionalComponent()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("BossRushEnterText", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
		MultiMotorData multiMotorData = ActivityBaseData as MultiMotorData;
		bool flag = ActivityBaseData?.GetPreGuideQuestFinishState() ?? false;
		FunctionalComponent.SetFunctionRedDotVisible(flag && (multiMotorData.HasAnyLevelRedDot || multiMotorData.HasAnyRewardRedDot));
	}

	protected override void OnTimer(float gap)
	{
		base.OnTimer(gap);
		RefreshTitle();
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MultiMotorOnlineDisable");
			}
			else if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.MultiMotorChoseLevelView);
			}
		});
	}

	private void OnClickBtnReward()
	{
		MultiMotorData multiMotorData = ActivityBaseData as MultiMotorData;
		List<MultiMotorLevelData> levelDataList = multiMotorData.GetLevelDataList();
		if (levelDataList.Count > 0)
		{
			IMultiMotorParkourRewardViewData param = new IMultiMotorParkourRewardViewData
			{
				ActivityData = multiMotorData,
				SelectLevelData = levelDataList[0]
			};
			UiManager.Instance.OpenView(EUiViewName.MultiMotorRewardView, param);
		}
	}

	private void RefreshState()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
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
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(flag);
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
	}

	private void OnRecommendBtnClick()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("MultiMotorPreQuestId");
		if (QuestNewModel.Instance.GetQuest(intConfig.Value) == null)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("MultiMotorPreQuestTips");
			ScrollingTipsController.Instance.ShowTipsByTextId(stringConfig);
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, intConfig);
	}
}
