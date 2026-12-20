using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GiftPackageDetailsView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EGiftPackageDetailsViewDefine
	{
		public const int GiftItem = 0;

		public const int GiftDetailItem = 1;

		public const int EndTimeItem = 2;

		public const int EndTimeText = 3;

		public const int CancelButton = 4;

		public const int ConfirmButton = 5;

		public const int InteractionGroup = 6;

		public const int ReSellItem = 7;

		public const int ReSellText = 8;

		public const int CloudGameTip = 9;

		public const int ItemCouponTip = 10;

		public const int TextCouponDiscount = 11;

		public const int TextureCouponIcon = 12;

		public const int DisclaimerPanel = 13;

		public const int DisclaimerText = 14;

		public const int ItemTotalTopUpTips = 15;

		public const int TextTotalTopUpTips = 16;

		public const int TextureTotalTopUpIcon = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiftPackageDetailsView _003C_003E4__this;

		public PayShopGoods data;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					GiftPackageDetailsView giftPackageDetailsView = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					IGiftItemRegistryEntry entry = null;
					for (int i = 0; i < GiftItemRegistry.Length; i++)
					{
						if (GiftItemRegistry[i].Check(data))
						{
							entry = GiftItemRegistry[i];
							break;
						}
					}
					if (entry != null)
					{
						LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync(entry.Resource, null, (AActor? actor, string str, ELguiLoadResultType resultType) =>
						{
							//IL_0027: Unknown result type (might be due to invalid IL or missing references)
							//IL_004b: Unknown result type (might be due to invalid IL or missing references)
							giftPackageDetailsView.SkinItem = entry.Create();
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(giftPackageDetailsView.SkinItem.CreateByActorAsync(actor), (Action)(() =>
							{
								promise.SetResult(true);
							})));
						}, "js_undefined", (EResourceLoadPriority)100);
					}
					else
					{
						LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync("UiItem_ShopItem", null, (AActor? actor, string str, ELguiLoadResultType resultType) =>
						{
							//IL_001c: Unknown result type (might be due to invalid IL or missing references)
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							giftPackageDetailsView.PayShopItem = new PayShopItem();
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(giftPackageDetailsView.PayShopItem.CreateByActorAsync(actor), (Action)(() =>
							{
								promise.SetResult(true);
							})));
						}, "js_undefined", (EResourceLoadPriority)100);
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitItem_003Ed__18>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiftPackageDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiftPackageDetailsView giftPackageDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = giftPackageDetailsView.InitItem(giftPackageDetailsView.Goods);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CRefreshCurrency_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiftPackageDetailsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiftPackageDetailsView giftPackageDetailsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (!giftPackageDetailsView.Goods.IsDirect() && giftPackageDetailsView.GoodsData.GetNowPrice() != 0)
				{
					if (giftPackageDetailsView.Goods.GetPriceData().CurrencyId > 0)
					{
						List<int> list = new List<int> { giftPackageDetailsView.Goods.GetPriceData().CurrencyId };
						if (giftPackageDetailsView.ChildPopView != null)
						{
							UniTask val2 = giftPackageDetailsView.ChildPopView.PopItem.SetCurrencyItemList(list.ToArray());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_00dd;
						}
					}
					goto IL_00e4;
				}
				goto end_IL_000e;
				IL_00e4:
				List<CommonCurrencyItem> list2 = giftPackageDetailsView.ChildPopView?.PopItem.GetCurrencyComponent().GetCurrencyItemList();
				if (list2 != null)
				{
					List<CommonCurrencyItem>.Enumerator enumerator = list2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							CommonCurrencyItem current = enumerator.Current;
							current.SetBeforeButtonFunction(giftPackageDetailsView.BeforeEnterPayShop);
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
				goto end_IL_000e;
				IL_00dd:
				val.GetResult();
				goto IL_00e4;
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

	[StaticVariableRuleIgnore]
	private static readonly IGiftItemRegistryEntry[] GiftItemRegistry = new IGiftItemRegistryEntry[3]
	{
		new IGiftItemRegistryEntry
		{
			Check = (PayShopGoods data) => data.CheckIfRoleSkinGoods(),
			Resource = "UiItem_ShopSkinItem",
			Create = () => new PayShopSkinItem()
		},
		new IGiftItemRegistryEntry
		{
			Check = (PayShopGoods data) => data.CheckIfFlySkinGoods(),
			Resource = "UiItem_ShopSkinItem",
			Create = () => new PayShopFlySkinItem()
		},
		new IGiftItemRegistryEntry
		{
			Check = (PayShopGoods data) => data.CheckIfOrnamentGoods(),
			Resource = "UiItem_ShopSkinItem",
			Create = () => new PayShopOrnamentItem()
		}
	};

	private PayShopItem? PayShopItem;

	private IGiftDisplayItem? SkinItem;

	protected PayShopGoods? Goods;

	protected PayShopGoodsData? GoodsData;

	protected TimerHandle? ResellTimerId;

	protected ButtonItem? ConfirmBtn;

	private EItemFunctionType ItemType = EItemFunctionType.ManualOpenGift;

	private UiPanelBase? LoadedItem;

	private int? Id;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(CancelClick));
		BtnBindInfo = list2;
	}

	private void CancelClick()
	{
		CloseMe();
	}

	private void ConfirmClick()
	{
		if (GoodsData.PayPackageType == EPayGiftType.CdkGift)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CdkGiftBuyConfirm);
			confirmBoxDataNew.FunctionMap[2] = DoConfirmPurchase;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			DoConfirmPurchase();
		}
	}

	private void DoConfirmPurchase()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (IsEnoughMoney() && GoodsData.IfPayGift())
		{
			PayGiftController.Instance.SdkPay(GoodsData.Id);
			CloseMe();
			return;
		}
		if (IsEnoughMoney() && !GoodsData.IfPayGift())
		{
			PayShopController.Instance.SendRequestPayShopBuy(GoodsData.Id);
			CloseMe();
			return;
		}
		if (GoodsData.Price.Id == 4)
		{
			PayShopController.Instance.OpenPayShopViewToRecharge();
			CloseMe();
			return;
		}
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(GoodsData.Price.Id).Value;
		TableTextArgNew tableTextArgNew = new TableTextArgNew(value.Name);
		ScrollingTipsController.Instance.ShowTipsById("ShopResourceNotEnough", tableTextArgNew);
	}

	protected override void OnBeforeCreate()
	{
		ExchangePopData exchangePopData = (ExchangePopData)OpenParam;
		Goods = exchangePopData.PayShopGoods;
		GoodsData = Goods.GetGoodsData();
		ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(GoodsData.ItemId);
		Id = null;
		foreach (KeyValuePair<int, int> parameter in itemConfigData.Parameters)
		{
			int key = parameter.Key;
			int value = parameter.Value;
			if (!string.IsNullOrEmpty(Enum.GetName(typeof(EItemFunctionType), key)))
			{
				ItemType = (EItemFunctionType)key;
				Id = value;
				break;
			}
		}
		if (!Id.HasValue)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)44, "检查道具ID的参数（Parameters）字段 是否 表示为正确的指向道具id的参数", new ReadOnlySpan<(string, object)>(("道具ID", (object)GoodsData.ItemId)));
		}
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__17))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitItem_003Ed__18))]
	private UniTask InitItem(PayShopGoods data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)CancelClick);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)CancelClick);
	}

	protected override void OnStart()
	{
		if (!Id.HasValue)
		{
			return;
		}
		ConfirmBtn = new ButtonItem(GetItem(5));
		ConfirmBtn.SetFunction((int _) =>
		{
			ConfirmClick();
		});
		UUIItem item = GetItem(1);
		if (ItemType == EItemFunctionType.AutoOpenMonthCard)
		{
			LoadedItem = new GiftPackageMonthlyCardItem(Id.Value, item);
		}
		else if (ItemType == EItemFunctionType.AutoOpenGift || ItemType == EItemFunctionType.ManualOpenGift)
		{
			LoadedItem = new GiftPackageSupplyPackItem(Id.Value, item, Goods);
		}
		PayShopItem? payShopItem = PayShopItem;
		if (payShopItem != null)
		{
			UUIItem? originalItem = payShopItem.GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(GetItem(0), false);
			}
		}
		IGiftDisplayItem? skinItem = SkinItem;
		if (skinItem != null)
		{
			UUIItem? originalItem2 = skinItem.GetOriginalItem();
			if (originalItem2 != null)
			{
				originalItem2.SetUIParent(GetItem(0), false);
			}
		}
		PayShopItem?.SetActive(visibility: true);
		SkinItem?.SetActive(active: true);
	}

	protected override void OnBeforeShow()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		PayShopItem?.HidePackageViewElement();
		RefreshPayShopItemLeftTimeTextShowState();
		PayShopItem?.Refresh(Goods, isSelected: false, 0);
		SkinItem?.Refresh(Goods, isSelected: false, 0);
		SetInteractionGroup();
		RefreshReSellText();
		UniTaskExtensions.Forget(RefreshCurrency());
		RefreshCloudGameTip();
		RefreshItemCouponTip();
		RefreshTotalTopUpTips();
	}

	private void RefreshPayShopItemLeftTimeTextShowState()
	{
		int monthCardShopId = PayShopConfig.Instance.GetMonthCardShopId();
		PayShopGoods? goods = Goods;
		if (goods != null && goods.GetGoodsId() == monthCardShopId)
		{
			PayShopItem?.SetLeftTimeTextShowState(state: true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__24))]
	private UniTask RefreshCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCloudGameTip()
	{
		GetItem(9).SetUIActive(Goods.HasCloudGameInfo() && !Goods.GetIfNeedExtraLimitText());
	}

	private void RefreshItemCouponTip()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(10);
		UUITexture texture = GetTexture(12);
		UUIText text = GetText(11);
		CommonItemData availableCouponItem = Goods.GetAvailableCouponItem();
		if (availableCouponItem == null || Goods.IsDirect() || !Goods.GetPriceData().Enough || Goods.GetIfNeedExtraLimitText())
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		int availableCouponDiscount = Goods.GetAvailableCouponDiscount();
		int currencyId = Goods.GetPriceData().CurrencyId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(currencyId);
		object obj;
		ItemInfo val;
		if (!itemConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = itemConfig.GetValueOrDefault();
			obj = val.IconSmall;
		}
		string text2 = "<texture=" + (string?)obj + ",0.6/>";
		LguiUtil.Instance.SetLocalTextNew(text, "ItemInfo_50020_Tip", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { availableCouponDiscount, text2 }));
		val = availableCouponItem.GetConfig().As<ItemInfo>().Value;
		SetTextureByPath(val.IconSmall, texture);
	}

	private void RefreshTotalTopUpTips()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(15);
		TotalTopUpData totalTopUpData = TotalTopUpController.Instance?.GetSingleActivityData();
		if (totalTopUpData == null)
		{
			item.SetUIActive(false);
			return;
		}
		int num = 0;
		if (totalTopUpData.GoodsScoreMap != null && totalTopUpData.GoodsScoreMap.TryGetValue(GoodsData.Id, out var value))
		{
			num = value;
		}
		if (num <= 0)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		GetText(16).SetText(num.ToString(), true);
		UUITexture texture = GetTexture(17);
		ref Nullable viewConfig = ref totalTopUpData.ViewConfig;
		object obj;
		if (!viewConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			TotalTopUpViewConfig valueOrDefault = viewConfig.GetValueOrDefault();
			obj = valueOrDefault.ScoreIcon;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, texture);
		}
	}

	private void BeforeEnterPayShop()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (LoadedItem != null)
		{
			LoadedItem.Destroy();
		}
		RemoveResellTimer();
	}

	protected void RemoveResellTimer()
	{
		if (ResellTimerId != null)
		{
			TimerSystem.RealTimeInstance.Remove(ResellTimerId);
			ResellTimerId = null;
		}
	}

	private void RefreshReSellText()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		RemoveResellTimer();
		string exchangePopViewResellText = Goods.GetExchangePopViewResellText();
		if (Goods.GetIfNeedExtraLimitText())
		{
			string extraLimitText = Goods.GetExtraLimitText();
			if (!string.IsNullOrEmpty(extraLimitText))
			{
				SetResellItemShowState(state: true);
				GetText(8).ShowTextNew(extraLimitText);
			}
			return;
		}
		if (!Goods.GetPriceData().Enough)
		{
			if (!string.IsNullOrEmpty(exchangePopViewResellText))
			{
				GetText(8).ShowTextNew(exchangePopViewResellText);
				return;
			}
			SetResellItemShowState(state: true);
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(Goods.GetPriceData().CurrencyId);
			if (itemConfigData != null)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(Goods.GetPriceData().CurrencyId);
				int num = Goods.GetPriceData().NowPrice - itemCountByConfigId;
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "CurrencyNotEnoughDetailed", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { localTextNew, num }));
			}
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Goods.GetCountDownData();
		if (countDownData.Item1 != EPayCountTimeType.Resell)
		{
			SetResellItemShowState(state: false);
			((UUIItem)GetText(8)).SetUIActive(false);
			return;
		}
		SetResellItemShowState(state: true);
		if (!string.IsNullOrEmpty(exchangePopViewResellText))
		{
			GetText(8).ShowTextNew(exchangePopViewResellText);
		}
		ResellTimerId = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RefreshReSellText();
		}), (float)countDownData.Item3 * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void SetResellItemShowState(bool state)
	{
		GetItem(7).SetUIActive(state);
		RefreshDisclaimerText(state);
	}

	private void RefreshDisclaimerText(bool resellItemShowState)
	{
		string text = GoodsData?.DisclaimerText;
		bool flag = !string.IsNullOrEmpty(text) && !resellItemShowState;
		GetItem(13).SetUIActive(flag);
		if (flag)
		{
			GetText(14).SetText(text, true);
		}
	}

	protected bool IsEnoughMoney()
	{
		if (GoodsData.IsDirect())
		{
			return true;
		}
		return Goods.GetPriceData().Enough;
	}

	protected void SetInteractionGroup()
	{
		UUIInteractionGroup interactionGroup = GetInteractionGroup(6);
		IPriceData priceData = Goods.GetPriceData();
		bool flag = priceData.CurrencyId != 4 && !priceData.Enough;
		if ((Goods.IsLocked() || Goods.IsSoldOut() || !Goods.IfCanBuy()) | flag)
		{
			interactionGroup.SetInteractable(false);
			return;
		}
		interactionGroup.SetInteractable(true);
		ConfirmBtn?.SetLocalTextNew(priceData.Enough ? "PrefabTextItem_2105804973_Text" : "CurrencyNotEnoughGo");
	}
}
