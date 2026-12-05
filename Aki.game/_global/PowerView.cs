using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PowerView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EPowerWidget
	{
		CancelButton,
		CancelText,
		ConfirmButton,
		ConfirmText,
		Power1,
		Power2,
		Title,
		ScrollView,
		ContentText,
		ContainerProp,
		CommonDescribe,
		Recover,
		Group,
		ConfirmButton2,
		PowerSlider,
		PowerFullItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrency_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PowerView _003C_003E4__this;

		private CommonPopViewBase _003CpopItem_003E5__2;

		private int[] _003CcurrencyItems_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PowerView powerView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CpopItem_003E5__2 = powerView.ChildPopView.PopItem;
					if (FunctionModel.Instance.IsOpen(10066))
					{
						_003CcurrencyItems_003E5__3 = new int[3] { 6, 5, 3 };
					}
					else
					{
						_003CcurrencyItems_003E5__3 = new int[2] { 5, 3 };
					}
					UUIItem? costParent = _003CpopItem_003E5__2.GetCostParent();
					if (costParent != null)
					{
						costParent.SetUIActive(false);
					}
					UniTask val = _003CpopItem_003E5__2.SetCurrencyItemList(_003CcurrencyItems_003E5__3);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__17>(ref val2, ref this);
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
				List<CommonCurrencyItem> list = _003CpopItem_003E5__2.GetCurrencyComponent()?.GetCurrencyItemList();
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						switch (_003CcurrencyItems_003E5__3[i])
						{
						case 3:
							list[i].SetButtonActive(bActive: true);
							list[i].SetToPayShopFunction();
							break;
						case 5:
							list[i].SetButtonActive(bActive: false);
							break;
						default:
							list[i].SetButtonActive(bActive: false);
							break;
						}
					}
				}
				UUIItem? costParent2 = _003CpopItem_003E5__2.GetCostParent();
				if (costParent2 != null)
				{
					costParent2.SetUIActive(true);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpopItem_003E5__2 = null;
				_003CcurrencyItems_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpopItem_003E5__2 = null;
			_003CcurrencyItems_003E5__3 = null;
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

	private const string COUN_NOT_ENOUGH_COLOR = "9D2437FF";

	private const string WHITE_COLOR = "FFFFFFFF";

	private GenericScrollView<MediumItemGrid>? PowerPropScrollView;

	private MediumItemGrid? PayItemGrid;

	private PowerConfirmBoxData? PowerConfirmBoxData;

	private PowerItemInfo? SelectedItemInfo;

	private List<PowerItemInfo>? PowerItemInfos;

	private int PowerNaturalLimit;

	private int PowerChargeLimit;

	private ItemGridBase? SelectedItemGrid;

	private int StartSelectedIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUISliderComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CancelClick));
		num++;
		span2[num] = (2, new Action(ConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChange);
		EventSystem.Instance.Add(EEventName.BoughtItem, (Delegate)new Action<int, int>(OnBuySuccess));
		EventSystem.Instance.Add(EEventName.OnGoodUnlock, (Action)OnGoodUnlock);
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChange);
		EventSystem.Instance.Remove(EEventName.BoughtItem, (Delegate)new Action<int, int>(OnBuySuccess));
		EventSystem.Instance.Remove(EEventName.OnGoodUnlock, (Action)OnGoodUnlock);
		EventSystem.Instance.Remove(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(OnPlayerCurrencyChange));
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshCurrency();
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__17))]
	private UniTask RefreshCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		PowerController.Instance.SendUpdatePowerRequest(new int[2] { 5, 6 });
		PowerNaturalLimit = PowerConfig.Instance.GetPowerNaturalLimit();
		PowerChargeLimit = PowerConfig.Instance.GetPowerChargeLimit();
		PowerConfirmBoxData = OpenParam as PowerConfirmBoxData;
		RefreshViewByBoxData();
		PowerPropScrollView = new GenericScrollView<MediumItemGrid>(GetScrollViewWithScrollbar(7), RefreshScrollView);
		PowerItemInfos = GetPowerRecoverItem();
		PowerPropScrollView.RefreshByData(PowerItemInfos);
		StartSelectedIndex = 0;
		if (PowerModel.Instance.GetPowerDataById(6).GetCurrentPower() == 0)
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(10800) == 0)
			{
				StartSelectedIndex = PowerItemInfos.FindIndex((PowerItemInfo powerItemInfo) => powerItemInfo.ItemId == 3);
			}
			else
			{
				StartSelectedIndex = PowerItemInfos.FindIndex((PowerItemInfo powerItemInfo) => powerItemInfo.ItemId == 10800);
			}
		}
		else
		{
			StartSelectedIndex = PowerItemInfos.FindIndex((PowerItemInfo powerItemInfo) => powerItemInfo.ItemId == 6);
		}
		SelectedItemInfo = PowerItemInfos[StartSelectedIndex];
		SelectedItemGrid = PowerPropScrollView.GetScrollItemList()[StartSelectedIndex];
		SelectedItemGrid.SetSelected(bSelected: true);
		UpdateDisplayItem(SelectedItemInfo);
	}

	private List<PowerItemInfo>? GetPowerRecoverItem()
	{
		List<PowerItemInfo> list = new List<PowerItemInfo>();
		foreach (PowerItemInfo powerItemInfo in PowerModel.Instance.PowerItemInfoList)
		{
			if (powerItemInfo.StackValue > 0 || !powerItemInfo.IsHideWhenZero)
			{
				list.Add(powerItemInfo);
			}
		}
		return list;
	}

	protected override void OnBeforeDestroy()
	{
		if (PowerPropScrollView != null)
		{
			PowerPropScrollView.ClearChildren();
			PowerPropScrollView = null;
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshRecoveryText();
		RefreshRecoveryItem(SelectedItemInfo?.ItemId);
	}

	private void UpdateCountDown(string fullRecoveryText, string nextRecoveryText)
	{
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(fullRecoveryText, true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(nextRecoveryText, true);
		}
	}

	private void RefreshViewByBoxData()
	{
		if (PowerConfirmBoxData == null)
		{
			return;
		}
		switch (PowerConfirmBoxData.Type)
		{
		case EPowerMenuType.Supply:
			LguiUtil.Instance.SetLocalText(GetText(6), "PowerTitle");
			LguiUtil.Instance.SetLocalText(GetText(1), "PowerCancel");
			LguiUtil.Instance.SetLocalText(GetText(3), "PowerConfirm");
			break;
		case EPowerMenuType.Enough:
		{
			LguiUtil.Instance.SetLocalText(GetText(6), "PowerGetReward");
			LguiUtil.Instance.SetLocalText(GetText(10), "PowerRewardCost");
			LguiUtil.Instance.SetLocalText(GetText(3), "PowerCostAndReward");
			LguiUtil.Instance.SetLocalText(GetText(1), "PowerCancel");
			UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(9);
			if (verticalLayout2 != null)
			{
				UUIItem rootComponent2 = ((ULGUIBehaviour)verticalLayout2).GetRootComponent();
				if (rootComponent2 != null)
				{
					rootComponent2.SetUIActive(false);
				}
			}
			break;
		}
		case EPowerMenuType.DisEnough:
		{
			LguiUtil.Instance.SetLocalText(GetText(6), "PowerGetReward");
			LguiUtil.Instance.SetLocalText(GetText(10), "PowerRewardCostFail");
			LguiUtil.Instance.SetLocalText(GetText(3), "PowerCostAndReward");
			LguiUtil.Instance.SetLocalText(GetText(1), "PowerCancel");
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(9);
			if (verticalLayout != null)
			{
				UUIItem rootComponent = ((ULGUIBehaviour)verticalLayout).GetRootComponent();
				if (rootComponent != null)
				{
					rootComponent.SetUIActive(false);
				}
			}
			break;
		}
		}
	}

	private void CancelClick()
	{
		CloseMe();
	}

	private void ConfirmClick()
	{
		if (PowerConfirmBoxData == null || SelectedItemInfo == null)
		{
			return;
		}
		switch (PowerConfirmBoxData.Type)
		{
		case EPowerMenuType.DisEnough:
			CloseMe();
			PowerController.Instance.OpenPowerView();
			break;
		case EPowerMenuType.Supply:
			if (PowerModel.Instance.PowerCount + SelectedItemInfo.RenewValue > PowerChargeLimit)
			{
				ScrollingTipsController.Instance.ShowTipsById("PowerBound");
			}
			else if (SelectedItemInfo.RemainCount == 0 && SelectedItemInfo.ItemId != 6)
			{
				ScrollingTipsController.Instance.ShowTipsByText(ConfigMultiTextLang.GetLocalTextNew("Text_PowerDescribe_Astrite_Not", (string)null));
			}
			else if (SelectedItemInfo.CostValue > SelectedItemInfo.StackValue)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(SelectedItemInfo.ItemName, (string)null);
				string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PowerPropsCannotExchange", (string)null), new string[1] { localTextNew });
				ScrollingTipsController.Instance.ShowTipsByText(text);
			}
			else
			{
				int costCount = 1;
				PowerController.Instance.ExchangePower(SelectedItemInfo, costCount);
			}
			break;
		default:
			CloseMe();
			break;
		}
	}

	private void SetDisplayItemInfo(MediumItemGridExtendCallback callbackParameter)
	{
		PowerItemInfo powerItemInfo = callbackParameter.Data as PowerItemInfo;
		ItemGridBase mediumItemGrid = callbackParameter.MediumItemGrid;
		SelectedItemGrid?.SetSelected(bSelected: false);
		SelectedItemGrid = mediumItemGrid;
		SelectedItemInfo = powerItemInfo;
		UpdateDisplayItem(powerItemInfo);
	}

	private void UpdateDisplayItem(PowerItemInfo itemInfo)
	{
		RefreshNameText(itemInfo);
		RefreshViewByItemId(itemInfo.ItemId);
	}

	private void RefreshNameText(PowerItemInfo itemInfo)
	{
		if (itemInfo.ItemId != 6)
		{
			string textStringId = ((itemInfo.ItemId == 3) ? "Text_PowerDescribe_Astrite_Text" : "Text_PowerDescribe_Text");
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemInfo.ItemName, (string)null);
			int num = ((itemInfo.RemainCount >= 0) ? itemInfo.RemainCount : 0);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[4] { itemInfo.CostValue, localTextNew, itemInfo.RenewValue, num }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "GetOverPower");
		}
	}

	private void RefreshViewByItemId(int itemId)
	{
		RefreshRecoveryItem(itemId);
	}

	private void RefreshRecoveryItem(int? itemId)
	{
		if (itemId.HasValue)
		{
			RefreshPowerFullItem();
			PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(powerDataById.GetPowerRecoveryMode() == EPowerRecoveryMode.Update);
			}
		}
	}

	private void RefreshRecoveryText()
	{
		int? num = SelectedItemInfo?.ItemId;
		if (num == 3 || num == 5 || num == 6 || num == 10800)
		{
			PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
			UpdateCountDown(powerDataById.GetFullRecoverText(), powerDataById.GetNextTimerRecoverText());
		}
	}

	private void RefreshPowerFullItem()
	{
		PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(powerDataById.CheckPowerIfMax());
		}
	}

	private void OnPowerChange()
	{
		float num = (float)PowerModel.Instance.PowerCount / (float)PowerNaturalLimit;
		UUISliderComponent? slider = GetSlider(14);
		if (slider != null)
		{
			slider.SetValue(num, true);
		}
		Log.Instance.Info((ELogModule)97, (ELogAuthor)50, $"补充时打印体力{PowerModel.Instance.PowerCount}/{PowerNaturalLimit}", default(ReadOnlySpan<(string, object)>));
		PowerItemInfos = GetPowerRecoverItem();
		PowerPropScrollView?.RefreshByData(PowerItemInfos);
		if (PowerConfirmBoxData == null)
		{
			return;
		}
		int autoClosePowerCount = PowerConfirmBoxData.AutoClosePowerCount;
		if (autoClosePowerCount > 0 && PowerModel.Instance.PowerCount >= autoClosePowerCount)
		{
			CloseMe();
			return;
		}
		if (PowerConfirmBoxData.UpdateCurrentNeedPower)
		{
			int num2 = PowerModel.Instance.PowerCount - PowerConfirmBoxData.PowerCount;
			PowerModel.Instance.CurrentNeedPower = Math.Max(PowerModel.Instance.CurrentNeedPower - num2, 0);
		}
		PowerConfirmBoxData.PowerCount = PowerModel.Instance.PowerCount;
	}

	private void OnPlayerCurrencyChange(int itemId)
	{
		if (itemId == 3)
		{
			PowerItemInfos = GetPowerRecoverItem();
			PowerPropScrollView?.RefreshByData(PowerItemInfos);
		}
		if (SelectedItemInfo != null)
		{
			UpdateDisplayItem(SelectedItemInfo);
		}
		PayItemGrid?.SetBottomText(PlayerInfoModel.Instance.GetPlayerMoney(3).ToString());
	}

	private void OnBuySuccess(int shopId, int goodsId)
	{
		if (shopId == 0 || goodsId == 0)
		{
			return;
		}
		if (PowerPropScrollView != null)
		{
			PowerItemInfo? selectedItemInfo = SelectedItemInfo;
			if (selectedItemInfo == null || selectedItemInfo.ItemId != 6)
			{
				ScrollingTipsController.Instance.ShowTipsById("PowerBuySucceed", SelectedItemInfo.RenewValue.ToString());
			}
		}
		PowerItemInfos = GetPowerRecoverItem();
		PowerPropScrollView?.RefreshByData(PowerItemInfos);
		if (SelectedItemInfo != null)
		{
			UpdateDisplayItem(SelectedItemInfo);
		}
	}

	private void OnGoodUnlock()
	{
		PowerItemInfos = GetPowerRecoverItem();
		PowerPropScrollView?.RefreshByData(PowerItemInfos);
	}

	private ILayoutItem<MediumItemGrid> RefreshScrollView(object rawItemInfo, UUIItem uiItem, int index)
	{
		PowerItemInfo powerItemInfo = (PowerItemInfo)rawItemInfo;
		MediumItemGrid mediumItemGrid = new MediumItemGrid();
		mediumItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = powerItemInfo,
			ItemConfigId = powerItemInfo.ItemId,
			BottomText = powerItemInfo.StackValue.ToString()
		};
		mediumItemGrid.Apply(parameters);
		mediumItemGrid.BindOnExtendToggleClicked(SetDisplayItemInfo);
		if (powerItemInfo.CostValue > powerItemInfo.StackValue || powerItemInfo.RemainCount == 0)
		{
			mediumItemGrid.SetBottomTextColor("9D2437FF");
		}
		else
		{
			mediumItemGrid.SetBottomTextColor("FFFFFFFF");
		}
		if (powerItemInfo.ItemId == 3)
		{
			PayItemGrid = mediumItemGrid;
		}
		return new LayoutItem<MediumItemGrid>
		{
			Key = index,
			Value = mediumItemGrid
		};
	}
}
