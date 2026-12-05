using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponents
	{
		public const int UiItemCaption = 0;

		public const int TabLayout = 1;

		public const int TogTab = 2;

		public const int BtnLook = 3;

		public const int TxtRemainTime = 4;

		public const int ScrollLayout = 5;

		public const int ScrollItem = 6;

		public const int DownRewardLayout = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSliderItem_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkTaskView cyberPunkTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = cyberPunkTaskView.GetItem(7);
					cyberPunkTaskView.SliderItem = new CyberPunkTaskSliderItem();
					cyberPunkTaskView.SliderItem.SetOnClaim(cyberPunkTaskView.OnClaimSliderReward);
					UniTask val = cyberPunkTaskView.SliderItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSliderItem_003Ed__25>(ref val2, ref this);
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
				cyberPunkTaskView.RefreshSliderItem();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTopItem_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkTaskView cyberPunkTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cyberPunkTaskView.TopItem = new CyberPunkTaskTopItem();
					cyberPunkTaskView.TopItem.SetOnClose(cyberPunkTaskView.OnClickBack);
					UniTask val = cyberPunkTaskView.TopItem.CreateThenShowByActorAsync(((UActorComponent)cyberPunkTaskView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTopItem_003Ed__22>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CyberPunkTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CyberPunkTaskView cyberPunkTaskView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d6;
					}
					val2 = cyberPunkTaskView.InitTopItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				cyberPunkTaskView.InitTabLayout();
				cyberPunkTaskView.InitTaskScroll();
				val2 = cyberPunkTaskView.InitSliderItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_00d6;
				IL_00d6:
				val.GetResult();
				cyberPunkTaskView.InitTabData();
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

	private CyberPunkTaskTopItem? TopItem;

	private GenericLayout<CyberPunkTaskTabItem, CyberPunkTaskTabData>? TabLayout;

	private GenericScrollViewNew<CyberPunkTaskScrollItem, CyberPunkTaskData>? TaskScroll;

	private UUIInturnAnimController? TaskScrollAnimController;

	private CyberPunkTaskSliderItem? SliderItem;

	private int SelectedTabIndex;

	private CyberPunkTaskTabItem? SelectTabItem;

	private List<CyberPunkTaskTabData> TabDataList = new List<CyberPunkTaskTabData>();

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickLook));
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
		EventSystem.Instance.Add(EEventName.OnCyberPunkTaskRefresh, (Action)OnCyberPunkTaskRefresh);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		ActivityController.Instance.RegisterRefreshTimerDelegate(OnTimerRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCyberPunkTaskRefresh, (Action)OnCyberPunkTaskRefresh);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		ActivityController.Instance.UnregisterRefreshTimerDelegate(OnTimerRefresh);
	}

	private void OnTimerRefresh(float delta)
	{
		RefreshTimerText();
	}

	protected override void OnBeforeShow()
	{
		if (TabDataList.Count > 0)
		{
			RefreshView();
		}
	}

	private void OnCyberPunkTaskRefresh()
	{
		if (TabDataList.Count == 0)
		{
			InitTabData();
			if (TabDataList.Count == 0)
			{
				return;
			}
			RefreshView();
		}
		else
		{
			RefreshTaskList(TabDataList[SelectedTabIndex]);
		}
		RefreshSliderItem();
	}

	private void OnRefreshRedDot(int activityId)
	{
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null && currentActivityData.Id == activityId)
		{
			RefreshSliderItem();
		}
	}

	private void OnClickTabItem(int tabId, CyberPunkTaskTabItem tabItem)
	{
		SelectTabItem?.SetSelected(selected: false);
		SelectTabItem = tabItem;
		SelectTabItem.SetSelected(selected: true);
		CyberPunkTaskTabData cyberPunkTaskTabData = TabDataList.Find((CyberPunkTaskTabData t) => t.TabId == tabId);
		if (cyberPunkTaskTabData != null)
		{
			int num = TabDataList.IndexOf(cyberPunkTaskTabData);
			if (SelectedTabIndex != num)
			{
				SelectedTabIndex = num;
				RefreshTaskList(cyberPunkTaskTabData, resetScroll: true);
			}
		}
	}

	private void OnClaimSliderReward(int scoreId)
	{
		CyberPunkController.Instance.RequestScoreReward(scoreId);
	}

	private void OnClickBack()
	{
		UiManager.Instance.CloseView(EUiViewName.CyberPunkTaskView);
	}

	private void OnClickLook()
	{
		if (SliderItem != null)
		{
			int currentItemId = SliderItem.GetCurrentItemId();
			if (currentItemId > 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(currentItemId);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitTopItem_003Ed__22))]
	private UniTask InitTopItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTopItem_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTopItem_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTabLayout()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(1);
		TabLayout = new GenericLayout<CyberPunkTaskTabItem, CyberPunkTaskTabData>((UUILayoutBase)(object)verticalLayout, OnCreateTabItem);
	}

	private void InitTaskScroll()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		TaskScroll = new GenericScrollViewNew<CyberPunkTaskScrollItem, CyberPunkTaskData>(scrollViewWithScrollbar, OnCreateTaskItem);
		AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
		UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		TaskScrollAnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
	}

	[AsyncStateMachine(typeof(_003CInitSliderItem_003Ed__25))]
	private UniTask InitSliderItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSliderItem_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSliderItem_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CyberPunkTaskTabItem OnCreateTabItem()
	{
		return new CyberPunkTaskTabItem
		{
			OnTabClickCallback = OnClickTabItem
		};
	}

	private CyberPunkTaskScrollItem OnCreateTaskItem()
	{
		return new CyberPunkTaskScrollItem();
	}

	private void InitTabData()
	{
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			TabDataList = currentActivityData.GetCyberPunkTaskTabDataList();
		}
	}

	private void RefreshView()
	{
		if (TabDataList.Count != 0)
		{
			TabLayout?.RefreshByData(TabDataList, () =>
			{
				InitializeSelectedTab();
			});
			RefreshTimerText();
		}
	}

	private void InitializeSelectedTab()
	{
		if (TabDataList.Count == 0)
		{
			return;
		}
		int num = SelectedTabIndex;
		if (num < 0 || num >= TabDataList.Count)
		{
			num = 0;
		}
		CyberPunkTaskTabData tabData = TabDataList[num];
		CyberPunkTaskTabItem cyberPunkTaskTabItem = TabLayout?.GetLayoutItemByIndex(num);
		if (cyberPunkTaskTabItem != null)
		{
			for (int i = 0; i < TabDataList.Count; i++)
			{
				CyberPunkTaskTabData cyberPunkTaskTabData = TabDataList[i];
				CyberPunkTaskTabItem? cyberPunkTaskTabItem2 = TabLayout?.GetLayoutItemByIndex(i);
				cyberPunkTaskTabItem2?.SetTabIconByTabId(cyberPunkTaskTabData.TabId);
				cyberPunkTaskTabItem2?.SetSelected(i == num);
			}
			SelectTabItem = cyberPunkTaskTabItem;
			SelectTabItem.SetSelected(selected: true);
			SelectedTabIndex = num;
			RefreshTaskList(tabData);
		}
	}

	private void RefreshTaskList(CyberPunkTaskTabData tabData, bool resetScroll = false)
	{
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			TaskScroll?.RefreshByData(new List<CyberPunkTaskData>());
			return;
		}
		List<CyberPunkTaskData> cyberPunkTaskListByTabId = currentActivityData.GetCyberPunkTaskListByTabId(tabData.TabId);
		TaskScroll?.RefreshByData(cyberPunkTaskListByTabId, () =>
		{
			if (resetScroll)
			{
				ResetTaskScrollState();
			}
			PlayTaskScrollInturnAnimation();
		});
	}

	private void ResetTaskScrollState()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
		}
		if (TaskScroll == null)
		{
			return;
		}
		foreach (CyberPunkTaskScrollItem scrollItem in TaskScroll.GetScrollItemList())
		{
			scrollItem.ResetScroll();
		}
	}

	private void PlayTaskScrollInturnAnimation()
	{
		UUIInturnAnimController? taskScrollAnimController = TaskScrollAnimController;
		if (taskScrollAnimController != null)
		{
			taskScrollAnimController.Play("", -1, false);
		}
	}

	private void RefreshSliderItem()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (SliderItem != null)
		{
			CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
			if (currentActivityData != null)
			{
				CyberPunkTaskSliderData cyberPunkTaskSliderData = currentActivityData.GetCyberPunkTaskSliderData();
				CyberPunkTaskData cyberPunkTaskData = new CyberPunkTaskData();
				cyberPunkTaskData.Id = cyberPunkTaskSliderData.Id;
				cyberPunkTaskData.Target = cyberPunkTaskSliderData.Target;
				cyberPunkTaskData.Current = cyberPunkTaskSliderData.Current;
				cyberPunkTaskData.Status = cyberPunkTaskSliderData.Status;
				SliderItem.Refresh(cyberPunkTaskData, isSelected: false, 0);
			}
		}
	}

	private void RefreshTimerText()
	{
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText("", true);
			}
			return;
		}
		var (flag, text2, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(currentActivityData);
		if (flag)
		{
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText(text2, true);
			}
		}
		else
		{
			UUIText? text4 = GetText(4);
			if (text4 != null)
			{
				text4.SetText("", true);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BackToBattleViewBtn")
		{
			UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(GetRootActor(), TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass()), false);
			AActor val = ((componentInChildren != null) ? componentInChildren.GetOwner() : null);
			if (val == null)
			{
				return null;
			}
			UActorComponent componentInChildren2 = ULGUIBPLibrary.GetComponentInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()), false);
			UActorComponent obj = ((componentInChildren2 is UUIButtonComponent) ? componentInChildren2 : null);
			UUIItem val2 = ((obj != null) ? ((ULGUIBehaviour)obj).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}
}
