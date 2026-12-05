using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemGridVariantOne(AActor? commonItemActor = null, ItemGridAbstract? source = null, EUiViewName? belongView = null) : ItemGridAbstract(commonItemActor, source, belongView), IItemGrid, IItemGridVariantOne
{
	private enum EComponent
	{
		ItemGrid,
		StarItem,
		RightDownVertical,
		RecoverSprite,
		LockSprite,
		UpgradePanel,
		UpgradeText
	}

	protected ItemGrid? ItemGrid;

	private StarLayoutItem? StarLayoutItem;

	public bool IsItemGridVariantOne { get; } = true;

	public bool IsItemGrid { get; } = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		StarLayoutItem = new StarLayoutItem(GetItem(1));
		ItemGrid = new ItemGrid(((UActorComponent)GetItem(0)).GetOwner(), this);
		RefreshStar(null);
		RefreshRecoverSprite(showState: false);
		RefreshRightDownLockSprite(showState: false);
		RefreshUpgradePanel(showState: false, null);
	}

	public void RefreshQualitySprite()
	{
		ItemGrid.RefreshQualitySprite();
	}

	public void RefreshTextureByPath(string path)
	{
		ItemGrid.RefreshTextureByPath(path);
	}

	public void RefreshTextureIcon()
	{
		ItemGrid.RefreshTextureIcon();
	}

	public void RefreshTextDown(bool showState, string text)
	{
		ItemGrid.RefreshTextDown(showState, text);
	}

	public void RefreshTextDownByTextId(bool showState, string textId, params object[] args)
	{
		ItemGrid.RefreshTextDownByTextId(showState, textId, args);
	}

	public void SetToggleClickEvent(Action<int, ItemConfig> call)
	{
		ItemGrid.SetToggleClickEvent(call);
	}

	public void SetToggleClickStateEvent(Action<EToggleState> call)
	{
		ItemGrid.SetToggleClickStateEvent(call);
	}

	public void BindRedPointWithKeyAndId(ERedDotName name, int uid)
	{
		ItemGrid.BindRedPointWithKeyAndId(name, uid);
	}

	public void RefreshCdPanel(bool showState, float cdFillAmount, string cdText)
	{
		ItemGrid.RefreshCdPanel(showState, cdFillAmount, cdText);
	}

	public void RefreshDarkSprite(bool showState)
	{
		ItemGrid.RefreshDarkSprite(showState);
	}

	public void RefreshLockSprite(bool showState)
	{
		ItemGrid.RefreshLockSprite(showState);
	}

	public UUIExtendToggle? GetClickToggle()
	{
		return ItemGrid.GetClickToggle();
	}

	public UUIText? GetDownText()
	{
		return ItemGrid.GetDownText();
	}

	public void RefreshNewItem(bool state)
	{
		ItemGrid.RefreshNewItem(state);
	}

	public void RefreshStar(int[]? starNum)
	{
		StarLayoutItem.RefreshStar(starNum);
	}

	public void RefreshRecoverSprite(bool showState)
	{
		((UUIItem)GetSprite(3)).SetUIActive(showState);
	}

	public void RefreshRightDownLockSprite(bool showState)
	{
		((UUIItem)GetSprite(4)).SetUIActive(showState);
	}

	public void RefreshUpgradePanel(bool showState, string? showText)
	{
		GetItem(5).SetUIActive(showState);
		if (showState)
		{
			GetText(6).SetText(showText, true);
		}
	}

	public override void Refresh(TItem data, bool isSelected, int gridIndex)
	{
	}

	protected override void OnBeforeDestroy()
	{
		StarLayoutItem?.Destroy();
		ItemGrid.Destroy();
	}
}
