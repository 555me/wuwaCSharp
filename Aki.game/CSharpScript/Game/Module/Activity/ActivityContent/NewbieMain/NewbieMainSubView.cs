using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

public class NewbieMainSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleText = 0;

		public const int ActivityDescText = 1;

		public const int RewardCountText = 2;

		public const int RewardScrollView = 3;

		public const int RewardTemplateItem = 4;

		public const int TabScrollView = 5;

		public const int TabTemplateItem = 6;

		public const int TimeText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewbieMainSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewbieMainSubView newbieMainSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				newbieMainSubView.RewardScrollView = new GenericScrollViewNew<NewbieMainRewardItem, NewbieMainRewardItemData>(newbieMainSubView.GetScrollViewWithScrollbar(3), newbieMainSubView.CreateRewardItem);
				newbieMainSubView.TabScrollView = new GenericScrollViewNew<NewbieMainTabItem, NewbieMainTabItemData>(newbieMainSubView.GetScrollViewWithScrollbar(5), newbieMainSubView.CreateTabItem);
				newbieMainSubView.TabDataList = newbieMainSubView.BuildTabDisplayDataList();
				newbieMainSubView.RewardDataList = newbieMainSubView.BuildScoreRewardDisplayDataList();
				if (newbieMainSubView.TabScrollView != null)
				{
					UniTask val2 = newbieMainSubView.TabScrollView.RefreshByDataAsync(newbieMainSubView.TabDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
				val.GetResult();
				end_IL_000e:;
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

	private List<NewbieMainTabItemData> TabDataList = new List<NewbieMainTabItemData>();

	private List<NewbieMainRewardItemData> RewardDataList = new List<NewbieMainRewardItemData>();

	private GenericScrollViewNew<NewbieMainRewardItem, NewbieMainRewardItemData>? RewardScrollView;

	private GenericScrollViewNew<NewbieMainTabItem, NewbieMainTabItemData>? TabScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	private NewbieMainRewardItem CreateRewardItem()
	{
		NewbieMainRewardItem newbieMainRewardItem = new NewbieMainRewardItem();
		newbieMainRewardItem.SetClickCallback((NewbieMainRewardItemData data) =>
		{
			GetRewardAsync(data);
		});
		return newbieMainRewardItem;
	}

	private NewbieMainTabItem CreateTabItem()
	{
		return new NewbieMainTabItem
		{
			OnClickTab = OnClickTabCard
		};
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnNewbieMainTaskUpdate, (Action)OnNewbieMainTaskUpdateHandler);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnNewbieMainTaskUpdate, (Action)OnNewbieMainTaskUpdateHandler);
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			TabScrollView?.PlayTurnAnimation();
		}
	}

	private void OnNewbieMainTaskUpdateHandler()
	{
		OnRefreshView();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnRefreshView()
	{
		if (ActivityBaseData != null)
		{
			RefreshTitleText();
			RefreshActivityDescText();
			RefreshTimerText();
			UpdateTabDataList();
			UpdateRewardDataList();
			RefreshTabList();
			RefreshRewardList();
			RefreshCompletedCount();
		}
	}

	private void RefreshTitleText()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData? activityBaseData = ActivityBaseData;
		object obj;
		if (activityBaseData == null)
		{
			obj = null;
		}
		else
		{
			ref Nullable localConfig = ref activityBaseData.LocalConfig;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
		}
		string text = (string)obj;
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), text);
		}
	}

	private void RefreshActivityDescText()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData? activityBaseData = ActivityBaseData;
		object obj;
		if (activityBaseData == null)
		{
			obj = null;
		}
		else
		{
			ref Nullable localConfig = ref activityBaseData.LocalConfig;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
		}
		string text = (string)obj;
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), text);
		}
	}

	private void RefreshTimerText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UUIItem)GetText(7)).SetUIActive(flag);
		if (flag)
		{
			GetText(7).SetText(text, true);
		}
	}

	private void RefreshTabList()
	{
		TabScrollView?.RefreshByData(TabDataList);
	}

	private List<NewbieMainTabItemData> BuildTabDisplayDataList()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData == null)
		{
			return new List<NewbieMainTabItemData>();
		}
		if (!(ActivityBaseData is NewbieMainData newbieMainData))
		{
			return new List<NewbieMainTabItemData>();
		}
		List<NewbieMainTabItemData> list = new List<NewbieMainTabItemData>();
		foreach (KeyValuePair<int, NewbieMainTabData> allTabDatum in newbieMainData.GetAllTabData())
		{
			int key = allTabDatum.Key;
			NewbieMainTabData value = allTabDatum.Value;
			Nullable tabById = NewbieMainConfig.Instance.GetTabById(key);
			if (tabById.HasValue)
			{
				list.Add(new NewbieMainTabItemData
				{
					TabData = value,
					TabConfig = tabById.Value,
					ProgressingTask = null,
					State = ENewbieMainTabState.Lock,
					IsNew = false
				});
			}
		}
		list.Sort((NewbieMainTabItemData a, NewbieMainTabItemData b) => (a.TabConfig.Type != b.TabConfig.Type) ? (a.TabConfig.Type - b.TabConfig.Type) : (b.TabConfig.Id - a.TabConfig.Id));
		NewbieMainTabItemData newbieMainTabItemData = list.Find((NewbieMainTabItemData d) => d.TabConfig.Type == 1);
		if (newbieMainTabItemData != null)
		{
			newbieMainTabItemData.IsNew = true;
		}
		return list;
	}

	private void UpdateTabDataList()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData == null || !(ActivityBaseData is NewbieMainData newbieMainData))
		{
			return;
		}
		NewbieMainModel instance = NewbieMainModel.Instance;
		foreach (NewbieMainTabItemData tabData2 in TabDataList)
		{
			NewbieMainTabData tabData = newbieMainData.GetTabData(tabData2.TabConfig.Id);
			if (tabData != null)
			{
				if (instance.IsAllTasksCompleted(tabData2.TabConfig.Id, tabData))
				{
					tabData2.State = (tabData2.TabConfig.IsEnd ? ENewbieMainTabState.Finished : ENewbieMainTabState.Completed);
					tabData2.ProgressingTask = null;
				}
				else if (tabData2.TabConfig.Type == 2)
				{
					tabData2.State = ((!instance.IsAllAcceptedTasksCompleted(tabData2.TabConfig.Id, tabData)) ? ENewbieMainTabState.InProgress : ENewbieMainTabState.Completed);
					tabData2.ProgressingTask = null;
				}
				else if (instance.IsFirstQuestInActive(tabData2.TabConfig.Id))
				{
					tabData2.State = ENewbieMainTabState.Lock;
					tabData2.ProgressingTask = null;
					tabData2.ProgressingQuestId = 0;
				}
				else
				{
					NewbieMainTaskQuestInfo firstUncompletedTask = instance.GetFirstUncompletedTask(tabData2.TabConfig, tabData);
					tabData2.State = ENewbieMainTabState.InProgress;
					tabData2.ProgressingTask = firstUncompletedTask?.Task;
					tabData2.ProgressingQuestId = firstUncompletedTask?.QuestId ?? 0;
				}
			}
		}
	}

	private void UpdateRewardDataList()
	{
		if (ActivityBaseData == null || !(ActivityBaseData is NewbieMainData { ProgressScore: var progressScore } newbieMainData))
		{
			return;
		}
		foreach (NewbieMainRewardItemData rewardData in RewardDataList)
		{
			if (newbieMainData.IsScoreRewardTaken(rewardData.Id))
			{
				rewardData.State = ENewbieScoreRewardState.Claimed;
				rewardData.Progress = 1f;
			}
			else if (progressScore >= rewardData.Score)
			{
				rewardData.State = ENewbieScoreRewardState.Claimable;
				rewardData.Progress = 1f;
			}
			else
			{
				rewardData.State = ENewbieScoreRewardState.UnAchieved;
				int num = rewardData.Score - rewardData.SrcScore;
				rewardData.Progress = ((num > 0) ? Math.Max(0f, (float)(progressScore - rewardData.SrcScore) / (float)num) : 0f);
			}
		}
	}

	private void OnClickTabCard(NewbieMainTabItemData tabItemData)
	{
		if (tabItemData.TabConfig.Type == 1)
		{
			HandleMainTabClick(tabItemData);
		}
		else if (tabItemData.TabConfig.Type == 2)
		{
			HandleRoleTabClick(tabItemData);
		}
	}

	private void HandleMainTabClick(NewbieMainTabItemData tabItemData)
	{
		if (tabItemData.State == ENewbieMainTabState.Finished)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_TaskAwards_012");
		}
		else if (tabItemData.State == ENewbieMainTabState.Completed)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_TaskAwards_013");
		}
		else if (tabItemData.State == ENewbieMainTabState.Lock)
		{
			int directTrainActivityId = tabItemData.TabConfig.DirectTrainActivityId;
			if (directTrainActivityId > 0)
			{
				DirectTrainSubActivityViewModel directTrainSubActivityViewModel = DirectTrainModel.Instance?.BuildSubActivityViewModel(directTrainActivityId);
				if (directTrainSubActivityViewModel != null)
				{
					UiManager.Instance.OpenView(EUiViewName.DirectTrainDetailView, directTrainSubActivityViewModel);
				}
			}
		}
		else if (tabItemData.ProgressingQuestId > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, tabItemData.ProgressingQuestId);
		}
	}

	private void HandleRoleTabClick(NewbieMainTabItemData tabItemData)
	{
		if (tabItemData.State == ENewbieMainTabState.Finished)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_TaskAwards_015");
			return;
		}
		if (tabItemData.State == ENewbieMainTabState.Completed)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_TaskAwards_014");
			return;
		}
		RoleQuest firstShowRoleQuest = ActivityRegressModel.Instance.GetFirstShowRoleQuest();
		if (firstShowRoleQuest == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_TaskAwards_011");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, firstShowRoleQuest.Id);
		}
	}

	private List<NewbieMainRewardItemData> BuildScoreRewardDisplayDataList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData == null)
		{
			return new List<NewbieMainRewardItemData>();
		}
		IReadOnlyList<NewbieMainActReward> rewardListByActivityId = NewbieMainConfig.Instance.GetRewardListByActivityId(ActivityBaseData.Id);
		if (rewardListByActivityId == null)
		{
			return new List<NewbieMainRewardItemData>();
		}
		List<NewbieMainRewardItemData> list = new List<NewbieMainRewardItemData>();
		foreach (NewbieMainActReward item in rewardListByActivityId)
		{
			NewbieMainActReward current = item;
			list.Add(new NewbieMainRewardItemData
			{
				Id = current.Id,
				SrcScore = 0,
				Score = current.Score,
				Progress = 0f,
				State = ENewbieScoreRewardState.UnAchieved,
				PreviewReward = GetDropPreviewReward(current.DropId)
			});
		}
		list.Sort((NewbieMainRewardItemData a, NewbieMainRewardItemData b) => a.Score - b.Score);
		for (int num = 0; num < list.Count; num++)
		{
			list[num].SrcScore = ((num > 0) ? list[num - 1].Score : 0);
		}
		return list;
	}

	private TItem? GetDropPreviewReward(int dropId)
	{
		if (dropId <= 0)
		{
			return null;
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		if (dropPackagePreviewItemList == null || dropPackagePreviewItemList.Count == 0)
		{
			return null;
		}
		return dropPackagePreviewItemList[0];
	}

	private void RefreshRewardList()
	{
		if (RewardScrollView != null)
		{
			RewardScrollView.RefreshByData(RewardDataList, ScrollToFirstClaimableReward);
		}
	}

	private void ScrollToFirstClaimableReward()
	{
		int num = -1;
		for (int i = 0; i < RewardDataList.Count; i++)
		{
			if (RewardDataList[i].State == ENewbieScoreRewardState.Claimable)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			RewardScrollView.LateScrollToLeft(num);
		}
	}

	private void GetRewardAsync(NewbieMainRewardItemData data)
	{
		if (ActivityBaseData == null || !(ActivityBaseData is NewbieMainData newbieMainData))
		{
			return;
		}
		if (data.State == ENewbieScoreRewardState.Claimable)
		{
			List<int> list = new List<int>();
			foreach (NewbieMainRewardItemData rewardData in RewardDataList)
			{
				if (rewardData.State == ENewbieScoreRewardState.Claimable)
				{
					list.Add(rewardData.Id);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			NewbieMainController.RequestFetchScoreRewardAsync(newbieMainData.Id, list, (bool success) =>
			{
				if (success)
				{
					OnRefreshView();
				}
			});
		}
		else if (data.PreviewReward.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(data.PreviewReward.Value.ItemData.ItemId);
		}
	}

	private void RefreshCompletedCount()
	{
		if (ActivityBaseData != null && ActivityBaseData is NewbieMainData { ProgressScore: var progressScore })
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(progressScore.ToString(), true);
			}
		}
	}
}
