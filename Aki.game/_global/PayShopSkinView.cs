using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopSkinView : UiTabViewBase, IUiTabViewRefresh
{
	private enum EComponent
	{
		ScrollerItem,
		Scroller,
		GroupScroller,
		TabItem,
		TabPanel,
		TitleTips,
		ScrollerItemRecharge,
		PanelContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateTabs_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopSkinView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopSkinView payShopSkinView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int count = payShopSkinView.TabList.Count;
					UniTask val = payShopSkinView.TabGroup.RefreshTabItemByLengthAsync(count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateTabs_003Ed__18>(ref val2, ref this);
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
				Dictionary<int, PayShopSwitchItem>.Enumerator enumerator = payShopSkinView.TabGroup.GetTabItemMap().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, PayShopSwitchItem> current = enumerator.Current;
						int key = current.Key;
						PayShopSwitchItem value = current.Value;
						value.UpdateView((PayShopDefine.EPayShopTabType)payShopSkinView.CurrentShopId, payShopSkinView.TabList[key]);
						value.BindRedDot(ERedDotName.PayShopTab, payShopSkinView.TabList[key]);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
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

	protected TabComponent<PayShopSwitchItem>? TabGroup;

	protected TabViewComponent<int>? TabViewComponent;

	protected List<int> TabList = new List<int>();

	protected int CurrentSelectTabId;

	private int CurrentShopId;

	private readonly List<PayShopGoods> NeedCheckGoodsList = new List<PayShopGoods>();

	private bool AllowTick;

	private bool IsFirstOpen = true;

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
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		TabGroup = new TabComponent<PayShopSwitchItem>(((ULGUIBehaviour)GetHorizontalLayout(2)).GetRootComponent(), TabItemProxyCreate, ToggleCallBack, GetItem(3));
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(false);
		GetItem(0).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		TabViewComponent = new TabViewComponent<int>(GetItem(7));
		Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:TabView 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	private PayShopSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopSwitchItem();
	}

	private void ToggleCallBack(int gridIndex)
	{
		CurrentSelectTabId = TabList[gridIndex];
		int currentSelectTabId = CurrentSelectTabId;
		EUiTabViewName viewName = PayShopDefine.SkinTabView[(PayShopDefine.ESkinTabType)currentSelectTabId];
		PayShopSwitchItem tabItemByIndex = TabGroup.GetTabItemByIndex(gridIndex);
		TabViewComponent.ToggleCallBack(currentSelectTabId, viewName, tabItemByIndex, CurrentShopId);
		OnClickPayShopTabLogEvent onClickPayShopTabLogEvent = new OnClickPayShopTabLogEvent();
		onClickPayShopTabLogEvent.i_shop_id = CurrentShopId;
		onClickPayShopTabLogEvent.i_tab_id = currentSelectTabId;
		LogReportController.Instance.LogReport(onClickPayShopTabLogEvent);
		TryRefreshRootShopMoney();
	}

	private void TryRefreshRootShopMoney()
	{
		List<int> list = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId((PayShopDefine.EPayShopTabType)CurrentShopId, CurrentSelectTabId)?.MoneyList ?? new List<int>();
		List<int> list2 = ((list.Count > 0) ? list : PayShopModel.Instance.GetPayShopInfoMoney((PayShopDefine.EPayShopTabType)CurrentShopId));
		if (list2.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.TryRefreshRootShopMoney, (IReadOnlyList<int>)list2);
		}
	}

	protected override void OnBeforeShow()
	{
		CurrentShopId = (int)Params;
		((UUIItem)GetText(5)).SetUIActive(false);
		RefreshSkinTabs();
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (fromToggle)
		{
			TabGroup.ResetSelectIndex();
		}
		NeedCheckGoodsList.Clear();
	}

	protected override void OnAfterShow()
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:TabView 界面AfterShow", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected override void OnBeforeHide()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: false);
	}

	[AsyncStateMachine(typeof(_003CUpdateTabs_003Ed__18))]
	private UniTask UpdateTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateTabs_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateTabs_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TabGroup.Destroy();
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}

	public void RefreshView(object? @params)
	{
		RefreshSkinTabs();
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		if (!AllowTick)
		{
			return;
		}
		if (NeedCheckGoodsList.Count <= 0)
		{
			AllowTick = false;
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int count = NeedCheckGoodsList.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods payShopGoods = NeedCheckGoodsList[i];
			if (payShopGoods.NeedUpdate() || payShopGoods.NeedDown())
			{
				if (payShopGoods.IsDirect())
				{
					list.Add(payShopGoods.GetGoodsId());
				}
				else
				{
					list2.Add(payShopGoods.GetGoodsId());
				}
			}
		}
		if (list2.Count > 0 || list.Count > 0)
		{
			AllowTick = false;
			Log.Instance.Info((ELogModule)67, (ELogAuthor)28, "PayShop:Skin 请求刷新商品", new ReadOnlySpan<(string, object)>(("goodsList", (object)list2)));
			if (list2.Count > 0)
			{
				PayShopController.Instance.SendRequestPayShopItemUpdate(list2.ToArray());
			}
			if (list.Count > 0)
			{
				PayGiftController.Instance.SendPayGiftInfoRequest(needRefreshEvent: true);
			}
		}
	}

	private void UpdateGoodsList()
	{
		List<PayShopGoods> payShopGoodsByTabType = PayShopModel.Instance.GetPayShopGoodsByTabType(PayShopDefine.EPayShopTabType.SkinShop, 3);
		payShopGoodsByTabType.AddRange(PayShopModel.Instance.GetPayShopGoodsByTabType(PayShopDefine.EPayShopTabType.SkinShop, 5));
		List<PayShopGoods> list = new List<PayShopGoods>();
		int count = payShopGoodsByTabType.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopGoods payShopGoods = payShopGoodsByTabType[i];
			if (payShopGoods.IsShowInShop() && !list.Contains(payShopGoods) && (payShopGoods.InUpdateTime() || payShopGoods.InUnPermanentSellTime() || payShopGoods.WillSell()))
			{
				list.Add(payShopGoods);
			}
		}
		NeedCheckGoodsList.Clear();
		NeedCheckGoodsList.AddRange(list);
		AllowTick = NeedCheckGoodsList.Count > 0;
	}

	private void RefreshSkinTabs()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		List<int> payShopTableList = PayShopModel.Instance.GetPayShopTableList(6);
		UpdateGoodsList();
		TabList.Clear();
		int count = payShopTableList.Count;
		for (int i = 0; i < count; i++)
		{
			int num = payShopTableList[i];
			if (num != 3 && num != 5)
			{
				TabList.Add(num);
			}
			else if (PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.SkinShop, num).Count > 0)
			{
				TabList.Add(num);
			}
		}
		int openIndex = 0;
		if (ExtraParams != null && IsFirstOpen)
		{
			IsFirstOpen = false;
			int num2 = (int)ExtraParams;
			int count2 = TabList.Count;
			for (int j = 0; j < count2; j++)
			{
				if (TabList[j] == num2)
				{
					openIndex = j;
					break;
				}
			}
		}
		else
		{
			openIndex = TabGroup.TryGetSelectedIndex(openIndex);
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UpdateTabs(), (Action)(() =>
		{
			TabGroup.SelectToggleByIndex(openIndex, bIgnored: true);
			TabViewComponent.SetCurrentTabViewState(bShow: true);
		})));
	}
}
