using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class ActivitySubViewDangoBrawl : ActivitySubViewBase
{
	private enum EComp
	{
		CommonActivityInfo,
		Unused,
		RecommendQuestTips,
		ShopButton,
		RewardButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewDangoBrawl _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewDangoBrawl activitySubViewDangoBrawl = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewDangoBrawl.CommonActivityInfo = new ActivitySubViewGeneralInfo();
					activitySubViewDangoBrawl.CommonActivityInfo.SetData(activitySubViewDangoBrawl.MyActivityData);
					activitySubViewDangoBrawl.ShopButton = new DangoBrawlMainButtonItem();
					activitySubViewDangoBrawl.RewardButton = new DangoBrawlMainButtonItem();
					activitySubViewDangoBrawl.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activitySubViewDangoBrawl.CommonActivityInfo.CreateThenShowByActorAsync(((UActorComponent)activitySubViewDangoBrawl.GetItem(0)).GetOwner()),
						activitySubViewDangoBrawl.RewardButton.CreateThenShowByActorAsync(((UActorComponent)activitySubViewDangoBrawl.GetItem(4)).GetOwner()),
						activitySubViewDangoBrawl.ShopButton.CreateThenShowByActorAsync(((UActorComponent)activitySubViewDangoBrawl.GetItem(3)).GetOwner()),
						activitySubViewDangoBrawl.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewDangoBrawl.GetItem(2)).GetOwner())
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

	private ActivityDangoBrawlData? MyActivityData;

	private ActivitySubViewGeneralInfo? CommonActivityInfo;

	private DangoBrawlMainButtonItem? ShopButton;

	private DangoBrawlMainButtonItem? RewardButton;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	private DangoBrawlOutGameData OutGameData => MyActivityData.GetOutGameData();

	protected override void OnSetData()
	{
		MyActivityData = ActivityBaseData as ActivityDangoBrawlData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		ShopButton?.SetOnClick(OnClickShop);
		RewardButton?.SetOnClick(OnClickReward);
		RecommendQuestTipsSubPanel?.BindClickBtnTipsCallBack(OnRecommendQuestBtnClick);
		OnRefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (MyActivityData != null && activityId == MyActivityData.Id)
		{
			RefreshShopAndRewardButton();
			RefreshRedDot();
		}
	}

	protected override void OnRefreshView()
	{
		ActivityDangoBrawlData? myActivityData = MyActivityData;
		if (myActivityData != null && myActivityData.HasFirstOpenPageRedDot())
		{
			MyActivityData.SetFirstOpenPageRedDot(hasRedDot: false);
		}
		CommonActivityInfo?.RefreshView();
		RefreshCondition();
		RefreshShopAndRewardButton();
		RefreshRedDot();
		RefreshRecommendQuestTips();
	}

	private void RefreshCondition()
	{
		ActivityFunctionalTypeA? activityFunctionalTypeA = CommonActivityInfo?.GetFunctional();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = OnClickEnter
		};
		activityFunctionalTypeA.RefreshGeneralPerformance(parameters);
		activityFunctionalTypeA.FunctionButton?.SetButtonAllowEventBubbleUp(value: true);
	}

	private void RefreshShopAndRewardButton()
	{
		if (MyActivityData != null)
		{
			(int, int) taskProgress = OutGameData.GetTaskProgress();
			ShopButton?.SetProgressText("DangoBrawlGeneral_Shop", OutGameData.GetShopCoinCost());
			RewardButton?.SetProgressText($"{taskProgress.Item1}/{taskProgress.Item2}");
		}
	}

	private void RefreshRedDot()
	{
		if (MyActivityData != null)
		{
			ShopButton?.SetRedDotVisible(MyActivityData.HasShopRedDot());
			RewardButton?.SetRedDotVisible(MyActivityData.HasLimitRewardRedDot());
			CommonActivityInfo?.SetFunctionRedDotVisible(MyActivityData.HasFirstOpenPageRedDot() || MyActivityData.HasNewLevelRedDot());
		}
	}

	private void RefreshRecommendQuestTips()
	{
		if (RecommendQuestTipsSubPanel != null && MyActivityData != null)
		{
			bool flag = !OutGameData.IsRecommendQuestFinished();
			RecommendQuestTipsSubPanel.SetUiActive(flag);
			if (flag)
			{
				RecommendQuestTipsSubPanel.SetTipsTxtByTextId(OutGameData.GetRecommendQuestTipsTextId());
			}
		}
	}

	private void OnClickEnter()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (MyActivityData != null)
			{
				if (!MyActivityData.GetPreGuideQuestFinishState())
				{
					int unFinishPreGuideQuestId = MyActivityData.GetUnFinishPreGuideQuestId();
					if (unFinishPreGuideQuestId > 0)
					{
						UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
					}
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.DangoBrawlMainView);
				}
			}
		});
	}

	private void OnClickShop()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlShopView);
	}

	private void OnClickReward()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlRewardsView);
	}

	private void OnRecommendQuestBtnClick()
	{
		if (MyActivityData != null)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DirectTrainRecommendQuest);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, OutGameData.GetRecommendQuestId());
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}
}
