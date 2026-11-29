using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomInteractListItemSkillTagPanel : UiPanelBase
{
	private enum EComponent
	{
		SpriteTag
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void Refresh(EMediumItemGridPhantomSpecialSkill specialSkill)
	{
		bool flag = specialSkill != EMediumItemGridPhantomSpecialSkill.Hide;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(flag);
		}
		if (flag)
		{
			string text = null;
			text = ((specialSkill != EMediumItemGridPhantomSpecialSkill.ShowAvailable) ? "/Game/Aki/UI/UIResources/Common/Atlas/SP_ItemVisionB.SP_ItemVisionB" : "/Game/Aki/UI/UIResources/Common/Atlas/SP_ItemVision.SP_ItemVision");
			UUISprite sprite = GetSprite(0);
			SetSpriteByPath(text, sprite, setSize: false);
		}
	}
}
