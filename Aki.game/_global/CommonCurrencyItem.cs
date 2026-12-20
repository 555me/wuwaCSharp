using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonCurrencyItem : UiPanelBase
{
	private class ECommonCurrencyItem
	{
		public const int Texture = 0;

		public const int CountText = 1;

		public const int Button = 2;

		public const int TextureButton = 3;

		public const int TextureTransition = 4;

		public const int SliderItem = 5;

		public const int SliderSprite = 6;

		public const int SpriteIcon = 7;

		public const int MaxItem = 8;
	}

	public int ItemId;

	public bool SkipAutoAddEvent;

	private bool EventListenerAdded;

	private Action<int> ButtonFunctionInternal;

	private Action BeforeButtonFunction;

	private Func<int, bool>? TextureClickCheckFunction;

	public Action<int> ButtonFunction
	{
		set
		{
			_ = value != ButtonFunctionInternal;
			ButtonFunctionInternal = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(ButtonClick));
		num++;
		span2[num] = (3, new Action(TextureClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		BeforeButtonFunction?.Invoke();
		ButtonFunctionInternal?.Invoke(ItemId);
	}

	private void TextureClick()
	{
		if (TextureClickCheckFunction == null || TextureClickCheckFunction(ItemId))
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}

	protected override void OnStart()
	{
		if (!SkipAutoAddEvent)
		{
			AddEventListener();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (!SkipAutoAddEvent)
		{
			RemoveEventListener();
		}
	}

	public virtual void AddEventListener()
	{
		if (!EventListenerAdded)
		{
			EventListenerAdded = true;
			EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)OnPayShopGoodsBuy);
			EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, RefreshCurrency);
			EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
			EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnRemoveCommonItem);
			EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCommonItemCountRefresh);
		}
	}

	public virtual void RemoveEventListener()
	{
		if (EventListenerAdded)
		{
			EventListenerAdded = false;
			EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)OnPayShopGoodsBuy);
			EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, RefreshCurrency);
			EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
			EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnRemoveCommonItem);
			EventSystem.Instance.Remove<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCommonItemCountRefresh);
		}
	}

	private void RefreshCurrency(int itemId = 0)
	{
		RefreshCountText();
	}

	private void OnPayShopGoodsBuy()
	{
		RefreshCurrency();
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> normalItemList)
	{
		foreach (IProto_NormalItem normalItem in normalItemList)
		{
			if (ItemId == normalItem.Id)
			{
				RefreshCountText();
				break;
			}
		}
	}

	private void OnRemoveCommonItem(IReadOnlyList<int> configId)
	{
		bool flag = false;
		for (int i = 0; i < configId.Count; i++)
		{
			if (configId[i] == ItemId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RefreshCountText();
		}
	}

	private void OnCommonItemCountRefresh(IProto_NormalItem normalItem, int count, int lastCount)
	{
		if (ItemId == normalItem.Id)
		{
			RefreshCountText();
		}
	}

	private void SetTexture()
	{
		UUITexture texture = GetTexture(0);
		((UUIItem)texture).SetUIActive(false);
		SetItemIcon(GetTexture(0), ItemId, null, (bool _) =>
		{
			SetTextureAllTransition();
			((UUIItem)texture).SetUIActive(true);
		});
	}

	private void SetTextureAllTransition()
	{
		UUITextureTransitionComponent uiTextureTransitionComponent = GetUiTextureTransitionComponent(4);
		if (uiTextureTransitionComponent != null)
		{
			uiTextureTransitionComponent.SetAllStateTexture(((UUITextureBase)GetTexture(0)).GetTexture());
		}
	}

	private void PayCurrencyClick(int itemId)
	{
		if (itemId == GachaConfig.Instance.PrimaryCurrency())
		{
			PayShopController.Instance.OpenPayShopViewToRecharge();
		}
		else if (itemId == GachaConfig.Instance.SecondCurrency())
		{
			ItemExchangeController.Instance.OpenExchangeViewByItemId(itemId);
		}
	}

	public virtual void RefreshTemp(int itemId, string countText = null)
	{
		ShowWithoutText(itemId);
		RefreshCountText(countText);
	}

	public virtual void ShowWithoutText(int itemId)
	{
		ItemId = itemId;
		SetTexture();
	}

	public virtual void RefreshCountText(string? text = null)
	{
		UUIText? text2 = GetText(1);
		string text3 = text ?? InventoryModel.Instance.GetItemCountByConfigId(ItemId).ToString();
		if (text2 != null)
		{
			text2.SetText(text3.ToString(), true);
		}
	}

	public void SetCountText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(1), textId, args);
	}

	public void SetCountTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetCount(int count)
	{
		GetText(1).SetText(count.ToString(), true);
	}

	public void SetButtonFunction(Action<int> callback)
	{
		ButtonFunction = callback;
	}

	public void SetBeforeButtonFunction(Action callback)
	{
		BeforeButtonFunction = callback;
	}

	public void SetTextureClickCheckFunction(Func<int, bool> callback)
	{
		TextureClickCheckFunction = callback;
	}

	public void SetButtonActive(bool bActive)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(2)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(bActive);
		}
	}

	public void RefreshMaxItem(bool bActive)
	{
		GetItem(8).SetUIActive(bActive);
	}

	public void SetToPayShopFunction()
	{
		ButtonFunction = PayCurrencyClick;
	}

	public virtual void RefreshAddButtonActive()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int? num = GachaConfig.Instance.PrimaryCurrency();
		int? num2 = GachaConfig.Instance.SecondCurrency();
		UUIButtonComponent button = GetButton(2);
		if (ItemId != num && ItemId != num2)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		else
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
		}
	}
}
