using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeShopView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		Caption,
		ShopScroller,
		ShopItem,
		TabScroller,
		TabItem,
		EmptyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeShopView _003C_003E4__this;

		private UniTask _003CcreateTask_003E5__2;

		private Awaiter<PayShopUpdateResponse?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeShopView roverlikeShopView = _003C_003E4__this;
			try
			{
				Awaiter<PayShopUpdateResponse> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
				{
					roverlikeShopView.ShopId = roverlikeShopView.GetShopId();
					CommonTabComponentData<ActivityRegressTabItemPanel> data = new CommonTabComponentData<ActivityRegressTabItemPanel>(roverlikeShopView.ProxyCreateCategoryItem, roverlikeShopView.OnCategorySelected, roverlikeShopView.GetCategoryCommonData);
					UUIItem item = roverlikeShopView.GetItem(0);
					roverlikeShopView.CategoryPanel = new TabComponentWithCaptionItem<ActivityRegressTabItemPanel>(item, data, roverlikeShopView.OnClickClose, bAsync: true);
					AActor owner = ((UActorComponent)item).GetOwner();
					UUIItem item2 = roverlikeShopView.GetItem(4);
					UUIHorizontalLayout? horizontalLayout = roverlikeShopView.GetHorizontalLayout(3);
					Func<RoverlikeShopSubTabItem> gridProxyCreateFunction = roverlikeShopView.CreateSubTabItem;
					AActor owner2 = ((UActorComponent)item2).GetOwner();
					roverlikeShopView.SubTabScroll = new GenericLayout<RoverlikeShopSubTabItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					item2.SetUIActive(false);
					UUIItem item3 = roverlikeShopView.GetItem(2);
					UUILoopScrollViewComponent? loopScrollViewComponent = roverlikeShopView.GetLoopScrollViewComponent(1);
					AActor owner3 = ((UActorComponent)item3).GetOwner();
					roverlikeShopView.GoodsScroll = new LoopScrollView<ActivityShopGridItem, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null), roverlikeShopView.InitGoodsItem);
					_003CcreateTask_003E5__2 = roverlikeShopView.CategoryPanel.CreateThenShowByActorAsync(owner);
					if (roverlikeShopView.ShopId > 0)
					{
						val2 = PayShopController.Instance.SendRequestPayShopUpdateAsync((PayShopDefine.EPayShopTabType)roverlikeShopView.ShopId, isSwitch: false).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PayShopUpdateResponse>, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
							return;
						}
						goto IL_0175;
					}
					goto IL_017d;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d4;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017d:
					val = _003CcreateTask_003E5__2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01d4;
					IL_01d4:
					val.GetResult();
					roverlikeShopView.CategoryPanel.SetTabRootActive(active: true);
					val3 = roverlikeShopView.RefreshCurrency();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_0175:
					val2.GetResult();
					goto IL_017d;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcreateTask_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcreateTask_003E5__2 = default;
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
	private struct _003CRefreshCategoryTabs_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeShopView roverlikeShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeShopView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RoverlikeShopView);
					List<CommonTabItemData> array = roverlikeShopView.CategoryPanel.CreateTabItemDataByLength(roverlikeShopView.TabDataList.Count);
					UniTask val = roverlikeShopView.CategoryPanel.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCategoryTabs_003Ed__14>(ref val2, ref this);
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
				if (roverlikeShopView.TabDataList.Count > 0)
				{
					roverlikeShopView.CategoryPanel.SelectToggleByIndex(0, bIgnored: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrency_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeShopView roverlikeShopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (roverlikeShopView.ShopId > 0 && roverlikeShopView.CategoryPanel != null)
				{
					List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney((PayShopDefine.EPayShopTabType)roverlikeShopView.ShopId);
					UniTask val2 = roverlikeShopView.CategoryPanel.SetCurrencyItemList(payShopInfoMoney);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				goto end_IL_000e;
				IL_0099:
				val.GetResult();
				List<CommonCurrencyItem> currencyItemList = roverlikeShopView.CategoryPanel.GetCurrencyItemList();
				if (currencyItemList != null)
				{
					List<CommonCurrencyItem>.Enumerator enumerator = currencyItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							CommonCurrencyItem current = enumerator.Current;
							current.RefreshAddButtonActive();
							current.SetToPayShopFunction();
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

	private int ShopId;

	private TabComponentWithCaptionItem<ActivityRegressTabItemPanel>? CategoryPanel;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private GenericLayout<RoverlikeShopSubTabItem, int>? SubTabScroll;

	private int CurrentSubTabId;

	private LoopScrollView<ActivityShopGridItem, IPayShopUnionData>? GoodsScroll;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshCategoryTabs());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
	}

	protected override void OnBeforeDestroy()
	{
		if (CategoryPanel != null)
		{
			CategoryPanel.Destroy();
			CategoryPanel = null;
		}
		if (SubTabScroll != null)
		{
			SubTabScroll.ClearChildren();
			SubTabScroll = null;
		}
		if (GoodsScroll != null)
		{
			GoodsScroll.ClearGridProxies();
			GoodsScroll = null;
		}
		TabDataList = new List<UiDynamicTab>();
	}

	[AsyncStateMachine(typeof(_003CRefreshCategoryTabs_003Ed__14))]
	private UniTask RefreshCategoryTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCategoryTabs_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCategoryTabs_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityRegressTabItemPanel ProxyCreateCategoryItem(UUIItem? uiItem, int? index)
	{
		return new ActivityRegressTabItemPanel();
	}

	private CommonTabData? GetCategoryCommonData(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= TabDataList.Count)
		{
			return null;
		}
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void OnCategorySelected(int index)
	{
		RefreshSubTabs();
	}

	private void RefreshSubTabs()
	{
		List<int> subTabIdList = GetSubTabIdList();
		CurrentSubTabId = ((subTabIdList.Count > 0) ? subTabIdList[0] : 0);
		SubTabScroll.RefreshByData(subTabIdList);
		if (CurrentSubTabId != 0)
		{
			SubTabScroll.GetLayoutItemByKey(CurrentSubTabId)?.SetToggleState(bSelected: true);
		}
		RefreshGoods();
	}

	private RoverlikeShopSubTabItem CreateSubTabItem()
	{
		RoverlikeShopSubTabItem roverlikeShopSubTabItem = new RoverlikeShopSubTabItem();
		roverlikeShopSubTabItem.SetShopId(ShopId);
		roverlikeShopSubTabItem.SetOnToggle(OnSubTabToggle);
		return roverlikeShopSubTabItem;
	}

	private void OnSubTabToggle(int subTabId)
	{
		if (CurrentSubTabId != 0 && CurrentSubTabId != subTabId)
		{
			SubTabScroll.GetLayoutItemByKey(CurrentSubTabId)?.SetToggleState(bSelected: false);
		}
		CurrentSubTabId = subTabId;
		RefreshGoods();
	}

	private void RefreshGoods()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (ShopId <= 0 || CurrentSubTabId <= 0)
		{
			GoodsScroll?.ClearGridProxies();
			SetEmptyActive(isEmpty: true);
			return;
		}
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)ShopId, CurrentSubTabId);
		GoodsScroll.ClearGridProxies();
		UniTaskExtensions.Forget(GoodsScroll.RefreshByDataAsync(payShopTabData, keepContentPosition: false, playGridAnim: true));
		SetEmptyActive(payShopTabData.Count <= 0);
	}

	private void SetEmptyActive(bool isEmpty)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isEmpty);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__23))]
	private UniTask RefreshCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityShopGridItem InitGoodsItem()
	{
		return new ActivityShopGridItem();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RefreshGoods();
		UniTaskExtensions.Forget(RefreshCurrency());
	}

	private void OnRefreshPayShop(int shopId, bool isSwitch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RefreshGoods();
		UniTaskExtensions.Forget(RefreshCurrency());
	}

	private int GetShopId()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeActivityData? roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		int? num;
		if (roverlikeActivityData == null)
		{
			num = null;
		}
		else
		{
			Nullable paramConfig = roverlikeActivityData.GetParamConfig();
			if (!paramConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
				num = valueOrDefault.ShopId;
			}
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	private List<int> GetSubTabIdList()
	{
		if (ShopId <= 0)
		{
			return new List<int>();
		}
		return PayShopModel.Instance.GetPayShopTabIdList((PayShopDefine.EPayShopTabType)ShopId);
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
