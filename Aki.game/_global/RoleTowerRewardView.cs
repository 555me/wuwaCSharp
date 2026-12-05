using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRewardView : UiViewBase
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int TabScroll = 1;

		public const int UiItemRewardMenuItem = 2;

		public const int RewardItemScroll = 3;

		public const int UiItemRewardItem = 4;

		public const int TxtTime = 5;

		public const int PnlBottom = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRewardView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals8.GetItem(0));
					CS_0024_003C_003E8__locals8.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals8.CloseMe();
					});
					RoleTowerModel.Instance.AddHomeBtnLeaveDungeonCallback(CS_0024_003C_003E8__locals8.UiBehaviourHomeBtn);
					CS_0024_003C_003E8__locals8.BottomPanel = new RoleTowerRewardBottomPanel();
					UniTask val = CS_0024_003C_003E8__locals8.BottomPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(6)).GetOwner());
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

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<RoleTowerRewardTabItem, RoleTowerRewardTabData>? TabList;

	private GenericScrollViewNew<RoleTowerRewardItem, RoleTowerRewardItemData>? RewardItemList;

	private RoleTowerRewardBottomPanel? BottomPanel;

	private UUIInturnAnimController? RewardListAnim;

	private int CurTabId;

	public RoleTowerRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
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
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		TabList = new GenericScrollViewNew<RoleTowerRewardTabItem, RoleTowerRewardTabData>(GetScrollViewWithScrollbar(1), CreateTabItem);
		RewardItemList = new GenericScrollViewNew<RoleTowerRewardItem, RoleTowerRewardItemData>(GetScrollViewWithScrollbar(3), () => new RoleTowerRewardItem());
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor val = ((UUIScrollViewComponent)scrollViewWithScrollbar).Content.Get();
			obj = ((val != null) ? ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		RewardListAnim = (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIInturnAnimController? rewardListAnim = RewardListAnim;
		if (rewardListAnim != null)
		{
			rewardListAnim.Play("", -1, false);
		}
		return UniTask.CompletedTask;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerRewardReceive, (Action)OnRewardReceive);
		EventSystem.Instance.Add(EEventName.RoleTowerInfoUpdate, (Action)OnRewardReceive);
		ActivityController.Instance.RegisterRefreshTimerDelegate(OnTimerRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerRewardReceive, (Action)OnRewardReceive);
		EventSystem.Instance.Remove(EEventName.RoleTowerInfoUpdate, (Action)OnRewardReceive);
		ActivityController.Instance.UnregisterRefreshTimerDelegate(OnTimerRefresh);
	}

	protected override void OnBeforeShow()
	{
		InitSelectTab();
		RefreshTabList();
		RefreshRewardList();
		RefreshTime();
		BottomPanel?.Refresh();
		HotKeyComponentUtil.SetupComponents(RootItem, EHotKeyCacheKey.RewardTakeDataCallback, (RewardTakeComponent component) =>
		{
			component.SetDataCallback(() => RoleTowerModel.Instance.GetLastNotTakenScoreRewardIndex());
		});
	}

	private RoleTowerRewardTabItem CreateTabItem()
	{
		RoleTowerRewardTabItem roleTowerRewardTabItem = new RoleTowerRewardTabItem();
		roleTowerRewardTabItem.SetClickCallback(OnClickTab);
		return roleTowerRewardTabItem;
	}

	private void InitSelectTab()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleTowerRewardTab> rewardTabCfgList = RoleTowerModel.Instance.GetRewardTabCfgList();
		int curTabId;
		if (rewardTabCfgList.Count <= 0)
		{
			curTabId = 0;
		}
		else
		{
			RoleTowerRewardTab val = rewardTabCfgList[0];
			curTabId = val.Id;
		}
		CurTabId = curTabId;
	}

	private void RefreshTabList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleTowerRewardTab> rewardTabCfgList = RoleTowerModel.Instance.GetRewardTabCfgList();
		List<RoleTowerRewardTabData> list = new List<RoleTowerRewardTabData>();
		foreach (RoleTowerRewardTab item in rewardTabCfgList)
		{
			RoleTowerRewardTab current = item;
			list.Add(new RoleTowerRewardTabData
			{
				TabId = current.Id,
				IsSelected = (current.Id == CurTabId)
			});
		}
		TabList?.RefreshByData(list);
	}

	private void RefreshRewardList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleTowerReward> rewardCfgListByTab = RoleTowerModel.Instance.GetRewardCfgListByTab(CurTabId);
		List<RoleTowerRewardItemData> list = new List<RoleTowerRewardItemData>();
		foreach (RoleTowerReward item in rewardCfgListByTab)
		{
			RoleTowerReward current = item;
			list.Add(new RoleTowerRewardItemData
			{
				RewardId = current.Id
			});
		}
		RewardItemList?.RefreshByData(list);
	}

	private void RefreshTime()
	{
		ActivityRoleTowerData data = ActivityRoleTowerController.Instance.Data;
		UUIText text = GetText(5);
		if (data == null)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		var (flag, text2, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(data);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag && text != null)
		{
			text.SetText(text2, true);
		}
	}

	private void OnTimerRefresh(float delta)
	{
		RefreshTime();
	}

	private void OnClickTab(int tabId)
	{
		CurTabId = tabId;
		RefreshTabList();
		RefreshRewardList();
		UUIInturnAnimController? rewardListAnim = RewardListAnim;
		if (rewardListAnim != null)
		{
			rewardListAnim.Play("", -1, false);
		}
	}

	private void OnRewardReceive()
	{
		RefreshTabList();
		RefreshRewardList();
		BottomPanel?.Refresh();
	}
}
