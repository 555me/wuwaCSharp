using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public class RoleVisionSubItem : RoleVisionCommonItem
{
	private enum EComponent
	{
		ToggleItem,
		BackSprite,
		CircleItem,
		CircleItemTexture,
		TextNum,
		QualitySprite,
		CostItem,
		CostNumText,
		PlusItem
	}

	public RoleVisionSubItem(UUIItem uiItem, EPhantomItemIndex index, RoleDataBase? roleData, bool needRedDot = false)
		: base(uiItem, index, roleData, needRedDot)
	{
	}

	protected override UUIItem? GetPlusItem()
	{
		return GetItem(8);
	}

	protected override UUITexture? GetVisionTextureComponent()
	{
		return GetTexture(3);
	}

	protected override UUISprite? GetVisionQualitySprite()
	{
		return GetSprite(5);
	}

	protected UUIText? GetVisionLevelText()
	{
		return GetText(4);
	}

	protected override UUIText? GetVisionCostText()
	{
		return GetText(7);
	}

	protected override UUIItem? GetVisionCostItem()
	{
		return GetItem(6);
	}

	public override UUIDraggableComponent? GetDragComponent()
	{
		return GetDraggable(2);
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIDraggableComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, OnClickVision) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	private bool CanExecuteChange()
	{
		return false;
	}
}
