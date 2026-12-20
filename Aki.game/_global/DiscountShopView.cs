using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiscountShopView : UiTabViewBase, IUiTabViewRefresh
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryProductPriceAndRefresh_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiscountShopView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiscountShopView discountShopView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					List<string> list = new List<string>();
					int count = discountShopView.PayShopGoodsList.Count;
					for (int i = 0; i < count; i++)
					{
						IPayShopUnionData payShopUnionData = discountShopView.PayShopGoodsList[i];
						if (payShopUnionData is PayShopGoods payShopGoods)
						{
							if (payShopGoods.IsDirect() && payShopGoods.GetGoodsData().GetProductId() != "")
							{
								list.Add(payShopGoods.GetGoodsData().GetProductId());
							}
						}
						else if (payShopUnionData is PayItemData payItemData)
						{
							list.Add(payItemData.ProductId);
						}
					}
					val = PayItemController.Instance.QueryProductInfoAsync(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductPriceAndRefresh_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0114;
				}
				goto end_IL_000e;
				IL_0114:
				val.GetResult();
				discountShopView.LoopScrollView.RefreshAllGridProxies();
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

	protected TabComponent<PayShopSwitchItem>? TabGroup;

	protected List<IPayShopUnionData> PayShopGoodsList = new List<IPayShopUnionData>();

	protected int CurrentSelectTabId;

	protected LoopScrollView<GridProxyAbstract<IPayShopUnionData>, IPayShopUnionData>? LoopScrollView;

	protected int CurrentShopId;

	protected int CurTabNum;

	private TimerHandle? TimerHandle;

	private bool TabShowState;

	private const int TIMEGAP = 1000;

	private bool NeedCheckTabChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIScrollViewWithScrollbarComponent))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (CurrentShopId == (int)shopId && CurrentSelectTabId == tabId)
		{
			TryRefreshTabs();
			LoopScrollView.RefreshAllGridProxies();
		}
	}

	private void OnGoodsSoldOut(int goodsId)
	{
		RefreshLoopScroll(CurrentSelectTabId);
	}

	protected override void OnStart()
	{
		TabGroup = new TabComponent<PayShopSwitchItem>(((ULGUIBehaviour)GetHorizontalLayout(2)).GetRootComponent(), TabItemProxyCreate, ToggleCallBack, GetItem(3));
		UUIItem scrollItem = GetScrollItem();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)scrollItem).GetOwner();
		LoopScrollView = new LoopScrollView<GridProxyAbstract<IPayShopUnionData>, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		GetItem(0).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected virtual UUIItem GetScrollItem()
	{
		return GetItem(0);
	}

	protected virtual GridProxyAbstract<IPayShopUnionData> InitItem()
	{
		return new PayShopItem();
	}

	private PayShopSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopSwitchItem();
	}

	private void ToggleCallBack(int tabIndex)
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 点击刷新商品", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		if (tabIndex >= 0 && tabIndex < payShopTabIdList.Count)
		{
			CurrentSelectTabId = payShopTabIdList[tabIndex];
			RefreshLoopScroll(CurrentSelectTabId);
			RefreshTipsText();
			OnClickPayShopTabLogEvent onClickPayShopTabLogEvent = new OnClickPayShopTabLogEvent();
			onClickPayShopTabLogEvent.i_shop_id = CurrentShopId;
			onClickPayShopTabLogEvent.i_tab_id = CurrentSelectTabId;
			LogReportController.Instance.LogReport(onClickPayShopTabLogEvent);
			TryRefreshRootShopMoney();
		}
	}

	private void TryRefreshRootShopMoney()
	{
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId((PayShopDefine.EPayShopTabType)CurrentShopId, CurrentSelectTabId);
		if (payShopTabDataByPayShopIdAndTabId != null)
		{
			List<int> moneyList = payShopTabDataByPayShopIdAndTabId.MoneyList;
			if (moneyList.Count > 0)
			{
				EventSystem.Instance.Emit(EEventName.TryRefreshRootShopMoney, (IReadOnlyList<int>)moneyList);
			}
		}
	}

	private void RefreshTipsText()
	{
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId((PayShopDefine.EPayShopTabType)CurrentShopId, CurrentSelectTabId);
		if (CurrentShopId == 4 && payShopTabDataByPayShopIdAndTabId != null && payShopTabDataByPayShopIdAndTabId.BeginTime > 0 && payShopTabDataByPayShopIdAndTabId.EndTime > 0)
		{
			double num = (double)payShopTabDataByPayShopIdAndTabId.EndTime - TimeUtil.Instance.GetServerTime();
			if (num <= 0.0)
			{
				num = 0.0;
			}
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat9(num);
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "ExchangeEntryLeftTimeText", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "ExchangeEntryTipsText");
		}
		((UUIItem)GetText(10)).SetUIActive(CurrentShopId == 4);
	}

	protected virtual void RefreshLoopScroll(int tabId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoodsList = new List<IPayShopUnionData>(PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)CurrentShopId, tabId));
		LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(PayShopGoodsList.Count > 0);
		GetItem(8).SetUIActive(PayShopGoodsList.Count <= 0);
		CheckIfNeedShowPlayStationStoreIcon();
	}

	private void OnSdkPayEnd(ESdkDialogResult _)
	{
		CheckIfNeedShowPlayStationStoreIcon();
	}

	protected void CheckIfNeedShowPlayStationStoreIcon()
	{
		if (!TabShowState)
		{
			return;
		}
		bool flag = false;
		int count = PayShopGoodsList.Count;
		for (int i = 0; i < count; i++)
		{
			flag = !(PayShopGoodsList[i] is PayShopGoods payShopGoods) || payShopGoods.IsDirect();
			if (flag)
			{
				break;
			}
		}
		if (flag)
		{
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.ShowPlayStationStoreIcon(0);
			}
		}
		else
		{
			PlatformSdkNew platformSdk2 = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk2 != null)
			{
				platformSdk2.HidePlayStationStoreIcon();
			}
		}
	}

	protected IPayShopUnionData GetProxyData(int gridIndex)
	{
		return PayShopGoodsList[gridIndex];
	}

	protected override void OnAfterShow()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		CurrentShopId = (int)Params;
		int selectIndex = 0;
		if (ExtraParams != null)
		{
			int switchId = (int)ExtraParams;
			List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
			selectIndex = payShopTabIdList.FindIndex((int tabId) => tabId == switchId);
			selectIndex = MathUtils.Instance.Clamp(selectIndex, 0, payShopTabIdList.Count - 1);
		}
		((UUIItem)GetText(5)).SetUIActive(false);
		UpdateTabs(selectIndex, bScrollTo: true);
		AddTimer();
		OnDiscountShopAfterShow();
		UniTaskExtensions.Forget(QueryProductPriceAndRefresh());
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 界面AfterShow", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected virtual void OnDiscountShopAfterShow()
	{
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnRefreshTimer();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void CheckTabChange()
	{
		if (NeedCheckTabChange)
		{
			bool flag = false;
			if (PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId).Count != CurTabNum)
			{
				flag = true;
			}
			if (flag)
			{
				NeedCheckTabChange = false;
				EventSystem.Instance.Emit(EEventName.RefreshPayShop, CurrentShopId, p2: true);
			}
		}
	}

	private void OnRefreshTimer()
	{
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		foreach (KeyValuePair<int, PayShopSwitchItem> item in TabGroup.GetTabItemMap())
		{
			if (item.Key >= 0 && item.Key < payShopTabIdList.Count)
			{
				item.Value.RefreshCountDown((PayShopDefine.EPayShopTabType)CurrentShopId, payShopTabIdList[item.Key]);
			}
		}
		RefreshTipsText();
		CheckTabChange();
		EventSystem.Instance.Emit(EEventName.DiscountShopTimerRefresh);
	}

	protected void TryRefreshTabs()
	{
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		if (CurTabNum != payShopTabIdList.Count)
		{
			int num = payShopTabIdList.FindIndex((int tabId) => tabId == CurrentSelectTabId);
			UpdateTabs((num != -1) ? num : 0);
		}
	}

	protected virtual void UpdateTabs(int selectIndex, bool bScrollTo = false)
	{
		List<int> tabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ViewName", GetViewName());
		buffer[1] = ("Data", tabIdList);
		instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 页签数据", (ReadOnlySpan<(string, object)>)buffer);
		int length = (CurTabNum = tabIdList.Count);
		TabGroup.ResetLastSelectTab();
		Action callBack = () =>
		{
			foreach (KeyValuePair<int, PayShopSwitchItem> item in TabGroup.GetTabItemMap())
			{
				int key = item.Key;
				PayShopSwitchItem value = item.Value;
				value.UpdateView((PayShopDefine.EPayShopTabType)CurrentShopId, tabIdList[key]);
				value.BindRedDot(ERedDotName.PayShopTab, tabIdList[key]);
			}
			TabGroup.SelectToggleByIndex(selectIndex, bIgnored: true);
			if (bScrollTo)
			{
				LateScrollToTab(selectIndex);
			}
		};
		TabGroup.RefreshTabItemByLength(length, callBack);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 选择页签", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
		NeedCheckTabChange = true;
	}

	public void RefreshView(object? @params)
	{
		if (!(@params is int))
		{
			TryRefreshTabs();
			RefreshLoopScroll(CurrentSelectTabId);
		}
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		TabShowState = true;
		AfterShowUiTabViewFromToggle();
	}

	protected virtual void AfterShowUiTabViewFromToggle()
	{
	}

	protected virtual void AfterHideTabViewBase(bool fromToggle)
	{
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		RemoveTimer();
		TabShowState = false;
		AfterHideTabViewBase(fromToggle);
	}

	protected override void OnBeforeDestroy()
	{
		TabGroup.Destroy();
		LoopScrollView.ClearGridProxies();
	}

	[AsyncStateMachine(typeof(_003CQueryProductPriceAndRefresh_003Ed__40))]
	private UniTask QueryProductPriceAndRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductPriceAndRefresh_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductPriceAndRefresh_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LateScrollToTab(int index)
	{
		PayShopSwitchItem tabItem = TabGroup.GetTabItemByIndex(index);
		UUIScrollViewWithScrollbarComponent scrollView = GetScrollViewWithScrollbar(11);
		TTimerAction val2 = default;
		((ULGUIBehaviour)scrollView).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float num) =>
				{
					if (((UnrealObject)scrollView).IsValid())
					{
						scrollView.ScrollTo(tabItem.GetRootItem(), false);
					}
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			((FScriptDelegate)((ULGUIBehaviour)scrollView).OnLateUpdate).Unbind();
		}));
	}
}
