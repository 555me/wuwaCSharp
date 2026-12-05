using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards;

public class DangoBrawlRewardsView : UiTickViewBase
{
	private enum EComponents
	{
		Caption,
		DetailButton,
		TabLayout,
		TabItem,
		QuestScroll,
		QuestItem,
		TextTotalScore,
		Bar,
		PnlHLayout,
		PnlGift,
		SprDot,
		TxtLimitTime
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRewardsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRewardsView dangoBrawlRewardsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlRewardsView.CaptionItem = new PopupCaptionItem();
					UniTask val = dangoBrawlRewardsView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlRewardsView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val2, ref this);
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
				dangoBrawlRewardsView.CaptionItem.SetCloseCallBack(dangoBrawlRewardsView.OnCloseClick);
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

	private const int REWARD_ITEM_WIDTH = 130;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<DangoBrawlRewardItem, DangoBrawlTaskData>? QuestScroll;

	private GenericLayout<DangoBrawlRewardTabItem, DangoBrawlRewardTabData>? TabLayout;

	private GenericLayout<DangoBrawlGiftItem, int>? GiftLayout;

	private List<DangoBrawlRewardTabData> TabList = new List<DangoBrawlRewardTabData>();

	private float ProgressBarWidth;

	private int SelectedTabIndex = -1;

