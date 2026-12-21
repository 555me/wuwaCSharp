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

public class AdvanceNoticeRootView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int ContentRootItem = 1;

		public const int ArrowUpItem = 2;

		public const int ArrowDownItem = 3;

		public const int ThumbScrollView = 4;

		public const int ThumbItem = 5;

		public const int LeftArrowButton = 6;

		public const int RightArrowButton = 7;

		public const int ReminderText = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabListAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeRootView advanceNoticeRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int count = advanceNoticeRootView.ViewModel.TabList.Count;
					List<CommonTabItemData> array = advanceNoticeRootView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = advanceNoticeRootView.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabListAsync_003Ed__11>(ref val2, ref this);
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
				int num2 = -1;
				for (int i = 0; i < advanceNoticeRootView.ViewModel.TabList.Count; i++)
				{
					if (advanceNoticeRootView.ViewModel.TabList[i] == advanceNoticeRootView.ViewModel.DefaultSelectedTabId)
					{
						num2 = i;
						break;
					}
				}
				if (num2 == -1)
				{
					num2 = 0;
				}
				advanceNoticeRootView.TabComponent.SelectToggleByIndex(num2, bIgnored: true);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeRootView advanceNoticeRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					advanceNoticeRootView.ViewModel = advanceNoticeRootView.OpenParam as AdvanceNoticeViewModel;
					advanceNoticeRootView.ViewModel.OnSwitchSubTabDelegate = advanceNoticeRootView.OnSwitchSubTab;
					advanceNoticeRootView.InitTabComponent();
					advanceNoticeRootView.AdvanceNoticeSwitchComponent = new AdvanceNoticeSwitchComponent();
					advanceNoticeRootView.AdvanceNoticeSwitchComponent.Initialize(advanceNoticeRootView.GetButton(6), advanceNoticeRootView.GetButton(7), advanceNoticeRootView.GetScrollViewWithScrollbar(4), advanceNoticeRootView.GetItem(5));
					UniTask val = advanceNoticeRootView.InitTabListAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				UUIScrollViewWithScrollbarComponent? scrollView = advanceNoticeRootView.TabComponent.GetScrollView();
				((UUIScrollViewComponent)scrollView).OnScrollValueChange.Bind((Action<FVector2D>)advanceNoticeRootView.OnTabScrollValueChange);
				((ULGUIBehaviour)scrollView).OnLateUpdate.Bind((Action<float>)advanceNoticeRootView.OnTabScrollLateUpdate);
				int activityId = advanceNoticeRootView.ViewModel?.ActivityId ?? 0;
				AdvertisingPageInfo advertisingPageInfoByActivityId = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoByActivityId(activityId);
				LguiUtil.Instance.TrySetLocalTextNew(advanceNoticeRootView.GetText(8), "Advertising_VersionText", new _003C_003Ez__ReadOnlySingleElementList<object>(advertisingPageInfoByActivityId.TitleVersion));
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

	protected AdvanceNoticeViewModel? ViewModel;

	protected TabComponentWithCaptionItem<AdvanceNoticeTabItem>? TabComponent;

	protected TabViewComponent<AdvanceNoticeViewModel>? TabViewComponent;

	protected AdvanceNoticeSwitchComponent? AdvanceNoticeSwitchComponent;

	protected bool HasTabScrollFirstLateUpdate;

	public AdvanceNoticeRootView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnLeftArrowButtonClick)),
			(7, new Action(OnRightArrowButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		HideArrow();
		HasTabScrollFirstLateUpdate = false;
		int num = ViewModel.TabIndex;
		if (num == 0 || num == -1)
		{
			num = 0;
		}
		TabComponent.LateScrollToToggleByIndex(num);
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<AdvanceNoticeTabItem> data = new CommonTabComponentData<AdvanceNoticeTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<AdvanceNoticeTabItem>(GetItem(0), data, OnCloseClicked);
		TabComponent.SetHelpButtonShowState(state: false);
		TabViewComponent = new TabViewComponent<AdvanceNoticeViewModel>(GetItem(1));
	}

	[AsyncStateMachine(typeof(_003CInitTabListAsync_003Ed__11))]
	private UniTask InitTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabListAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabListAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AdvanceNoticeTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new AdvanceNoticeTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		AdvanceNoticeTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		int id = ViewModel.TabList[index];
		AdvertisingTabInfo advertisingTabInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingTabInfoById(id);
		EUiTabViewName viewName = AdvanceNoticeDefine.advanceNoticeTabTypeToTabViewName[(EAdvanceNoticeTabType)advertisingTabInfoById.Type];
		ViewModel.UpdateTabDataOnTabChange(index);
		TabViewComponent.ToggleCallBack(ViewModel, viewName, tabItemByIndex);
		AdvanceNoticeSwitchComponent.Refresh(ViewModel);
		ViewModel?.ClickTabLogEvent();
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int id = ViewModel.TabList[index];
		AdvertisingTabInfo advertisingTabInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingTabInfoById(id);
		AdvertisingPageInfo advertisingPageInfoByActivityId = AdvanceNoticeConfig.Instance.GetAdvertisingPageInfoByActivityId(ViewModel.ActivityId);
		string textId = (advertisingPageInfoByActivityId.IsHalfVersion ? "Advertising_Title_Sec" : "Advertising_Title_Fir");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("AdvanceNoticeTitleIcon");
		CommonTabData commonTabData = new CommonTabData(advertisingTabInfoById.TabIcon, new CommonTabTitleData(textId), new CommonTabTitleData(advertisingTabInfoById.TabTitle));
		commonTabData.SetSmallIcon(resourcePath);
		return commonTabData;
	}

	private void OnSwitchSubTab(int subTabIndex)
	{
		if (TabViewComponent.GetTabViewByTabKey(ViewModel.CurrentTabView) is AdvanceNoticeTabViewBase { IsCreateOrCreating: false, IsStarting: false } advanceNoticeTabViewBase)
		{
			advanceNoticeTabViewBase.OnSwitchSubTab(subTabIndex);
		}
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	private void OnLeftArrowButtonClick()
	{
		AdvanceNoticeSwitchComponent.SelectPreviousThumb();
	}

	private void OnRightArrowButtonClick()
	{
		AdvanceNoticeSwitchComponent.SelectNextThumb();
	}

	private void OnTabScrollValueChange(FVector2D _)
	{
		if (HasTabScrollFirstLateUpdate)
		{
			RefreshArrow();
		}
	}

	private void OnTabScrollLateUpdate(float _)
	{
		if (!HasTabScrollFirstLateUpdate)
		{
			RefreshArrow();
			HasTabScrollFirstLateUpdate = true;
		}
	}

	private void RefreshArrow()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		int count = ViewModel.TabList.Count;
		if (TabComponent == null || count <= 0)
		{
			HideArrow();
			return;
		}
		UUIScrollViewWithScrollbarComponent scrollView = TabComponent.GetScrollView();
		UUIItem val = TabComponent.GetTabItemByIndex(0)?.GetRootItem();
		UUIItem val2 = TabComponent.GetTabItemByIndex(count - 1)?.GetRootItem();
		if (val == null || val2 == null)
		{
			HideArrow();
			return;
		}
		EOutOfBoundsType val3 = (EOutOfBoundsType)3;
		EOutOfBoundsType val4 = (EOutOfBoundsType)3;
		scrollView.GetOutOfBottomBoundsType(val, ref val3, ref val4, 0.1f);
		EOutOfBoundsType val5 = (EOutOfBoundsType)3;
		EOutOfBoundsType val6 = (EOutOfBoundsType)3;
		scrollView.GetOutOfBottomBoundsType(val2, ref val5, ref val6, 0.1f);
		GetItem(2).SetUIActive((int)val3 == 1);
		GetItem(3).SetUIActive((int)val5 == 2);
	}

	private void HideArrow()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}
}
