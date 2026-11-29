using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoLimitedTimeRewardView(UiViewInfo info) : UiTickViewBase(info)
{
	private enum EComponents
	{
		Caption,
		QuestScroll,
		QuestItem,
		TabLayout,
		TabItem,
		PanelBottom,
		DetailButton,
		TextDelayTime,
		DetailName,
		DetailDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoLimitedTimeRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoLimitedTimeRewardView kurotatoLimitedTimeRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoLimitedTimeRewardView.CaptionItem = new PopupCaptionItem();
					kurotatoLimitedTimeRewardView.BottomItem = new KurotatoLimitedTimeRewardBottomItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						kurotatoLimitedTimeRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoLimitedTimeRewardView.GetItem(0)).GetOwner()),
						kurotatoLimitedTimeRewardView.BottomItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoLimitedTimeRewardView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				kurotatoLimitedTimeRewardView.CaptionItem.SetCloseCallBack(kurotatoLimitedTimeRewardView.OnCloseClick);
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

	private KurotatoLimitedTimeRewardBottomItem? BottomItem;

	private UUIText? TimeTextItem;

	private string? FormatTimeText;

	private GenericScrollViewNew<KurotatoRewardItem, KurotatoRewardItemData>? QuestScroll;

	private GenericLayout<TabItem, KurotatoRewardTab>? TabLayout;

	private int SelectedTabIndex = -1;

	private readonly EKurotatoRewardStatus[] StatusOrder = new EKurotatoRewardStatus[3]
	{
		EKurotatoRewardStatus.CanReceive,
		EKurotatoRewardStatus.Doing,
		EKurotatoRewardStatus.Taken
	};

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickDetail));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoLimitRewardData, (Action)RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoLimitRewardData, (Action)RefreshView);
	}

	protected override void OnStart()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		InitQuestScroll();
		InitTabLayout();
		BottomItem?.Refresh();
		TimeTextItem = GetText(7);
		FormatTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		KurotatoActivityConfig value = KurotatoModel.Instance.GetActivityConfig().Value;
		Nullable config = ConfigBackgroundCardById.GetConfig(value.PersonalCardId, true);
		if (config.HasValue)
		{
			UUIText? text = GetText(8);
			BackgroundCard value2;
			if (text != null)
			{
				value2 = config.Value;
				text.ShowTextNew(value2.Title);
			}
			UUIText? text2 = GetText(9);
			if (text2 != null)
			{
				value2 = config.Value;
				text2.ShowTextNew(value2.AttributesDescription);
			}
		}
	}

	private void InitTabLayout()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		Func<TabItem> gridProxyCreateFunction = CreateTabItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		TabLayout = new GenericLayout<TabItem, KurotatoRewardTab>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		IReadOnlyList<KurotatoRewardTab> allRewardTabConfig = KurotatoConfig.Instance.GetAllRewardTabConfig();
		TabLayout.RefreshByData(allRewardTabConfig, () =>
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
		RefreshQuestScroll();
		QuestScroll?.ScrollToTopByIndex(0);
	}

	private void InitQuestScroll()
	{
		QuestScroll = new GenericScrollViewNew<KurotatoRewardItem, KurotatoRewardItemData>(GetScrollViewWithScrollbar(1), CreateQuestItem);
	}

	private void RefreshQuestScroll()
	{
		List<KurotatoLimitedTimeRewardItemData> limitedTimeTaskListByTabId = KurotatoActivityController.Instance.GetActivityData().GetLimitedTimeTaskListByTabId(SelectedTabIndex);
		limitedTimeTaskListByTabId.Sort((KurotatoLimitedTimeRewardItemData a, KurotatoLimitedTimeRewardItemData b) => Array.IndexOf(StatusOrder, a.Status) - Array.IndexOf(StatusOrder, b.Status));
		QuestScroll?.RefreshByData(limitedTimeTaskListByTabId, null, playGridAnim: true);
	}

	private KurotatoRewardItem CreateQuestItem()
	{
		KurotatoRewardItem kurotatoRewardItem = new KurotatoRewardItem();
		kurotatoRewardItem.SetReceiveClickCallback(OnClickTaskReceive);
		return kurotatoRewardItem;
	}

	protected override void OnTick(float delta)
	{
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		if (activityData == null)
		{
			CloseMe();
			return;
		}
		if (!activityData.CheckIfInLimitTime())
		{
			CloseMe();
			return;
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndRewardTime, FormatTimeText);
		UUIText? timeTextItem = TimeTextItem;
		if (timeTextItem != null)
		{
			timeTextItem.SetText(remainTimeText, true);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		HotKeyComponentUtil.SetupComponents(RootItem, EHotKeyCacheKey.RewardTakeDataCallback, (RewardTakeComponent component) =>
		{
			component.SetDataCallback(() => KurotatoActivityController.Instance.GetActivityData().GetLastNotTakenScoreRewardIndex());
		});
		RefreshView();
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void RefreshView()
	{
		BottomItem?.Refresh();
		RefreshQuestScroll();
	}

	private void OnClickDetail()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
		if (activityConfig.HasValue)
		{
			KurotatoActivityConfig value = activityConfig.Value;
			int personalCardId = value.PersonalCardId;
			if (personalCardId > 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(personalCardId);
			}
		}
	}

	private void OnClickTaskReceive()
	{
		List<int> limitedTimeTaskCanClaimableIdListByTabId = KurotatoActivityController.Instance.GetActivityData().GetLimitedTimeTaskCanClaimableIdListByTabId(SelectedTabIndex);
		if (limitedTimeTaskCanClaimableIdListByTabId.Count > 0)
		{
			KurotatoActivityController.Instance.RequestLimitTimeReward(limitedTimeTaskCanClaimableIdListByTabId, RefreshView);
		}
	}
}