	private readonly EActivityTaskState[] StatusOrder = new EActivityTaskState[3]
	{
		EActivityTaskState.FinishedAndUnclaimed,
		EActivityTaskState.Active,
		EActivityTaskState.FinishedAndClaimed
	};

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	public DangoBrawlRewardsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickDetail));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnStart()
	{
		InitQuestScroll();
		InitTabLayout();
		InitProgressReward();
	}

	private void InitTabLayout()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<DangoBrawlRewardTabItem> gridProxyCreateFunction = CreateTabItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		TabLayout = new GenericLayout<DangoBrawlRewardTabItem, DangoBrawlRewardTabData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		TabList = CreateTabDataList();
		TabLayout.RefreshByData(TabList, () =>
		{
			TabLayout?.GetLayoutItemByIndex(0)?.SetToggleSelect(isSelected: true, fireEvent: true);
		});
	}

	private List<DangoBrawlRewardTabData> CreateTabDataList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlRewardTabData> list = new List<DangoBrawlRewardTabData>();
		foreach (DangoBrawlRewardTab rewardTabConfig in DangoBrawlConfig.Instance.GetRewardTabConfigList())
		{
			DangoBrawlRewardTab current = rewardTabConfig;
			list.Add(new DangoBrawlRewardTabData(current.Id, current.Name ?? "")
			{
				CanReceive = OutGameData.IsTaskHasRedDot(current.Id)
			});
		}
		return list;
	}

	private DangoBrawlRewardTabItem CreateTabItem()
	{
		DangoBrawlRewardTabItem dangoBrawlRewardTabItem = new DangoBrawlRewardTabItem();
		dangoBrawlRewardTabItem.SetTabClickCallback(OnClickTab);
		return dangoBrawlRewardTabItem;
	}

	private void OnClickTab(int tabIndex)
	{
		SelectedTabIndex = TabList[tabIndex].Id;
		TabLayout?.SelectGridProxy(tabIndex);
		RefreshQuestScroll(scrollToTop: true);
	}

	private void InitQuestScroll()
	{
		QuestScroll = new GenericScrollViewNew<DangoBrawlRewardItem, DangoBrawlTaskData>(GetScrollViewWithScrollbar(4), CreateQuestItem);
	}

	private void RefreshQuestScroll(bool scrollToTop = false)
	{
		List<DangoBrawlTaskData> taskDataList = OutGameData.GetTaskDataList(SelectedTabIndex);
		taskDataList.Sort((DangoBrawlTaskData a, DangoBrawlTaskData b) => Array.IndexOf(StatusOrder, a.Status) - Array.IndexOf(StatusOrder, b.Status));
		Action callBack = null;
		if (scrollToTop)
		{
			callBack = () =>
			{
				QuestScroll?.ScrollToTop(0);
			};
		}
		QuestScroll?.RefreshByData(taskDataList, callBack, playGridAnim: true);
	}

	private DangoBrawlRewardItem CreateQuestItem()
	{
		DangoBrawlRewardItem dangoBrawlRewardItem = new DangoBrawlRewardItem();
		dangoBrawlRewardItem.SetReceiveClickCallback(OnClickTaskReceive);
		return dangoBrawlRewardItem;
	}

	private void InitProgressReward()
	{
		GiftLayout = new GenericLayout<DangoBrawlGiftItem, int>((UUILayoutBase)(object)GetHorizontalLayout(8), CreateGiftItem);
		ProgressBarWidth = ((UUIItem)GetSprite(7)).GetWidth();
	}

	private DangoBrawlGiftItem CreateGiftItem()
	{
		return new DangoBrawlGiftItem
		{
			ReceiveCallback = OnProgressRewardReceiveCallback
		};
	}

	private void OnProgressRewardReceiveCallback()
	{
		RefreshView();
	}

	private void RefreshProgressReward()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int currentMilestone = OutGameData.GetCurrentMilestone();
		IReadOnlyList<DangoBrawlScoreReward> allDangoBrawlScoreAwardConfig = DangoBrawlConfig.Instance.GetAllDangoBrawlScoreAwardConfig();
		List<int> list = new List<int>();
		foreach (DangoBrawlScoreReward item in allDangoBrawlScoreAwardConfig)
		{
			DangoBrawlScoreReward current = item;
			list.Add(current.Id);
		}
		RefreshProgressItem(currentMilestone, list);
	}

	private void RefreshProgressItem(int currentProgress, IReadOnlyList<int> rewardIdList)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(currentProgress.ToString(), true);
		}
		float num = 0f;
		float num2 = 0f;
		int count = rewardIdList.Count;
		if (count <= 0)
		{
			GiftLayout?.RefreshByData(Array.Empty<int>());
			return;
		}
		int num3 = 0;
		for (int i = 0; i < count; i++)
		{
			int id = rewardIdList[i];
			DangoBrawlScoreReward value = DangoBrawlConfig.Instance.GetScoreRewardConfigById(id).Value;
			if (currentProgress >= value.Score)
			{
				num += 1f / (float)count;
			}
			else if (currentProgress > num3)
			{
				int score = value.Score;
				float num4 = ProgressBarWidth / (float)count - 130f;
				float num5 = (float)(currentProgress - num3) / (float)(score - num3);
				num2 = (num4 * num5 + 65f) / ProgressBarWidth;
				break;
			}
			num3 = value.Score;
		}
		float num6 = num + num2;
		GetSprite(7).SetFillAmount(num6);
		UUISprite sprite = GetSprite(10);
		bool flag = num6 > 0f;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		GiftLayout?.RefreshByData(rewardIdList);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__31))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		HotKeyComponentUtil.SetupComponents(RootItem, EHotKeyCacheKey.RewardTakeDataCallback, (RewardTakeComponent component) =>
		{
			component.SetDataCallback(() => OutGameData.GetLastNotTakenScoreRewardIndex());
		});
		RefreshView();
		RefreshRemainTime();
	}

	protected override void OnTick(float delta)
	{
		RefreshRemainTime();
	}

	private void RefreshView()
	{
		RefreshQuestScroll();
		RefreshProgressReward();
		RefreshTabRedDot();
	}

	private void SyncTabCanReceive()
	{
		foreach (DangoBrawlRewardTabData tab in TabList)
		{
			tab.CanReceive = OutGameData.IsTaskHasRedDot(tab.Id);
		}
	}

	private void RefreshTabRedDot()
	{
		if (TabLayout != null)
		{
			SyncTabCanReceive();
			List<DangoBrawlRewardTabItem> layoutItemList = TabLayout.GetLayoutItemList();
			for (int i = 0; i < layoutItemList.Count && i < TabList.Count; i++)
			{
				DangoBrawlRewardTabItem dangoBrawlRewardTabItem = layoutItemList[i];
				DangoBrawlRewardTabData dangoBrawlRewardTabData = TabList[i];
				dangoBrawlRewardTabItem.SetRedDotVisible(dangoBrawlRewardTabData.CanReceive);
			}
		}
	}

	private void RefreshRemainTime()
	{
		string text = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? "";
		string text2 = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndOpenTime, text) ?? "";
		UUIText? text3 = GetText(11);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnClickDetail()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityData.Id);
		if (activityConfigById.HasValue)
		{
			ItemController instance = ItemController.Instance;
			DangoBrawlActivity value = activityConfigById.Value;
			instance.OpenItemTipsByItemId(value.LimitScoreRewardId);
		}
	}

	private void OnClickTaskReceive()
	{
		List<int> taskCanClaimableIdListByTabId = ActivityData.GetTaskCanClaimableIdListByTabId(SelectedTabIndex);
		if (taskCanClaimableIdListByTabId.Count > 0)
		{
			ActivityDangoBrawlController.Instance.RequestTaskReward(taskCanClaimableIdListByTabId, RefreshView);
		}
	}
}
