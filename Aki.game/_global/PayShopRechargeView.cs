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

public class PayShopRechargeView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EDiscountShopComponent
	{
		ScrollerItem,
		Scroller,
		HoriGroupScroller,
		TabItem,
		TabPanel,
		TitleTips,
		ScrollerItemNew,
		PanelItem,
		EmptyItem,
		EmptyText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopRechargeView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<bool[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopRechargeView payShopRechargeView = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0102;
					}
					val2 = PayItemController.Instance.SendPayItemInfoRequestAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val2.GetResult();
				payShopRechargeView.OnShowRequestInfo = result;
				if (PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					val = UniTask.WhenAll<bool>(new UniTask<bool>[1] { PayItemController.Instance.QueryPayItemInfoAsync() }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003COnBeforeShowAsyncImplement_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				goto IL_010a;
				IL_0102:
				val.GetResult();
				goto IL_010a;
				IL_010a:
				payShopRechargeView.OnRefreshPayItemList();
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
	private struct _003COpenThirdPartyMessageBox_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__24>(ref val, ref this);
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

	protected LoopScrollView<PayShopBigItem, IPayShopUnionData>? LoopScrollView;

	protected int CurrentShopId;

	protected int CurTabNum;

	private bool OnShowRequestInfo;

	private TimerHandle? TimerHandle;

	private bool TabShowState;

	private const int TIMEGAP = 1000;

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
			(9, typeof(UUIText))
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.GoodsSoldOut, OnGoodsSoldOut);
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<ESdkDialogResult>(EEventName.SdkPayEnd, OnSdkPayEnd);
		EventSystem.Instance.Remove<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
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
		LoopScrollView = new LoopScrollView<PayShopBigItem, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		GetItem(0).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected UUIItem GetScrollItem()
	{
		return GetItem(6);
	}

	protected PayShopBigItem InitItem()
	{
		PayShopBigItem payShopBigItem = new PayShopBigItem();
		payShopBigItem.SetOnClickRechargeCallback((PayItemData data) =>
		{
			OnClickRechargeItemLogEvent logData = new OnClickRechargeItemLogEvent
			{
				i_id = data.PayItemId,
				i_shop_id = 100
			};
			LogReportController.Instance.LogReport(logData);
		});
		return payShopBigItem;
	}

	protected IPayShopUnionData GetProxyData(int gridIndex)
	{
		return PayShopGoodsList[gridIndex];
	}

	private PayShopSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopSwitchItem();
	}

	private void ToggleCallBack(int tabIndex)
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 点击刷新商品", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)CurrentShopId);
		CurrentSelectTabId = payShopTabIdList[tabIndex];
		RefreshLoopScroll(CurrentSelectTabId);
		OnClickPayShopTabLogEvent onClickPayShopTabLogEvent = new OnClickPayShopTabLogEvent();
		onClickPayShopTabLogEvent.i_shop_id = CurrentShopId;
		onClickPayShopTabLogEvent.i_tab_id = CurrentSelectTabId;
		LogReportController.Instance.LogReport(onClickPayShopTabLogEvent);
	}

	protected void RefreshLoopScroll(int tabId)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		List<PayItemData> dataList = PayItemModel.Instance.GetDataList();
		List<PayItemData> list = new List<PayItemData>();
		int count = dataList.Count;
		for (int i = 0; i < count; i++)
		{
			PayItemData payItemData = dataList[i];
			if (payItemData.GetIfCanShow())
			{
				list.Add(payItemData);
			}
		}
		list.Sort((PayItemData payItem1, PayItemData payItem2) => payItem1.ItemCount - payItem2.ItemCount);
		PayShopGoodsList.Clear();
		int count2 = list.Count;
		for (int num = 0; num < count2; num++)
		{
			PayShopGoodsList.Add(list[num]);
		}
		CheckSdkProductInfoConfirmIfCanShow(list);
		LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(true);
	}

	private bool CheckSdkProductInfoConfirmIfCanShow(List<PayItemData> currentShowData)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (((platformSdk != null) ? new bool?(platformSdk.NeedConfirmSdkProductInfo()) : ((bool?)null)) == true)
		{
			if (currentShowData.Count > 0)
			{
				return true;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CannotFindSdkProduct);
			Action value = () =>
			{
				UiManager.Instance.CloseView(EUiViewName.PayShopRootView);
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			UniTaskExtensions.Forget(OpenThirdPartyMessageBox());
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__24))]
	private UniTask OpenThirdPartyMessageBox()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__25))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GetItem(4).SetUIActive(false);
		TabGroup.SetActive(visibility: false);
		OnClickPayShopTabLogEvent onClickPayShopTabLogEvent = new OnClickPayShopTabLogEvent();
		onClickPayShopTabLogEvent.i_shop_id = CurrentShopId;
		LogReportController.Instance.LogReport(onClickPayShopTabLogEvent);
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		TabShowState = true;
		AfterShowUiTabViewFromToggle();
	}

	protected void AfterShowUiTabViewFromToggle()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.ShowPlayStationStoreIcon(0);
		}
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		RemoveTimer();
		TabShowState = false;
		AfterHideTabViewBase(fromToggle);
	}

	protected void AfterHideTabViewBase(bool fromToggle)
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.HidePlayStationStoreIcon();
		}
	}

	protected override void OnAfterShow()
	{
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
		UpdateTabs(selectIndex);
		AddTimer();
		OnDiscountShopAfterShow();
	}

	protected virtual void OnDiscountShopAfterShow()
	{
		((UUIItem)GetText(5)).SetUIActive(true);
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

	private void OnRefreshTimer()
	{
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

	protected void UpdateTabs(int selectIndex)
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
		};
		TabGroup.RefreshTabItemByLength(length, callBack);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 选择页签", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	public void RefreshView(object? @params)
	{
		if (!(@params is int))
		{
			TryRefreshTabs();
			RefreshLoopScroll(CurrentSelectTabId);
		}
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
	}

	private void OnRefreshPayItemList()
	{
		if (!OnShowRequestInfo)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RefreshChargeView);
			Action value = () =>
			{
				RefreshLoopScroll(CurrentSelectTabId);
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			RefreshLoopScroll(CurrentSelectTabId);
		}
		OnShowRequestInfo = false;
	}

	private void OnSdkPayEnd(ESdkDialogResult _)
	{
		CheckIfNeedShowPlayStationStoreIcon();
	}

	private void CheckIfNeedShowPlayStationStoreIcon()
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
}
