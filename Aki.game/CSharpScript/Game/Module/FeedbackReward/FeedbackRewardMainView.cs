using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FeedbackReward;

public class FeedbackRewardMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ECompDefine
	{
		CaptionItem,
		LeftBtn,
		RightBtn,
		DetailBtn,
		RewardDesText,
		RewardNameText,
		CanGetItem,
		HaveGetItem,
		PageLayout,
		PageItem,
		RewardRootItem,
		DayText,
		TaskLayout,
		TaskItem,
		PointText,
		RewardScrollView,
		RewardItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeedbackRewardMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FeedbackRewardMainView feedbackRewardMainView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					feedbackRewardMainView.RewardPanelItem = new RewardPanel();
					list.Add(feedbackRewardMainView.RewardPanelItem.CreateThenShowByResourceIdAsync("PnlFeedbackRewardA", feedbackRewardMainView.GetItem(10)));
					feedbackRewardMainView.RewardList = FeedbackRewardModel.Instance.GetAllRewardList();
					List<int>.Enumerator enumerator = feedbackRewardMainView.RewardList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(current);
							if (givebackScoreRewardById.HasValue)
							{
								GivebackScoreReward valueOrDefault = givebackScoreRewardById.GetValueOrDefault();
								if (valueOrDefault.ShowType == 1)
								{
									continue;
								}
							}
							feedbackRewardMainView.ShowRewardList.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					int count = feedbackRewardMainView.ShowRewardList.Count;
					UUIItem item = feedbackRewardMainView.GetItem(9);
					UUIItem parent = ((ULGUIBehaviour)feedbackRewardMainView.GetHorizontalLayout(8)).RootUIComp.Get();
					for (int i = 0; i < count; i++)
					{
						PageItem pageItem = new PageItem();
						UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)parent);
						list.Add(pageItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						feedbackRewardMainView.PageList.Add(pageItem);
					}
					item.SetUIActive(false);
					list.Add(FeedbackRewardController.Instance.GivebackInfoRequest());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				AUIBaseActor? rootActor = feedbackRewardMainView.RootActor;
				if (rootActor != null)
				{
					rootActor.OnSequencePlayEvent.Bind((Action<string, string>)feedbackRewardMainView.OnPlaySequenceEvent);
				}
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

	private PopupCaptionItem? CaptionItem;

	private readonly List<PageItem> PageList = new List<PageItem>();

	private List<int> RewardList = new List<int>();

	private readonly List<int> ShowRewardList = new List<int>();

	private int CurrentShowRewardIndex;

	private RewardPanel? RewardPanelItem;

	private GenericScrollViewNew<RewardItem, int>? RewardScrollView;

	private GenericLayout<TaskItem, int>? TaskLayout;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIArtText));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickLeftBtn));
		num++;
		span2[num] = (2, new Action(OnClickRightBtn));
		num++;
		span2[num] = (3, new Action(OnClickDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FeedbackRewardRefresh, (Action)FeedbackRewardRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FeedbackRewardRefresh, (Action)FeedbackRewardRefresh);
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		RewardScrollView = new GenericScrollViewNew<RewardItem, int>(GetScrollViewWithScrollbar(15), InitRewardItem);
		TaskLayout = new GenericLayout<TaskItem, int>((UUILayoutBase)(object)GetVerticalLayout(12), InitTaskItem);
		foreach (int showReward in ShowRewardList)
		{
			if (FeedbackRewardModel.Instance.GetFeedbackRewardState(showReward) != EFeedbackRewardState.Claimed)
			{
				CurrentShowRewardIndex = ShowRewardList.IndexOf(showReward);
				break;
			}
		}
		RefreshRewardPanel();
		RefreshRewardLayout();
		RefreshTaskPanel();
	}

	private RewardItem InitRewardItem()
	{
		return new RewardItem();
	}

	private TaskItem InitTaskItem()
	{
		return new TaskItem();
	}

	private void RefreshRewardPanel()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		int num = ShowRewardList[CurrentShowRewardIndex];
		Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(num);
		if (!givebackScoreRewardById.HasValue)
		{
			return;
		}
		GivebackScoreReward value = givebackScoreRewardById.Value;
		object obj;
		if (!StringUtils.IsEmpty(value.IconLarge))
		{
			value = givebackScoreRewardById.Value;
			obj = value.IconLarge;
		}
		else
		{
			obj = null;
		}
		string texturePath = (string)obj;
		RewardPanel? rewardPanelItem = RewardPanelItem;
		if (rewardPanelItem != null)
		{
			value = givebackScoreRewardById.Value;
			rewardPanelItem.RefreshItem(texturePath, value.PlayerTitleId);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		value = givebackScoreRewardById.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(4);
		value = givebackScoreRewardById.Value;
		instance2.SetLocalTextNew(text2, value.DesText);
		UUIItem val = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		value = givebackScoreRewardById.Value;
		val.SetUIActive(value.ShowType != 1);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(CurrentShowRewardIndex < ShowRewardList.Count - 1);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(CurrentShowRewardIndex > 0);
		foreach (PageItem page in PageList)
		{
			page.RefreshItem(CurrentShowRewardIndex == PageList.IndexOf(page));
		}
		EFeedbackRewardState feedbackRewardState = FeedbackRewardModel.Instance.GetFeedbackRewardState(num);
		GetItem(6).SetUIActive(feedbackRewardState == EFeedbackRewardState.Finish);
		GetItem(7).SetUIActive(feedbackRewardState == EFeedbackRewardState.Claimed);
		foreach (RewardItem item in RewardScrollView?.GetScrollItemList() ?? new List<RewardItem>())
		{
			item.SetPreviewVisible(item.RewardId == num);
		}
	}

	private void RefreshRewardLayout()
	{
		RewardScrollView?.RefreshByData(RewardList, () =>
		{
			List<RewardItem> obj = RewardScrollView?.GetScrollItemList() ?? new List<RewardItem>();
			bool flag = false;
			foreach (RewardItem item in obj)
			{
				if (FeedbackRewardModel.Instance.GetFeedbackRewardState(item.RewardId) == EFeedbackRewardState.UnFinish && !flag)
				{
					RewardScrollView?.LateScrollTo(item.GetRootItem());
					flag = true;
				}
				item.SetPreviewVisible(item.RewardId == ShowRewardList[CurrentShowRewardIndex]);
			}
		});
		GetText(14).SetText(Math.Min(FeedbackRewardModel.Instance.CurrentPointCount, FeedbackRewardModel.Instance.MaxShowScore).ToString(), true);
	}

	private void RefreshTaskPanel()
	{
		GetArtText(11).SetText(FeedbackRewardModel.Instance.CurrentLoginDayCount.ToString());
		List<int> feedbackTaskList = FeedbackRewardModel.Instance.GetFeedbackTaskList();
		TaskLayout?.RefreshByData(feedbackTaskList);
	}

	private void OnClickLeftBtn()
	{
		if (CurrentShowRewardIndex > 0)
		{
			UiViewSequence?.PlaySequence("Switch_Left");
			CurrentShowRewardIndex--;
		}
	}

	private void OnClickRightBtn()
	{
		if (CurrentShowRewardIndex < ShowRewardList.Count - 1)
		{
			UiViewSequence?.PlaySequence("Switch_Right");
			CurrentShowRewardIndex++;
		}
	}

	private void OnClickDetailBtn()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int id = ShowRewardList[CurrentShowRewardIndex];
		Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(id);
		if (!givebackScoreRewardById.HasValue)
		{
			return;
		}
		GivebackScoreReward value = givebackScoreRewardById.Value;
		if (value.SkipParam <= 0)
		{
			return;
		}
		value = givebackScoreRewardById.Value;
		if (value.ShowType == 3)
		{
			ItemController instance = ItemController.Instance;
			value = givebackScoreRewardById.Value;
			instance.OpenTitleTipsByItemId(value.SkipParam);
			return;
		}
		value = givebackScoreRewardById.Value;
		if (value.ShowType == 2)
		{
			UiManager instance2 = UiManager.Instance;
			EUiViewName flySkinShowView = EUiViewName.FlySkinShowView;
			value = givebackScoreRewardById.Value;
			instance2.OpenView(flySkinShowView, value.SkipParam);
		}
		else
		{
			ItemController instance3 = ItemController.Instance;
			value = givebackScoreRewardById.Value;
			instance3.OpenItemTipsByItemId(value.SkipParam);
		}
	}

	private void FeedbackRewardRefresh()
	{
		foreach (int showReward in ShowRewardList)
		{
			if (FeedbackRewardModel.Instance.GetFeedbackRewardState(showReward) != EFeedbackRewardState.Claimed)
			{
				CurrentShowRewardIndex = ShowRewardList.IndexOf(showReward);
				break;
			}
		}
		RefreshRewardPanel();
		RefreshRewardLayout();
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Item_Switch")
		{
			RefreshRewardPanel();
		}
	}
}
