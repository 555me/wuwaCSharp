using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemGridVariantSelect(AActor? commonItemActor = null, ItemGridAbstract? source = null, EUiViewName? belongView = null) : ItemGridAbstract(commonItemActor, source, belongView), IItemGrid, IItemGridVariantOne, IItemGridVariantSelect
{
	private enum EComponent
	{
		ItemGridVariantOne,
		FinishSelectItem,
		FinishMiddleItem,
		ControlItem,
		ReduceButton,
		AddButton
	}

	private Action? OnClickAddButtonCall;

	private Action? OnClickReduceButtonCall;

	private ItemGridVariantOne? ItemGridVariantOne;

	public bool IsItemGridVariantOne { get; } = true;

	public bool IsItemGrid { get; } = true;

	public bool IsItemGridVariantSelect { get; } = true;

	public void RefreshItemShowState(bool showState)
	{
		GetItem(0).SetUIActive(showState);
	}

	public void RefreshReduceButtonShowState(bool showState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(showState);
	}

	public UUIItem? GetFinishSelectItem()
	{
		return GetItem(1);
	}

	public UUIItem? GetFinishMiddleItem()
	{
		return GetItem(2);
	}

	public UUIItem? GetControlItem()
	{
		return GetItem(3);
	}

	public UUIButtonComponent? GetReduceButton()
	{
		return GetButton(4);
	}

	public UUIButtonComponent? GetAddButton()
	{
		return GetButton(5);
	}

	public void SetAddButtonCallBack(Action call)
	{
		OnClickAddButtonCall = call;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickAddButton)),
			(4, (Action)(() =>
			{
				OnClickReduceButtonCall?.Invoke();
			}))
		};
	}

	protected override void OnStart()
	{
		ItemGridVariantOne = new ItemGridVariantOne(((UActorComponent)GetItem(0)).GetOwner(), this, GetBelongView());
		RefreshReduceButtonShowState(showState: false);
	}

	private void OnClickAddButton()
	{
		OnClickAddButtonCall?.Invoke();
	}

	public void RefreshQualitySprite()
	{
		ItemGridVariantOne.RefreshQualitySprite();
	}

	public void RefreshTextureIcon()
	{
		ItemGridVariantOne.RefreshTextureIcon();
	}

	public void RefreshTextDown(bool showState, string text)
	{
		ItemGridVariantOne.RefreshTextDown(showState, text);
	}

	public void RefreshTextDownByTextId(bool showState, string text, params object[] args)
	{
		ItemGridVariantOne.RefreshTextDownByTextId(showState, text, args);
	}

	public void SetReduceClickEvent(Action call)
	{
		OnClickReduceButtonCall = call;
	}

	public void SetToggleClickEvent(Action<int, ItemConfig> call)
	{
		ItemGridVariantOne.SetToggleClickEvent(call);
	}

	public void SetToggleClickStateEvent(Action<EToggleState> call)
	{
		ItemGridVariantOne.SetToggleClickStateEvent(call);
	}

	public void BindRedPointWithKeyAndId(ERedDotName name, int uid)
	{
		ItemGridVariantOne.BindRedPointWithKeyAndId(name, uid);
	}

	public void RefreshCdPanel(bool showState, float cdFillAmount, string cdText)
	{
		ItemGridVariantOne.RefreshCdPanel(showState, cdFillAmount, cdText);
	}

	public void RefreshDarkSprite(bool showState)
	{
		ItemGridVariantOne.RefreshDarkSprite(showState);
	}

	public void RefreshLockSprite(bool showState)
	{
		ItemGridVariantOne.RefreshLockSprite(showState);
	}

	public void RefreshStar(int[] starNum)
	{
		ItemGridVariantOne.RefreshStar(starNum);
	}

	public void RefreshRecoverSprite(bool showState)
	{
		ItemGridVariantOne.RefreshRecoverSprite(showState);
	}

	public void RefreshRightDownLockSprite(bool showState)
	{
		ItemGridVariantOne.RefreshRightDownLockSprite(showState);
	}

	public void RefreshUpgradePanel(bool showState, string showText)
	{
		ItemGridVariantOne.RefreshUpgradePanel(showState, showText);
	}

	public UUIExtendToggle? GetClickToggle()
	{
		return ItemGridVariantOne.GetClickToggle();
	}

	public UUIText? GetDownText()
	{
		return ItemGridVariantOne.GetDownText();
	}

	public int GetConfigId()
	{
		return GetItemId();
	}

	protected override void OnBeforeDestroy()
	{
		ItemGridVariantOne.Destroy();
	}
}
