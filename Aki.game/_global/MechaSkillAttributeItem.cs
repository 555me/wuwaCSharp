using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkillAttributeItem : UiPanelBase
{
	private enum EComponents
	{
		AttributeNameTxt,
		CurrentValueTxt,
		NextValuePnl,
		NextValueTxt,
		UpgradeArrowSprite,
		AttributeInfoPnl,
		PrimaryBackgroundSprite,
		SecondaryBackgroundSprite
	}

	public MechaSkillAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnBeforeShow()
	{
		GetItem(2).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	public void SetData(string attributeNameTextId, string currentValue, string? nextValue = null)
	{
		bool uIActive = !string.IsNullOrEmpty(nextValue);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), attributeNameTextId);
		GetText(1).SetText(currentValue, true);
		GetText(3).SetText(nextValue ?? string.Empty, true);
		GetItem(2).SetUIActive(uIActive);
		((UUIItem)GetSprite(4)).SetUIActive(uIActive);
	}
}
