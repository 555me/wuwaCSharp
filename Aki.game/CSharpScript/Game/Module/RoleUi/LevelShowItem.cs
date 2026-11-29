using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class LevelShowItem : UiPanelBase
{
	private enum ELevelPanelNode
	{
		PreUpgradeLevel,
		UpgradeLevel,
		SpriteMax
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem))
		};
	}

	public void Refresh(int lvPreUpgrade, int lvUpgrade, string? formatId, bool? isMax)
	{
		GetArtText(0).SetText(lvPreUpgrade.ToString());
		GetArtText(1).SetText(lvUpgrade.ToString());
		GetItem(2).SetUIActive(isMax == true);
	}
}
