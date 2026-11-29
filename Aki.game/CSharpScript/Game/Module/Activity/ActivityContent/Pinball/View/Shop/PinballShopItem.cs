using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;

public class PinballShopItem : UiPanelBase
{
	private class EComponent
	{
		public const int QualitySprite = 0;

		public const int ItemBase = 1;

		public const int ItemCost = 2;

		public const int TexIcon = 3;

		public const int TxtPrice = 4;

		public const int TxtOriginalPrice = 5;

		public const int ItemSoldOut = 6;

		public const int ItemSoldLock = 7;

		public const int TxtTips = 8;

		public const int ItemPurchaseLimit = 9;

		public const int TextNum = 10;

		public const int Discount = 11;

		public const int TextDiscount = 12;

		public const int SpriteUtility = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItemBaseAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballShopItem _003C_003E4__this;

		public AActor owner;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballShopItem pinballShopItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballShopItem.ItemBase.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItemBaseAsync_003Ed__8>(ref val2, ref this);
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
				pinballShopItem.IsItemBaseReady = true;
				pinballShopItem.TryRefreshItemBase();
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
	private static readonly Dictionary<int, string> QualityUtilityColorMap = new Dictionary<int, string>
	{
		{ 1, "76A291FF" },
		{ 2, "729FCAFF" },
		{ 3, "946EBAFF" },
		{ 4, "D6AD49FF" },
		{ 5, "CB5877FF" }
	};

	protected CommonGameplayShopItemProxy? ItemProxy;

	protected PinballItemView? ItemBase;

	private CommonGameplayShopItemProxy? PendingBaseProxy;

