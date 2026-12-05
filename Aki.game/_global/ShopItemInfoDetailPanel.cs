using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShopItemInfoDetailPanel : UiPanelBase
{
	private enum EShopItemInfoDetailViewDefine
	{
		Name,
		Type,
		EffectDescribe,
		Describe,
		LimitCountText,
		CurrencyIcon,
		PurchaseText,
		BuyButton,
		BuyLimitItem,
		CalculatorItem,
		NumberSelectItem,
		LockItem,
		LockCondition,
		LockConditionText,
		LockLimitItem,
		CurrencyNodeButton,
		HaveText,
		WeaponItem,
		LevelText,
		StarRootItem,
		DetailVerticalLayout,
		VerticalScroll,
		DetailItem,
		OriginPriceText,
		LimitTimePanel,
		LimitTimeText,
		PanelCost,
		TextCost,
		PnlLimitedTime,
		PnlAactived
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShopItemInfoDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShopItemInfoDetailPanel shopItemInfoDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shopItemInfoDetailPanel.TipsWeaponItem = new TipsWeaponItem();
					UniTask val = shopItemInfoDetailPanel.TipsWeaponItem.CreateThenShowByActorAsync(((UActorComponent)shopItemInfoDetailPanel.GetItem(17)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private readonly FColor soldOutColor = FColor.FromHex("FFFFFFFF");

	private readonly FColor coinNotEnoughColor = FColor.FromHex("9D2437FF");

	private const int SECONDS_PER_DAY = 86400;

	private ShopPanelData? ShopPanelData;

	protected CommonTipsData? CommonTipsData;

	private int Count;

	private TipsWeaponItem? TipsWeaponItem;

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeVertical;

	private UUIInteractionGroup? BuyButtonInteractGroup;

	private Nullable PurchaseTextOriginColor;

	private NumberSelectComponent? NumberSelect;

	private int BuyCountMax;

	private int BuyCount
	{
		get
		{
			return Count;
		}
		set
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			Count = Math.Max(1, Math.Min(value, BuyCountMax));
			bool flag = InventoryModel.Instance.GetItemCountByConfigId(ShopPanelData.CurrencyId) >= ShopPanelData.SingleBuyPrice * Count;
			UUIText? text = GetText(6);
			((UUIItem)text).SetColor(flag ? PurchaseTextOriginColor.Value : coinNotEnoughColor);
			text.SetText($"{ShopPanelData.SingleBuyPrice * Count}", true);
			ShopItemFullInfo openItemInfo = ShopModel.Instance.OpenItemInfo;
			GetText(23).SetText($"<s>{openItemInfo.GetOriginalPrice() * Count}</s>", true);
			LguiUtil.Instance.SetLocalTextNew(GetText(27), "Text_ItemSelectShopQuantityTip_text", new _003C_003Ez__ReadOnlySingleElementList<object>(Count));
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIVerticalLayout)),
			(21, typeof(UUIScrollViewWithScrollbarComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIText)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIText)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(BuyClick)),
			(15, new Action(OnCurrencyNodeButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)SequenceEvent);
		}
		PurchaseTextOriginColor = ((UUIItem)GetText(6)).GetColor();
		AttributeVertical = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)GetVerticalLayout(20), InitDetail);
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		UUIItem item = GetItem(10);
		NumberSelect = new NumberSelectComponent(item);
		NumberSelect.SetNumberSelectTipsVisible(bVisible: false);
		UUIButtonComponent button2 = GetButton(7);
		if (button2 != null)
		{
			UActorComponent componentByClass = ((UActorComponent)button2).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
			BuyButtonInteractGroup = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		}
		GetItem(28).SetUIActive(false);
		GetItem(29).SetUIActive(false);
	}

	private void ValueChangeFunction(int selectValue)
	{
		BuyCount = selectValue;
	}

	private AttributeItem InitDetail()
	{
		return new AttributeItem();
	}

	private void UpdateAttribute()
	{
		AttributeVertical.RefreshByData(CommonTipsData.AttributeList);
	}

	private void SequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "CloseEvent")
		{
			SetActive(visibility: false);
		}
		else if (eventName == "SleEvent")
		{
			EventSystem.Instance.Emit(EEventName.CloseItemInfo);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		if (TipsWeaponItem != null)
		{
			TipsWeaponItem.Destroy();
			TipsWeaponItem = null;
		}
	}

	public void UpdatePanel(ShopPanelData? panelData = null)
	{
		ShopPanelData = ((panelData != null) ? panelData : ShopPanelData);
		CommonTipsData = CommonTipsComponentUtil.GetTipsDataByItemId(panelData.ItemId) as CommonTipsData;
		BuyCountMax = GetMaxCanBuyCount();
		BuyCount = 1;
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = BuyCountMax,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(data);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetAddReduceButtonInteractive(BuyCountMax >= BuyCount);
		NumberSelect.SetReduceButtonInteractive(BuyCount > 1);
		ShopItemFullInfo openItemInfo = ShopModel.Instance.OpenItemInfo;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(panelData.ItemId);
		LguiUtil.Instance.SetLocalText(GetText(0), "GoodsName", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			new TableTextArgNew(itemConfigData.Name),
			openItemInfo.StackSize
		}));
		Regex regex = new Regex("<.*?>");
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.AttributesDescription, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.TypeDescription, (string)null);
		string text = regex.Replace(localTextNew, "");
		string text2 = CommonTipsData?.Type ?? localTextNew2;
		GetText(1).SetText(text2, true);
		GetText(2).SetText(text, true);
		SetItemIcon(GetTexture(5), panelData.CurrencyId);
		bool flag = itemConfigData.ItemType == InventoryDefine.EItemType.CookMenu || itemConfigData.ItemType == InventoryDefine.EItemType.ForgingFormula || itemConfigData.ItemType == InventoryDefine.EItemType.ComposeFormula;
		((UUIItem)GetText(16)).SetUIActive(!flag);
		if (!flag)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(panelData.ItemId);
			LguiUtil.Instance.SetLocalTextNew(GetText(16), "Text_Have_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCountByConfigId));
		}
		GetText(23).SetText($"<s>{openItemInfo.GetOriginalPrice() * BuyCount}</s>", true);
		((UUIItem)GetText(23)).SetUIActive(openItemInfo.GetOriginalPrice() != -1);
		GetItem(24).SetUIActive(openItemInfo.EndTime != 0);
		if (openItemInfo.EndTime != 0)
		{
			double num = (double)openItemInfo.EndTime - TimeUtil.Instance.GetServerTime();
			int num2 = (int)(num / 86400.0);
			if (num2 > 0)
			{
				LguiUtil.Instance.SetLocalText(GetText(25), "ShopItemLimitTime1", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
			}
			else if (num2 == 0)
			{
				int num3 = (int)(num / 3600.0);
				int num4 = (int)(num / 60.0) % 60;
				LguiUtil.Instance.SetLocalText(GetText(25), "ShopItemLimitTime2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, num4 }));
			}
			else
			{
				LguiUtil.Instance.SetLocalText(GetText(25), "ShopItemLimitTimeOut");
			}
		}
		UpdateLockState(panelData);
		BuyButtonInteractGroup.SetInteractable(true);
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(panelData.ItemId);
		UpdateItemTips(itemDataTypeByConfigId);
	}

	protected int GetMaxCanBuyCount()
	{
		int num = InventoryModel.Instance.GetItemCountByConfigId(ShopPanelData.CurrencyId) / ShopPanelData.SingleBuyPrice;
		if (ShopPanelData.BuyLimit > 0)
		{
			return Math.Min(Math.Max(0, ShopPanelData.BuyLimit - ShopPanelData.BoughtCount), num);
		}
		return num;
	}

	protected void UpdateItemTips(InventoryDefine.EItemDataType itemType)
	{
		CloseUiItem();
		if (itemType == InventoryDefine.EItemDataType.WeaponItem)
		{
			SetWeaponTips();
			UpdateAttribute();
		}
		else
		{
			GetItem(22).SetUIActive(true);
		}
		UUIText text = GetText(18);
		if (CommonTipsData?.LevelText != null)
		{
			((UUIItem)text).SetUIActive(true);
			if (itemType != InventoryDefine.EItemDataType.WeaponItem)
			{
				text.SetText(CommonTipsData.LevelText, true);
			}
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected void CloseUiItem()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(20);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).GetRootComponent().SetUIActive(false);
		}
		GetItem(17).SetUIActive(false);
	}

	protected void UpdateLockState(ShopPanelData panelData)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = panelData.IsInteractive();
		GetItem(9).SetUIActive(uIActive);
		GetItem(10).SetUIActive(uIActive);
		GetItem(11).SetUIActive(panelData.IsLock || panelData.IsSoldOut());
		GetItem(12).SetUIActive(panelData.IsLock);
		GetItem(8).SetUIActive(false);
		if (panelData.IsLock)
		{
			if (panelData.LockText is int)
			{
				int num = (int)panelData.LockText;
				if (num > 0)
				{
					LguiUtil.Instance.SetLocalText(GetText(13), "ShopFixed", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
				}
			}
			else if (panelData.LockText is string)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(13), (string)panelData.LockText);
			}
		}
		else if (panelData.IsSoldOut())
		{
			GetItem(11).SetColor(soldOutColor);
			LguiUtil.Instance.SetLocalText(GetText(13), "ShopItemSoldOut");
			GetItem(14).SetUIActive(true);
			GetItem(26).SetUIActive(false);
		}
		else
		{
			GetItem(26).SetUIActive(true);
			if (panelData.BuyLimit > 0)
			{
				int num2 = Math.Max(0, panelData.BuyLimit - panelData.BoughtCount);
				GetItem(8).SetUIActive(true);
				LguiUtil.Instance.SetLocalText(GetText(4), "ShopItemLimitCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, panelData.BuyLimit }));
			}
		}
	}

	protected void SetWeaponTips()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(17).SetUIActive(true);
		UUIVerticalLayout verticalLayout = GetVerticalLayout(20);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).GetRootComponent().SetUIActive(true);
		}
		WeaponTipsData weaponTipsData = CommonTipsData as WeaponTipsData;
		int configId = weaponTipsData.ConfigId;
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(configId);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(weaponTipsData.BgDescription, (string)null);
		TipsWeaponItem.UpdateItem(weaponConfigByItemId.Value, weaponTipsData.ResonanceLevel, localTextNew);
	}

	private void BuyClick()
	{
		if (InventoryModel.Instance.GetItemCountByConfigId(ShopPanelData.CurrencyId) < ShopPanelData.SingleBuyPrice * Count)
		{
			string textById = TextConfig.Instance.GetTextById("ShopResourceNotEnough");
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ShopPanelData.CurrencyId);
			EventSystem.Instance.Emit(EEventName.OnSubmitItemFail);
			if (itemConfigData != null)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
				string text = StringUtils.Format(textById, new string[1] { localTextNew });
				ScrollingTipsController.Instance.ShowTipsByText(text);
			}
		}
		else
		{
			ShopPanelData.BuySuccessFunction(ShopPanelData.ItemId, BuyCount, ShopPanelData.CurrencyId, ShopPanelData.ParamData);
		}
	}

	private void OnCurrencyNodeButtonClick()
	{
		ItemController.Instance.OpenItemTipsByItemId(ShopPanelData.CurrencyId);
	}

	public object? GetParams()
	{
		return ShopPanelData?.ParamData;
	}

	public ShopItemInfoDetailPanel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
