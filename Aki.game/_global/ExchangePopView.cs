using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExchangePopView : UiViewBase
{
	private class EExchangePopViewDefine
	{
		public const int EndTimeIcon = 0;

		public const int EndTimeText = 1;

		public const int ItemAttach = 2;

		public const int CurrencyIcon = 3;

		public const int CurrencyCount = 4;

		public const int DescribeText = 5;

		public const int CancelButton = 6;

		public const int ConfirmButton = 7;

		public const int DateTitleItem = 8;

		public const int NumberSelect = 9;

		public const int LeftTimeText = 10;

		public const int ReSellItem = 11;

		public const int ReSellText = 12;

		public const int ItemPanel = 13;

		public const int DownItemText = 14;

		public const int EndTimeItem = 15;

		public const int LeftLimitText = 16;

		public const int ItemCurrentNum = 17;

		public const int TextCurrentNum = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExchangePopView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExchangePopView exchangePopView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					ExchangePopView exchangePopView2 = _003C_003E4__this;
					ExchangePopData exchangePopData = (ExchangePopData)exchangePopView.OpenParam;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync(exchangePopData.ShopItemResource, null, (AActor? actor, string str, ELguiLoadResultType resultType) =>
					{
						exchangePopView2.ShowItem = new PayShopItem();
						exchangePopView2.ShowItem.CreateThenShowByActor(actor);
						promise.SetResult(true);
					}, "js_undefined", (EResourceLoadPriority)100);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnCreateAsync_003Ed__14>(ref val, ref this);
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
	private struct _003CRefreshCurrency_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExchangePopView _003C_003E4__this;

		private CommonPopViewBase _003CpopItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExchangePopView exchangePopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> list = new List<int> { exchangePopView.Goods.GetPriceData().CurrencyId };
					_003CpopItem_003E5__2 = exchangePopView.ChildPopView.PopItem;
					UniTask val = _003CpopItem_003E5__2.SetCurrencyItemList(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__32>(ref val2, ref this);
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
				CommonCurrencyItem commonCurrencyItem = _003CpopItem_003E5__2.GetCurrencyComponent().GetCurrencyItemList()[0];
				commonCurrencyItem.SetBeforeButtonFunction(exchangePopView.BeforeEnterPayShop);
				commonCurrencyItem.SetToPayShopFunction();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpopItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpopItem_003E5__2 = null;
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

	private const string COLOR = "FED12E";

	private PayShopItem? ShowItem;

	protected PayShopGoods? Goods;

	private bool CurrentEndTimeShowState = true;

	private UUIInteractionGroup? BuyInteractionGroup;

	protected TimerHandle? ResellTimerId;

	private int BuyCountMax;

	private NumberSelectComponent? NumberSelect;

	private int BuyCount => NumberSelect.GetSelectNumber();

	public ExchangePopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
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
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(CancelClick));
		num++;
		span2[num] = (7, new Action(ConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		ExchangePopData exchangePopData = (ExchangePopData)OpenParam;
		Goods = exchangePopData.PayShopGoods;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__14))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelClick()
	{
		CloseMe();
	}

	private void ConfirmClick()
	{
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		if (!IsEnoughMoney())
		{
			TableTextArgNew tableTextArgNew = new TableTextArgNew(InventoryConfig.Instance.GetItemConfigData(goodsData.Price.Id).Name);
			ScrollingTipsController.Instance.ShowTipsById("ShopResourceNotEnough", tableTextArgNew);
			return;
		}
		ExchangePopData exchangePopData = (ExchangePopData)OpenParam;
		if ((exchangePopData.CheckIfCanBuy == null || exchangePopData.CheckIfCanBuy()) && !CheckShowSecondConfirm())
		{
			SendBuyRequest();
		}
	}

	private bool CheckShowSecondConfirm()
	{
		if (NeedShowLimitCountConfirm())
		{
			ShowLimitCountConfirmBox();
			return true;
		}
		if (IsResonantChainOptionalGoods())
		{
			ShowResonantChainConfirmBox();
			return true;
		}
		return false;
	}

	private bool NeedShowLimitCountConfirm()
	{
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		if (goodsData == null)
		{
			return false;
		}
		if (goodsData.ConfirmLimitCount <= 0)
		{
			return false;
		}
		return BuyCount >= goodsData.ConfirmLimitCount;
	}

	private void ShowLimitCountConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BuyItemSecondConfirm);
		confirmBoxDataNew.CanClickDuringTimer = false;
		confirmBoxDataNew.FunctionMap[2] = SendBuyRequest;
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(goodsData.Price.Id);
		string text = StringUtils.Format("<texture={0}>", new string[1] { itemConfigData.IconSmall });
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
		int num = BuyCount * goodsData.GetNowPrice();
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId);
		string text2 = StringUtils.Format("<texture={0}>", new string[1] { itemConfigData2.IconSmall });
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(itemConfigData2.Name, (string)null);
		int num2 = BuyCount * goodsData.ItemCount;
		confirmBoxDataNew.SetTextArgs(text + localTextNew, num.ToString(), text2 + localTextNew2, num2.ToString());
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private bool IsResonantChainOptionalGoods()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		if (goodsData == null)
		{
			return false;
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId);
		if (itemConfigData == null || !itemConfigData.Parameters.TryGetValue(2, out var value))
		{
			return false;
		}
		Nullable val = GiftPackageConfig.Instance?.GetGiftPackageConfig(value);
		if (!val.HasValue)
		{
			return false;
		}
		GiftPackage valueOrDefault = val.GetValueOrDefault();
		return (int)valueOrDefault.Type == 6;
	}

	private void ShowResonantChainConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ResonantChainBuyConfirm);
		confirmBoxDataNew.CanClickDuringTimer = false;
		confirmBoxDataNew.FunctionMap[2] = SendBuyRequest;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void SendBuyRequest()
	{
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		PayShopController.Instance.SendRequestPayShopBuy(goodsData.Id, BuyCount);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)CancelClick);
		EventSystem.Instance.Add(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)CancelClick);
		EventSystem.Instance.Remove(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
	}

	private void OnDiscountShopTimerRefresh()
	{
		RefreshView();
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("BugCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		SetPrice();
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SetMaxCanBuyCount();
		UActorComponent componentByClass = ((UActorComponent)GetButton(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		BuyInteractionGroup = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		NumberSelect = new NumberSelectComponent(GetItem(9));
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = BuyCountMax,
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(data);
		NumberSelect.SetMaxBtnShowState(Goods.GetGoodsData().IsBuyMaxButton);
		RefreshNumberSelectComponentButtonState();
		GetItem(13).SetUIActive(true);
	}

	private void RefreshNumberSelectComponentButtonState()
	{
		if (NumberSelect.GetIfLimit())
		{
			NumberSelect.SetAddReduceButtonActive(state: true);
			NumberSelect.SetAddReduceButtonInteractive(state: false);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(10)).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
		RefreshView();
		SetPriceIcon();
		UniTaskExtensions.Forget(RefreshCurrency());
	}

	private void RefreshView()
	{
		UUIItem item = GetItem(2);
		ShowItem.GetOriginalItem().SetUIParent(item, false);
		ShowItem.HideExchangePopViewElement();
		if (Goods.GetGoodsData().HasOnceBuyLimit())
		{
			ShowItem.SetNeedShowOnceBuyLimit(state: true);
		}
		ShowItem.Refresh(Goods, isSelected: false, 0);
		SetEndTime();
		SetInteractionGroup();
		SetNameAndDescribe();
		RefreshReSellText();
		RefreshLeftTimeText();
		RefreshTimeItem();
		RefreshCurrentNum();
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__32))]
	private UniTask RefreshCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BeforeEnterPayShop()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		NumberSelect.Destroy();
		ShowItem.Destroy();
		RemoveResellTimer();
	}

	protected void SetMaxCanBuyCount()
	{
		ExchangePopData exchangePopData = (ExchangePopData)OpenParam;
		if (exchangePopData.GetMaxBuyCount != null)
		{
			BuyCountMax = exchangePopData.GetMaxBuyCount();
			return;
		}
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		int id = goodsData.Price.Id;
		int num = InventoryModel.Instance.GetItemCountByConfigId(id) / goodsData.GetNowPrice();
		if (goodsData.HasBuyLimit())
		{
			BuyCountMax = Math.Min(goodsData.GetRemainingCount(), num);
		}
		else
		{
			BuyCountMax = num;
		}
		if (goodsData.HasOnceBuyLimit())
		{
			BuyCountMax = Math.Min(BuyCountMax, goodsData.OnceBuyLimit);
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId);
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(goodsData.ItemId);
		if (itemConfigData != null && itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem && Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
		{
			BuyCountMax = 1;
		}
		if (Array.IndexOf(itemConfigData.ShowTypes, 30) >= 0)
		{
			int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(goodsData.ItemId);
			int roleLeftResonantCountWithInventoryItem = RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]);
			roleLeftResonantCountWithInventoryItem = ((roleLeftResonantCountWithInventoryItem == 0) ? 1 : roleLeftResonantCountWithInventoryItem);
			BuyCountMax = ((BuyCountMax > roleLeftResonantCountWithInventoryItem) ? roleLeftResonantCountWithInventoryItem : BuyCountMax);
		}
	}

	protected void SetEndTime()
	{
		if (Goods.IsShowTimePreview())
		{
			((UUIItem)GetText(1)).SetUIActive(false);
			GetItem(15).SetUIActive(true);
			CurrentEndTimeShowState = true;
			((UUIItem)GetText(14)).SetUIActive(true);
			PayShopGoodsData goodsData = Goods.GetGoodsData();
			DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(goodsData.BeginTime);
			DateTime dataFromTimeStamp2 = TimeUtil.Instance.GetDataFromTimeStamp(goodsData.EndTime);
			string text = dataFromTimeStamp.ToString("yyyy.MM.dd HH:mm");
			string text2 = ((dataFromTimeStamp2.Year == dataFromTimeStamp.Year) ? dataFromTimeStamp2.ToString("MM.dd HH:mm") : dataFromTimeStamp2.ToString("yyyy.MM.dd HH:mm"));
			string item = StringUtils.Format("{0} ~ {1}", new string[2] { text, text2 });
			LguiUtil.Instance.SetLocalTextNew(GetText(14), "PreviewTimeText", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Goods.GetCountDownData();
		if (countDownData.Item3 == 0.0)
		{
			GetItem(15).SetUIActive(false);
			CurrentEndTimeShowState = false;
			return;
		}
		IPayShowCountDownRemainTime item2 = Goods.GetCountDownData().Item2;
		((UUIItem)GetText(14)).SetUIActive(countDownData.Item1 == EPayCountTimeType.NeverResell);
		if (countDownData.Item1 == EPayCountTimeType.NeverResell)
		{
			GetText(14).ShowTextNew("DownShopItem");
		}
		else if (countDownData.Item1 == EPayCountTimeType.Resell)
		{
			GetText(14).ShowTextNew("ReUpShopItem");
		}
		else if (countDownData.Item1 == EPayCountTimeType.Discount)
		{
			GetText(14).ShowTextNew("DiscountItem");
		}
		if (item2 != null)
		{
			GetItem(15).SetUIActive(true);
			CurrentEndTimeShowState = true;
			UUIText text3 = GetText(1);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			if (item2 is PayShowCountDownRemainTime<string> val)
			{
				text3.SetText(val.Value, true);
				return;
			}
			IRemainTime val2 = (IRemainTime)(object)((item2 is IRemainTime) ? item2 : null);
			if (val2 != null)
			{
				LguiUtil.Instance.SetLocalText(text3, val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
			}
		}
		else
		{
			GetItem(15).SetUIActive(false);
			CurrentEndTimeShowState = false;
		}
	}

	protected void SetInteractionGroup()
	{
		if (Goods.IsLocked() || Goods.IsSoldOut() || !Goods.IfCanBuy() || !Goods.GetPriceData().Enough)
		{
			BuyInteractionGroup.SetInteractable(false);
		}
		else
		{
			BuyInteractionGroup.SetInteractable(true);
		}
	}

	protected void SetPriceIcon()
	{
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		UUITexture texture = GetTexture(3);
		SetItemIcon(texture, goodsData.Price.Id);
		GetText(4).SetText((BuyCount * goodsData.GetNowPrice()).ToString(), true);
	}

	protected void SetPrice()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		UUIText text = GetText(4);
		int num = BuyCount * goodsData.GetNowPrice();
		bool flag = IsEnoughMoney();
		bool flag2 = !flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		text.SetText(num.ToString(), true);
	}

	protected void SetNameAndDescribe()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(goodsData.ItemId);
		string text = "";
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(goodsData.ItemId).Value;
			text = value.Introduction;
		}
		else
		{
			text = InventoryConfig.Instance.GetItemConfigData(goodsData.ItemId).AttributesDescription;
		}
		GetText(5).ShowTextNew(text);
	}

	protected bool IsEnoughMoney()
	{
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfig = Goods.GetGoodsData().GetItemConfig();
		if (itemConfig != null && itemConfig.ShowTypes != null && Array.IndexOf(itemConfig.ShowTypes, 30) >= 0)
		{
			int roleId = RoleModel.Instance.GetResonantItemRoleId(Goods.GetGoodsData().ItemId)[0];
			int roleLeftResonantCountWithInventoryItem = RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(roleId);
			if (BuyCount > roleLeftResonantCountWithInventoryItem)
			{
				return false;
			}
		}
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		int id = goodsData.Price.Id;
		return InventoryModel.Instance.GetItemCountByConfigId(id) >= goodsData.GetNowPrice() * BuyCount;
	}

	private void RefreshTimeItem()
	{
		string buyLimitText = Goods.GetBuyLimitText();
		bool uIActive = CurrentEndTimeShowState || !string.IsNullOrEmpty(buyLimitText);
		GetItem(8).SetUIActive(uIActive);
	}

	private void RefreshLeftTimeText()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		string exchangeViewShopTipsText = Goods.GetExchangeViewShopTipsText();
		UUIText val = null;
		val = ((!CurrentEndTimeShowState) ? GetText(16) : GetText(10));
		((UUIItem)val).SetUIActive(exchangeViewShopTipsText != "");
		val.SetText(exchangeViewShopTipsText, true);
		if (val != null)
		{
			((UUIItem)val).SetColor(FColor.FromHex("FED12E"));
		}
	}

	private void RefreshCurrentNum()
	{
		PayShopGoodsData goodsData = Goods.GetGoodsData();
		if (goodsData.IsShowHaveNum)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(goodsData.ItemId);
			GetItem(17).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(18), "CurrentHoldText", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCountByConfigId));
		}
		else
		{
			GetItem(17).SetUIActive(false);
		}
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
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		RemoveResellTimer();
		string exchangePopViewResellText = Goods.GetExchangePopViewResellText();
		if (Goods.GetIfNeedExtraLimitText())
		{
			string extraLimitText = Goods.GetExtraLimitText();
			if (!string.IsNullOrEmpty(extraLimitText))
			{
				GetItem(11).SetUIActive(true);
				PayShopGoodsData goodsData = Goods.GetGoodsData();
				if (goodsData != null && goodsData.ShowBuyCondition)
				{
					string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(extraLimitText);
					string text = StringUtils.Format("{0} (<color=#ffeba2>{1}</color>/{2})", new string[3]
					{
						configTextByKey,
						goodsData.BuyConditionCurrent.ToString(),
						goodsData.BuyConditionTarget.ToString()
					});
					GetText(12).SetText(text, true);
				}
				else
				{
					GetText(12).ShowTextNew(extraLimitText);
				}
			}
			return;
		}
		if (!Goods.GetPriceData().Enough)
		{
			GetItem(11).SetUIActive(true);
			if (!string.IsNullOrEmpty(exchangePopViewResellText))
			{
				GetText(12).ShowTextNew(exchangePopViewResellText);
				return;
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(Goods.GetPriceData().CurrencyId).Name, (string)null);
			LguiUtil.Instance.SetLocalText(GetText(12), "CurrencyNotEnough", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Goods.GetCountDownData();
		if (countDownData.Item1 != EPayCountTimeType.Resell && !Goods.GetPriceData().Enough)
		{
			GetItem(11).SetUIActive(true);
			ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(Goods.GetPriceData().CurrencyId).Value;
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			LguiUtil.Instance.SetLocalText(GetText(12), "CurrencyNotEnough", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew2));
			return;
		}
		if (countDownData.Item2 == null)
		{
			GetItem(11).SetUIActive(false);
			((UUIItem)GetText(12)).SetUIActive(false);
			return;
		}
		if (!string.IsNullOrEmpty(exchangePopViewResellText))
		{
			GetItem(11).SetUIActive(true);
			GetText(12).ShowTextNew(exchangePopViewResellText);
		}
		else
		{
			GetItem(11).SetUIActive(false);
		}
		if (countDownData.Item3 > 0.0)
		{
			ResellTimerId = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RefreshReSellText();
			}), (float)countDownData.Item3 * 1000f, (Stat)null, (string)null, false, 1f);
		}
	}
}
