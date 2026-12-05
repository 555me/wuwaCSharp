using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringMonorRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringMonorRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringMonorRewardView springMonorRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					springMonorRewardView.CaptionItem = new PopupCaptionItem();
					list.Add(springMonorRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)springMonorRewardView.GetItem(0)).GetOwner()));
					springMonorRewardView.BottomItem = new SpringManorRewardBottomItem();
					list.Add(springMonorRewardView.BottomItem.CreateThenShowByActorAsync(((UActorComponent)springMonorRewardView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<TabItem, int>? TabLayout;

	private GenericScrollViewNew<SpringManorRewardQuestItem, int>? QuestScroll;

	private int SelectedTabIndex = -1;

	private SpringManorRewardBottomItem? BottomItem;

	private UUIText? TimeTextItem;

	private string? FormatTimeText;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILayoutBase));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickPreview));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCaption();
		InitQuestScroll();
		InitTabLayout();
		BottomItem?.Refresh();
		TimeTextItem = GetText(7);
		FormatTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
	}

	protected override void OnBeforeHide()
	{
		GameSettingsDeviceRender instance = GameSettingsDeviceRender.Instance;
		EUiViewName? eUiViewName = ViewInfo?.Name;
		instance.CancelPerformanceLimit(eUiViewName.HasValue ? ((string)eUiViewName.GetValueOrDefault()) : null);
	}

	protected override void OnTick(float delta)
	{
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(SpringManorModel.Instance.ActivityData.EndShowTime, FormatTimeText);
		UUIText? timeTextItem = TimeTextItem;
		if (timeTextItem != null)
		{
			timeTextItem.SetText(remainTimeText, true);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SpringManorTaskUpdateNotify, (Action)RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SpringManorTaskUpdateNotify, (Action)RefreshView);
	}

	private void RefreshView()
	{
		TabLayout?.RefreshWithoutDataSync();
		RefreshQuestScroll();
		BottomItem?.Refresh();
	}

	private void InitCaption()
	{
		CaptionItem.SetCloseCallBack(OnClickClose);
		CaptionItem?.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(502);
		});
	}

	private void InitTabLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(3);
		Func<TabItem> gridProxyCreateFunction = CreateTabItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		TabLayout = new GenericLayout<TabItem, int>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		List<int> rewardTaskTabList = SpringManorModel.Instance.GetRewardTaskTabList();
		TabLayout.RefreshByData(rewardTaskTabList, () =>
		{
			TabLayout?.GetLayoutItemByIndex(0)?.SetToggleSelect(isSelected: true, fireEvent: true);
		});
	}

	private TabItem CreateTabItem()
	{
		TabItem tabItem = new TabItem();
		tabItem.SetTabClickCallback(OnClickTab);
		return tabItem;
	}

	private void OnClickTab(int tabIndex)
	{
		SelectedTabIndex = tabIndex;
		TabLayout?.SelectGridProxy(tabIndex);
		RefreshQuestScroll(keepPosition: false);
	}

	private void InitQuestScroll()
	{
		QuestScroll = new GenericScrollViewNew<SpringManorRewardQuestItem, int>(GetScrollViewWithScrollbar(1), CreateQuestItem);
	}

	private void RefreshQuestScroll(bool keepPosition = true)
	{
		List<int> rewardTaskListByTabId = SpringManorModel.Instance.ActivityData.GetRewardTaskListByTabId(SelectedTabIndex);
		rewardTaskListByTabId.Sort((int idA, int idB) =>
		{
			ActivitySpringManorTaskData rewardTaskData = SpringManorModel.Instance.ActivityData.GetRewardTaskData(idA);
			ActivitySpringManorTaskData? rewardTaskData2 = SpringManorModel.Instance.ActivityData.GetRewardTaskData(idB);
			EActivityTaskState status = rewardTaskData.Status;
			EActivityTaskState status2 = rewardTaskData2.Status;
			return (status != status2) ? (status - status2) : (rewardTaskData.Sort - rewardTaskData.Sort);
		});
		Action callBack = null;
		if (!keepPosition)
		{
			callBack = () =>
			{
				QuestScroll?.ScrollToTop(0);
			};
		}
		QuestScroll?.RefreshByData(rewardTaskListByTabId, callBack, playGridAnim: true);
	}

	private SpringManorRewardQuestItem CreateQuestItem()
	{
		SpringManorRewardQuestItem springManorRewardQuestItem = new SpringManorRewardQuestItem();
		springManorRewardQuestItem.SetReceiveClickCallback(OnClickTaskReceive);
		springManorRewardQuestItem.OnSkipClick = OnClickTaskSkip;
		return springManorRewardQuestItem;
	}

	private void OnClickTaskSkip(ESpringRewardTaskSkipType skipType)
	{
		if (skipType == ESpringRewardTaskSkipType.WorldPosition)
		{
			CloseMe();
		}
	}

	private void OnClickTaskReceive()
	{
		SpringManorController.Instance.RequestTaskRewardReceive(SelectedTabIndex, RefreshView);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickPreview()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SpringManorModel instance = SpringManorModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			SpringFestival activityConfig = instance.GetActivityConfig();
			num = activityConfig.VisionSkinItemId;
		}
		int? num2 = num;
		CalabashController.Instance.JumpToCalabashCollectTabViewOnlyShow(num2.Value, onlyShow: true);
	}
}