	private bool IsItemBaseReady;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickItemBase));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ItemBase = new PinballItemView();
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			AActor owner = ((UActorComponent)extendToggle).GetOwner();
			if (owner != null)
			{
				UniTaskExtensions.Forget(InitItemBaseAsync(owner));
			}
			extendToggle.bToggleOnSelect = false;
			extendToggle.bCheckToggleSelected = false;
			extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnterItem);
			extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)OnPointerExitItem);
		}
	}

	[AsyncStateMachine(typeof(_003CInitItemBaseAsync_003Ed__8))]
	private UniTask InitItemBaseAsync(AActor owner)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItemBaseAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.owner = owner;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItemBaseAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		PendingBaseProxy = null;
		IsItemBaseReady = false;
	}

	private void OnPointerEnterItem(EToggleState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	private void OnPointerExitItem(EToggleState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnClickItemBase(EToggleState state)
	{
		CommonGameplayShopItemProxy? itemProxy = ItemProxy;
		if (itemProxy == null || !itemProxy.RaycastTarget)
		{
			return;
		}
		PayShopGoods goodsData = ItemProxy.GoodsData;
		if (goodsData != null)
		{
			int goodsId = goodsData.GetGoodsId();
			if (goodsId > 0 && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, goodsId))
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, goodsId);
				NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PayShopTabItemChecked);
				int num = PinballModel.Instance.ActivityData?.Id ?? 0;
				if (num > 0)
				{
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, num);
				}
				TryRefreshItemBase();
			}
		}
		ItemProxy.OnBuyButtonClick();
	}

	public void RefreshByData(PinballExchangeShopItemProxy data)
	{
		RefreshByDataInternal(data);
	}

	public void RefreshByData(PinballShopItemProxy data)
	{
		RefreshByDataInternal(data);
	}

	private void RefreshByDataInternal(CommonGameplayShopItemProxy data)
	{
		ItemProxy = data;
		if (data != null)
		{
			PendingBaseProxy = data;
			TryRefreshItemBase();
			RefreshQualitySprite();
			RefreshUtilityColor();
			RefreshItemCost();
			RefreshItemIcon();
			RefreshPriceInfo();
			RefreshTips();
			RefreshLockState();
			RefreshSoldOutState();
			RefreshPurchaseLimit();
			RefreshDiscount();
		}
	}

	private void TryRefreshItemBase()
	{
		if (IsItemBaseReady && ItemBase != null && PendingBaseProxy != null)
		{
			ItemBase.RefreshByShopData(PendingBaseProxy);
		}
	}

	public void RefreshQualitySprite()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (ItemProxy != null)
		{
			UUISprite sprite = GetSprite(0);
			int? num = ItemProxy.GoodsData?.GetItemData()?.Quality;
			if (num.HasValue && num != 0 && QualityUtilityColorMap.TryGetValue(num.Value, out string value))
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(value));
			}
		}
	}

	public void RefreshUtilityColor()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (ItemProxy == null)
		{
			return;
		}
		UUISprite sprite = GetSprite(13);
		if (sprite != null)
		{
			int? num = ItemProxy.GoodsData?.GetItemData()?.Quality;
			if (num.HasValue && num != 0 && QualityUtilityColorMap.TryGetValue(num.Value, out string value))
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(value));
			}
		}
	}

	public void RefreshItemCost()
	{
		if (ItemProxy != null)
		{
			GetItem(2).SetUIActive(true);
		}
	}

	public void HideItemCost()
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void SetItemFrameVisible(bool visible)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(visible);
			if (!visible)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
				((UUISelectableComponent)extendToggle).SetSelectionState((EUISelectableSelectionState)0);
			}
		}
	}

	public void RefreshItemIcon()
	{
		if (ItemProxy != null)
		{
			UUITexture texture = GetTexture(3);
			CommonGameplayShopItemProxy itemProxy = ItemProxy;
			if (itemProxy.CurrencyId > 0)
			{
				SetItemIcon(texture, itemProxy.CurrencyId);
			}
		}
	}

	public void RefreshPriceInfo()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (ItemProxy != null)
		{
			CommonGameplayShopItemProxy itemProxy = ItemProxy;
			UUIText? text = GetText(4);
			GameplayShopUtil.SetText(text, itemProxy.NowPriceTextData);
			IPriceData priceData = itemProxy.GoodsData?.GetPriceData();
			bool flag = priceData != null && priceData.OwnNumber() < priceData.NowPrice;
			FColor changeColor = ((UUIItem)text).changeColor;
			bool flag2 = flag;
			Nullable val = changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
			UUIText text2 = GetText(5);
			if (itemProxy.OriginalPriceTextData != null)
			{
				GameplayShopUtil.SetText(text2, itemProxy.OriginalPriceTextData);
				((UUIItem)text2).SetUIActive(itemProxy.OriginalPriceVisible);
			}
		}
	}

	public void RefreshSoldOutState()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUIItem item = GetItem(6);
		CommonGameplayShopItemProxy itemProxy = ItemProxy;
		item.SetUIActive(itemProxy.SoldOutItemVisible);
		if (itemProxy.SoldOutItemVisible && itemProxy.SoldOutTextData != null)
		{
			UUIText soldOutLabelText = GetSoldOutLabelText(item);
			if (soldOutLabelText != null)
			{
				GameplayShopUtil.SetText(soldOutLabelText, itemProxy.SoldOutTextData);
			}
		}
	}

	private UUIText? GetSoldOutLabelText(UUIItem soldOutPanel)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)soldOutPanel).GetOwner();
		if (owner != null)
		{
			UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
			UUIText val = (UUIText)(object)((componentByClass is UUIText) ? componentByClass : null);
			if (val != null)
			{
				return val;
			}
		}
		return FindTextInChildren(soldOutPanel);
	}

	private UUIText? FindTextInChildren(UUIItem ui)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int num = ui.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = ui.GetAttachUIChild(i);
			if (attachUIChild != null)
			{
				AActor owner = ((UActorComponent)attachUIChild).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
				UUIText val = (UUIText)(object)((obj is UUIText) ? obj : null);
				if (val != null)
				{
					return val;
				}
				UUIText val2 = FindTextInChildren(attachUIChild);
				if (val2 != null)
				{
					return val2;
				}
			}
		}
		return null;
	}

	public void RefreshLockState()
	{
		if (ItemProxy != null)
		{
			UUIItem? item = GetItem(7);
			CommonGameplayShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.LockItemVisible);
			if (itemProxy.LockItemVisible && itemProxy.LockTextData != null)
			{
				GameplayShopUtil.SetText(GetText(8), itemProxy.LockTextData);
			}
		}
	}

	public void RefreshTips()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUIText text = GetText(8);
		CommonGameplayShopItemProxy itemProxy = ItemProxy;
		if (!itemProxy.SoldOutItemVisible && !itemProxy.LockItemVisible)
		{
			((UUIItem)text).SetUIActive(itemProxy.PriceTipsTextVisible);
			if (itemProxy.PriceTipsTextVisible)
			{
				GameplayShopUtil.SetText(text, itemProxy.PriceTipsTextData);
			}
		}
	}

	public void RefreshPurchaseLimit()
	{
		if (ItemProxy != null)
		{
			UUIItem item = GetItem(9);
			UUIText text = GetText(10);
			CommonGameplayShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.BuyLimitCountTextVisible);
			((UUIItem)text).SetUIActive(itemProxy.BuyLimitCountTextVisible);
			if (itemProxy.BuyLimitCountTextVisible && itemProxy.BuyLimitCountTextData != null)
			{
				GameplayShopUtil.SetText(text, itemProxy.BuyLimitCountTextData);
			}
		}
	}

	public void RefreshDiscount()
	{
		if (ItemProxy != null)
		{
			UUIItem item = GetItem(11);
			UUIText text = GetText(12);
			CommonGameplayShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.DiscountItemVisible);
			((UUIItem)text).SetUIActive(itemProxy.DiscountItemVisible);
			if (itemProxy.DiscountItemVisible && itemProxy.DiscountTextData != null)
			{
				GameplayShopUtil.SetText(text, itemProxy.DiscountTextData);
			}
		}
	}
}
