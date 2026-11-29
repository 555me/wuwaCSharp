using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int BtnRefresh = 1;

		public const int ScrollView = 2;

		public const int TextRefresh = 3;

		public const int TextureRefreshIcon = 4;

		public const int TextRefreshCost = 5;

		public const int TextItemDetailName = 6;

		public const int ItemPurchase = 7;

		public const int ItemBtnPurchase = 8;

		public const int ItemUnavailable = 9;

		public const int TextItemDetailDesc = 10;

		public const int ItemPrice = 11;

		public const int TextPriceLabel = 12;

		public const int TextureCostIcon = 13;

		public const int TextPrice = 14;

		public const int TextOriginalPrice = 15;

		public const int ItemNumSlider = 16;

		public const int TextUnavailable = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseShopView _003C_003E4__this;

		private int _003CgoldId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseShopView CS_0024_003C_003E8__locals33 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem toggleRootItem;
				UUIItem costContent;
				switch (num)
				{
				default:
				{
					TrapDefenseModel.Instance.ViewModelShop.AddOnSelectGoodsDelegate(CS_0024_003C_003E8__locals33.OnSelectGoods);
					CS_0024_003C_003E8__locals33.OriginalCostTextColor = ((UUIItem)CS_0024_003C_003E8__locals33.GetText(14)).GetColor();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals33.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals33.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals33.CloseMe();
					});
					list.Add(CS_0024_003C_003E8__locals33.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals33.GetItem(0)).GetOwner()));
					int battleGoldToItemId = TrapDefenseConfig.Instance.GetBattleGoldToItemId();
					list.Add(CS_0024_003C_003E8__locals33.SetItemIconAsync(CS_0024_003C_003E8__locals33.GetTexture(4), battleGoldToItemId));
					list.Add(CS_0024_003C_003E8__locals33.SetItemIconAsync(CS_0024_003C_003E8__locals33.GetTexture(13), battleGoldToItemId));
					CS_0024_003C_003E8__locals33.NumberSelectComponent = new NumberSelectComponent(CS_0024_003C_003E8__locals33.GetItem(16));
					list.Add(UniTask.CompletedTask);
					CS_0024_003C_003E8__locals33.PurchaseButton = new ButtonItem();
					CS_0024_003C_003E8__locals33.PurchaseButton.SetFunction(CS_0024_003C_003E8__locals33.OnPurchaseButtonClick);
					list.Add(CS_0024_003C_003E8__locals33.PurchaseButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals33.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals33.PurchaseButton.TrySetLocalTextNew(ETrapDefenseTextKey.Purchase.ToString());
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01ac;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d3;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_023b:
					val.GetResult();
					CS_0024_003C_003E8__locals33.CostItem.ShowWithoutText(_003CgoldId_003E5__2);
					CS_0024_003C_003E8__locals33.CheckBuffItem = new TrapDefenseShopCheckBuffItem();
					toggleRootItem = CS_0024_003C_003E8__locals33.Caption.GetToggleRootItem();
					val2 = CS_0024_003C_003E8__locals33.CheckBuffItem.CreateThenShowByResourceIdAsync("UiItem_Cost", toggleRootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_02d3;
					IL_01ac:
					val.GetResult();
					_003CgoldId_003E5__2 = TrapDefenseConfig.Instance.GetBattleGoldToItemId();
					CS_0024_003C_003E8__locals33.CostItem = new TrapDefenseGoldCostItem();
					costContent = CS_0024_003C_003E8__locals33.Caption.GetCostContent();
					val2 = CS_0024_003C_003E8__locals33.CostItem.Init(costContent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_023b;
					IL_02d3:
					val.GetResult();
					CS_0024_003C_003E8__locals33.ScrollView = new GenericScrollViewNew<TrapDefenseShopGoodsContainerItem, TrapDefenseShopGoodsListData>(CS_0024_003C_003E8__locals33.GetScrollViewWithScrollbar(2), () => new TrapDefenseShopGoodsContainerItem());
					val2 = CS_0024_003C_003E8__locals33.RefreshGoodsPanel();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				if (CS_0024_003C_003E8__locals33.DefaultGoods != null)
				{
					CS_0024_003C_003E8__locals33.RefreshGoodsDetail(CS_0024_003C_003E8__locals33.DefaultGoods);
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
	private struct _003CRefreshGoodsPanel_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseShopView _003C_003E4__this;

		private TrapDefenseShopGoodsListData _003CitemList_003E5__2;

		private TrapDefenseShopGoodsListData _003CbuffList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseShopView trapDefenseShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CitemList_003E5__2 = new TrapDefenseShopGoodsListData
					{
						Type = ETrapDefenseShopGoodsType.Item,
						GoodsList = new List<ITrapDefenseShopGoods>(TrapDefenseModel.Instance.ShopData.ItemGoodsList)
					};
					_003CbuffList_003E5__3 = new TrapDefenseShopGoodsListData
					{
						Type = ETrapDefenseShopGoodsType.Buff,
						GoodsList = new List<ITrapDefenseShopGoods>(TrapDefenseModel.Instance.ShopData.BuffGoodsList)
					};
					_003CitemList_003E5__2.GoodsList.Sort(TrapDefenseModel.Instance.ShopData.SortGoods);
					_003CbuffList_003E5__3.GoodsList.Sort(TrapDefenseModel.Instance.ShopData.SortGoods);
					List<TrapDefenseShopGoodsListData> list = new List<TrapDefenseShopGoodsListData>();
					if (_003CitemList_003E5__2.GoodsList.Count > 0)
					{
						list.Add(_003CitemList_003E5__2);
					}
					if (_003CbuffList_003E5__3.GoodsList.Count > 0)
					{
						list.Add(_003CbuffList_003E5__3);
					}
					UniTask val = trapDefenseShopView.ScrollView.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGoodsPanel_003Ed__19>(ref val2, ref this);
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
				UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
				ref ITrapDefenseShopGoods? defaultGoods = ref trapDefenseShopView.DefaultGoods;
				ITrapDefenseShopGoods? trapDefenseShopGoods;
				if (_003CitemList_003E5__2.GoodsList.Count > 0)
				{
					trapDefenseShopGoods = _003CitemList_003E5__2.GoodsList[0];
				}
				else
				{
					trapDefenseShopGoods = ((_003CbuffList_003E5__3.GoodsList.Count > 0) ? _003CbuffList_003E5__3.GoodsList[0] : null);
				}
				defaultGoods = trapDefenseShopGoods;
				int refreshCost = TrapDefenseModel.Instance.ShopData.RefreshCost;
				trapDefenseShopView.GetText(5).SetText(refreshCost.ToString(), true);
				int remainingRefreshCount = TrapDefenseModel.Instance.ShopData.RemainingRefreshCount;
				int totalRefreshCount = TrapDefenseModel.Instance.ShopData.TotalRefreshCount;
				LguiUtil.Instance.SetLocalTextNew(trapDefenseShopView.GetText(3), ETrapDefenseTextKey.ShopGoodsRefresh.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>($"{remainingRefreshCount}/{totalRefreshCount}"));
				((ULGUIBehaviour)trapDefenseShopView.GetButton(1)).GetRootComponent().SetUIActive(TrapDefenseModel.Instance.ShopData.RemainingRefreshCount > 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemList_003E5__2 = null;
				_003CbuffList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemList_003E5__2 = null;
			_003CbuffList_003E5__3 = null;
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

	private NumberSelectComponent? NumberSelectComponent;

	private ButtonItem? PurchaseButton;

	private TrapDefenseGoldCostItem? CostItem;

	private TrapDefenseShopCheckBuffItem? CheckBuffItem;

	private GenericScrollViewNew<TrapDefenseShopGoodsContainerItem, TrapDefenseShopGoodsListData>? ScrollView;

	private ITrapDefenseShopGoods? DefaultGoods;

	private Nullable OriginalCostTextColor;

	private bool NeedRefreshAfterShow;

	public TrapDefenseShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnRefreshButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(10),
			ViewType = ETermExplanationViewType.Side,
			ReportType = ETermExplanationReportType.TrapDefenseBuff,
			AttachDirection = ETermExplanationViewAttachDirection.Left
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnAfterShow()
	{
		if (NeedRefreshAfterShow)
		{
			NeedRefreshAfterShow = false;
			OnShopRefresh();
		}
		else if (DefaultGoods != null && TrapDefenseModel.Instance.ViewModelShop.SelectedGoods == null)
		{
			TrapDefenseModel.Instance.ViewModelShop.SelectGoods(DefaultGoods);
		}
	}

	protected override void OnBeforeHide()
	{
		NeedRefreshAfterShow = true;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseShopRefresh, (Action)OnShopRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseShopRefresh, (Action)OnShopRefresh);
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelShop.RemoveOnSelectGoodsDelegate(OnSelectGoods);
		TrapDefenseModel.Instance.ViewModelShop.OnViewClose();
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(10));
		NeedRefreshAfterShow = false;
	}

	[AsyncStateMachine(typeof(_003CRefreshGoodsPanel_003Ed__19))]
	private UniTask RefreshGoodsPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGoodsPanel_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGoodsPanel_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshGoodsDetail(ITrapDefenseShopGoods goods)
	{
		if (goods == null)
		{
			Log.Instance.Error((ELogModule)175, (ELogAuthor)75, "刷新塔防商店时，商品信息不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), goods.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), goods.Desc, goods.DescArgs ?? Array.Empty<string>());
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = goods.CanPurchaseNum,
			ValueChangeFunction = OnSliderNumberChange
		};
		NumberSelectComponent.Init(data);
		NumberSelectComponent.SetUiActive(goods.CanPurchaseNum > 1);
		GetItem(11).SetUIActive(!goods.Disable);
		PurchaseButton.SetUiActive(!goods.Disable);
		GetItem(9).SetUIActive(goods.Disable);
		if (goods.DisableReason == ETrapDefenseShopGoodsUnavailableReason.InventoryCountReachLimit)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(17), ETrapDefenseTextKey.ShopGoodsInventoryCountReachLimit.ToString());
		}
		else if (goods.DisableReason == ETrapDefenseShopGoodsUnavailableReason.SoldOut)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(17), ETrapDefenseTextKey.ShopGoodsSoldOut.ToString());
		}
	}

	private void OnSelectGoods(ITrapDefenseShopGoods goods)
	{
		RefreshGoodsDetail(goods);
	}

	private void OnSliderNumberChange(int value)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ITrapDefenseShopGoods trapDefenseShopGoods = TrapDefenseModel.Instance.ViewModelShop.SelectedGoods ?? DefaultGoods;
		if (trapDefenseShopGoods != null)
		{
			bool flag = TrapDefenseModel.Instance.BattleData.GetGoldNum() >= trapDefenseShopGoods.CurrentPrice * value;
			GetText(14).SetText((trapDefenseShopGoods.CurrentPrice * value).ToString(), true);
			((UUIItem)GetText(14)).SetColor(flag ? OriginalCostTextColor.Value : FColor.FromHex("9D2437FF"));
			((UUIItem)GetText(15)).SetUIActive(trapDefenseShopGoods.OriginalPrice != trapDefenseShopGoods.CurrentPrice);
			GetText(15).SetText($"<s>{trapDefenseShopGoods.OriginalPrice.GetValueOrDefault() * value}</s>", true);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), ETrapDefenseTextKey.ShopPurchaseNum.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(value));
		}
	}

	private void OnPurchaseButtonClick(int _)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ITrapDefenseShopGoods selectedGoods = TrapDefenseModel.Instance.ViewModelShop.SelectedGoods;
		if (selectedGoods == null)
		{
			return;
		}
		int selectNumber = NumberSelectComponent.GetSelectNumber();
		if (selectNumber > 0)
		{
			if (TrapDefenseModel.Instance.BattleData.GetGoldNum() < selectedGoods.CurrentPrice * selectNumber)
			{
				GenericPromptController.Instance.ShowPromptByCode("TrapDefenseNotEnoughGold");
			}
			else
			{
				TrapDefenseController.Instance.RequestTrapDefenseShopPurchase(selectedGoods.Id, selectedGoods.Type, selectNumber);
			}
		}
	}

	private void OnRefreshButtonClick()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		long goldNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
		int refreshCost = TrapDefenseModel.Instance.ShopData.RefreshCost;
		if (goldNum < refreshCost)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.TrapDefenseShopNoCost.ToString());
		}
		else
		{
			TrapDefenseController.Instance.RequestTrapDefenseShopRefresh();
		}
	}

	private void OnShopRefresh()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshGoodsPanel());
		ITrapDefenseShopGoods selectedGoods = TrapDefenseModel.Instance.ViewModelShop.SelectedGoods;
		TrapDefenseShopData shopData = TrapDefenseModel.Instance.ShopData;
		bool flag = shopData.ItemGoodsMap.ContainsKey(selectedGoods.Id) || shopData.BuffGoodsMap.ContainsKey(selectedGoods.Id);
		TrapDefenseModel.Instance.ViewModelShop.SelectGoods(flag ? selectedGoods : DefaultGoods);
		CostItem.UpdateGoldCostNum();
	}
}
