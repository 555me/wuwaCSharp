using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlShop : UiPanelBase
{
	private enum EComponents
	{
		TxtTitle,
		BtnHelp,
		TxtGold,
		PnlAlpha,
		BtnRefresh,
		ItemGoods1,
		ItemGoods2,
		ItemGoods3,
		ItemGoods4,
		ItemGoods5,
		PnlSell,
		TxtSellPrice,
		TxtRefresh,
		TxtGoldDown,
		TxtSell,
		ItemSellPrice,
		PnlSellRaycast
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGoodsItemPanels_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShop _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShop dangoBrawlPnlShop = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlPnlShop.GoodsItemPanels = new List<DangoBrawlPnlShopSlot>();
					EComponents[] array = new EComponents[5]
					{
						EComponents.ItemGoods1,
						EComponents.ItemGoods2,
						EComponents.ItemGoods3,
						EComponents.ItemGoods4,
						EComponents.ItemGoods5
					};
					List<UniTask> list = new List<UniTask>();
					EComponents[] array2 = array;
					foreach (EComponents name in array2)
					{
						DangoBrawlPnlShopSlot dangoBrawlPnlShopSlot = new DangoBrawlPnlShopSlot();
						dangoBrawlPnlShop.GoodsItemPanels.Add(dangoBrawlPnlShopSlot);
						list.Add(dangoBrawlPnlShopSlot.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlPnlShop.GetItem((int)name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGoodsItemPanels_003Ed__28>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShop _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShop dangoBrawlPnlShop = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				if (dangoBrawlPnlShop.OpenParam is ActivityDangoBrawlData actData)
				{
					dangoBrawlPnlShop.ActData = actData;
					UniTask val2 = dangoBrawlPnlShop.CreateGoodsItemPanels();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				val.GetResult();
				dangoBrawlPnlShop.CoinTween = new LguiIntTween();
				dangoBrawlPnlShop.CoinTween.BindUpdateTween(dangoBrawlPnlShop.OnCoinTweenUpdate);
				dangoBrawlPnlShop.RefreshView();
				dangoBrawlPnlShop.BindEvents();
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

	public ActivityDangoBrawlData ActData;

	private List<DangoBrawlPnlShopSlot> GoodsItemPanels = new List<DangoBrawlPnlShopSlot>();

	private DangoBrawlItemTipsBase? ItemTips;

	private float ItemTipsOffsetY;

	private UiSequencePlayer? RootSequencePlayer;

	private LguiIntTween CoinTween;

	private int DisplayedCoin;

	private int TokenSeed;

	private bool CoinHoldPendingFlush;

	private readonly HashSet<int> CoinHoldTokens = new HashSet<int>();

	private long LastRefreshWallMs;

	private static long NowWallMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private UUIItem? PnlSell => GetItem(10);

	private UUIButtonComponent? RefreshBtn => GetButton(4);

	public UUIItem? HitItem => PnlSell;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickHelp));
		num++;
		span2[num] = (4, new Action(OnClickRefresh));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEvents();
		CoinTween?.Destroy();
		CoinTween = null;
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopRefreshed, (Action)OnShopRefreshed);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCoinUpdated, (Action)OnCoinUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopToggleLock, (Delegate)new Action<int>(OnShopToggleLock));
	}

	private void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopRefreshed, (Action)OnShopRefreshed);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopBought, (Delegate)new Action<int, int, int, bool>(OnShopBought));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCoinUpdated, (Action)OnCoinUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopToggleLock, (Delegate)new Action<int>(OnShopToggleLock));
	}

	public void SetRootSequencePlayer(UiSequencePlayer? seqPlayer)
	{
		RootSequencePlayer = seqPlayer;
	}

	[AsyncStateMachine(typeof(_003CCreateGoodsItemPanels_003Ed__28))]
	private UniTask CreateGoodsItemPanels()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGoodsItemPanels_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGoodsItemPanels_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		RefreshText();
		RefreshGoldView();
		RefreshAllSlots();
		RefreshShopRefresh();
	}

	private void RefreshText()
	{
		int shopRound = ActData.GetShopRound();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "DangoBrawlBattleUIText_001", new _003C_003Ez__ReadOnlySingleElementList<object>(shopRound));
	}

	private void RefreshGoldView(bool animate = false)
	{
		int shopCoin = ActData.ShopCoin;
		int num = shopCoin - DisplayedCoin;
		if (animate && num != 0)
		{
			CoinTween?.PlayTween(DisplayedCoin, shopCoin, 0.3f);
		}
		else
		{
			CoinTween?.KillTween();
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(shopCoin.ToString(), true);
			}
		}
		if (num < 0)
		{
			UUIText? text2 = GetText(13);
			if (text2 != null)
			{
				text2.SetText(num.ToString(), true);
			}
			RootSequencePlayer?.PlaySequencePurely("GlodDown");
		}
		DisplayedCoin = shopCoin;
	}

	private void RefreshAllSlots()
	{
		for (int i = 0; i < GoodsItemPanels.Count; i++)
		{
			GoodsItemPanels[i].BindShopSlot(i, ActData);
		}
	}

	private void RefreshShopRefresh()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlInstBaseNotify? instBase = ActData.InstBase;
		int num = ((instBase != null) ? instBase.Coin : 0);
		int shopRefreshCost = ActData.ShopRefreshCost;
		string text = ((num >= shopRefreshCost) ? "FFFFFFFF" : "FF6767FF");
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(FColor.FromHex(text));
		}
		UUIText? text3 = GetText(12);
		if (text3 != null)
		{
			text3.SetText(shopRefreshCost.ToString(), true);
		}
	}

	private void RefreshItemTips(int selectedUid, DangoBrawlPnlShopSlot? hitSlot, EDangoBrawlTipsOperationMode operationMode)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (selectedUid != -1 && ItemTips != null && hitSlot != null)
		{
			DangoBrawlItemTipsData data = new DangoBrawlItemTipsData
			{
				ItemId = hitSlot.GetConfigId(),
				ItemUid = selectedUid,
				From = EDangoBrawlItemTipsFrom.Shop,
				GridItem = hitSlot.GetRootItem(),
				GridSize = 136f,
				ChangeY = ItemTipsOffsetY,
				ShowCombine = true,
				OperationMode = operationMode
			};
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(data));
		}
	}

	public UUIItem? GetGoldItem()
	{
		return (UUIItem?)(object)GetText(2);
	}

	public UUIItem? GetGoodsSlotRootItem(int index)
	{
		if (index < 0 || index >= GoodsItemPanels.Count)
		{
			return null;
		}
		return GoodsItemPanels[index].GetRootItem();
	}

	public void SetRefreshBtnInteractive(bool interactive)
	{
		UUIButtonComponent? refreshBtn = RefreshBtn;
		if (refreshBtn != null)
		{
			((UUISelectableComponent)refreshBtn).SetSelfInteractive(interactive);
		}
	}

	private int GetSelectedShopUid()
	{
		DangoBrawlSelection dangoBrawlSelection = Touch?.GetContext().GetSelection();
		if (dangoBrawlSelection == null || dangoBrawlSelection.Source != EDragSourceKind.Shop)
		{
			return -1;
		}
		return dangoBrawlSelection.Id;
	}

	private DangoBrawlPnlShopSlot? FindSlotByUid(int uid)
	{
		if (uid <= 0)
		{
			return null;
		}
		RepeatedField<DangoBrawlShopSlotInfo> shopSlots = ActData.ShopSlots;
		foreach (DangoBrawlPnlShopSlot goodsItemPanel in GoodsItemPanels)
		{
			int mySlotIndex = goodsItemPanel.MySlotIndex;
			int num;
			if (mySlotIndex < 0 || mySlotIndex >= shopSlots.Count)
			{
				num = 0;
			}
			else
			{
				DangoBrawlShopSlotInfo val = shopSlots[mySlotIndex];
				int? num2;
				if (val == null)
				{
					num2 = null;
				}
				else
				{
					DangoBrawlBaseItemInfo item = val.Item;
					num2 = ((item != null) ? new int?(item.Uid) : ((int?)null));
				}
				int? num3 = num2;
				num = num3.GetValueOrDefault();
			}
			if (num == uid)
			{
				return goodsItemPanel;
			}
		}
		return null;
	}

	public void SetItemTips(DangoBrawlItemTipsBase? tips)
	{
		ItemTips = tips;
	}

	public void SetOffsetY(float offsetY)
	{
		ItemTipsOffsetY = offsetY;
	}

	public void SetSellRaycastActive(bool active)
	{
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void UpdateSellPanelInfo(int configId)
	{
		if (configId <= 0)
		{
			return;
		}
		bool flag = DangoBrawlUtil.IsItemBlockSell(configId);
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (!flag)
		{
			int sellPrice = DangoBrawlUtil.GetSellPrice(configId);
			UUIText? text = GetText(11);
			if (text != null)
			{
				text.SetText(sellPrice.ToString(), true);
			}
		}
		string textStringId = (flag ? "DangoBrawlBattleUIText_056" : "PrefabTextItem_2211927649_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(14), textStringId);
	}

	public void RefreshItemTips(int uid, EDangoBrawlTipsOperationMode operationMode)
	{
		RefreshItemTips(uid, FindSlotByUid(uid), operationMode);
	}

	public int BeginSellCoinHold()
	{
		int num = ++TokenSeed;
		CoinHoldTokens.Add(num);
		return num;
	}

	public int BeginCoinHoldWithFlush()
	{
		int num = ++TokenSeed;
		CoinHoldTokens.Add(num);
		CoinHoldPendingFlush = true;
		return num;
	}

	public void EndSellCoinHold(int token, bool flush)
	{
		CoinHoldTokens.Remove(token);
		if (CoinHoldTokens.Count > 0)
		{
			if (flush)
			{
				CoinHoldPendingFlush = true;
			}
			return;
		}
		bool num = flush && CoinHoldPendingFlush;
		CoinHoldPendingFlush = false;
		if (num)
		{
			RefreshGoldView(animate: true);
		}
	}

	private void OnCoinTweenUpdate(int value)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(value.ToString(), true);
		}
	}

	private void OnShopRefreshed()
	{
		RefreshView();
	}

	private void OnShopBought(int slotIndex, int uid, int configId, bool toBench)
	{
		GoodsItemPanels[slotIndex]?.BindShopSlot(slotIndex, ActData);
	}

	private void OnCoinUpdated()
	{
		if (CoinHoldTokens.Count > 0)
		{
			CoinHoldPendingFlush = true;
		}
		else
		{
			RefreshGoldView(animate: true);
		}
		RefreshShopRefresh();
	}

	private void OnClickHelp()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlBackpackShopRateView, ActData.GetShopRoundConfigId());
	}

	private void OnClickRefresh()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlViewManager.TryBlockIfHolding() || DangoBrawlViewManager.TryBlockIfLayerMode() || DangoBrawlViewManager.TryBlockIfThreeChoose() || NowWallMs - LastRefreshWallMs < 500)
		{
			return;
		}
		bool flag = false;
		foreach (DangoBrawlShopSlotInfo shopSlot in ActData.ShopSlots)
		{
			if (shopSlot.Item == null || shopSlot.Item.ConfigId <= 0 || !shopSlot.Locked)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips005");
			return;
		}
		int shopRefreshCost = ActData.ShopRefreshCost;
		int shopCoin = ActData.ShopCoin;
		if (shopRefreshCost > shopCoin)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlTips004");
			return;
		}
		LastRefreshWallMs = NowWallMs;
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestShopRefresh());
	}

	private void OnSelectionChanged()
	{
		int selectedShopUid = GetSelectedShopUid();
		RepeatedField<DangoBrawlShopSlotInfo> shopSlots = ActData.ShopSlots;
		foreach (DangoBrawlPnlShopSlot goodsItemPanel in GoodsItemPanels)
		{
			int mySlotIndex = goodsItemPanel.MySlotIndex;
			int num;
			if (mySlotIndex < 0 || mySlotIndex >= shopSlots.Count)
			{
				num = 0;
			}
			else
			{
				DangoBrawlShopSlotInfo val = shopSlots[mySlotIndex];
				int? num2;
				if (val == null)
				{
					num2 = null;
				}
				else
				{
					DangoBrawlBaseItemInfo item = val.Item;
					num2 = ((item != null) ? new int?(item.Uid) : ((int?)null));
				}
				int? num3 = num2;
				num = num3.GetValueOrDefault();
			}
			int num4 = num;
			bool selected = num4 > 0 && num4 == selectedShopUid;
			goodsItemPanel.SetSelected(selected);
		}
	}

	private void OnBagUpdated()
	{
		RefreshAllSlots();
		RefreshShopRefresh();
	}

	private void OnShopToggleLock(int uid)
	{
		FindSlotByUid(uid)?.TryToggleLock();
	}
}
