using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueCardAttributeItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture))
		};
	}

	public void SetIsUp(bool bUp)
	{
		GetItem(0).SetUIActive(!bUp);
		GetItem(1).SetUIActive(bUp);
	}

	public void SetTextureIcon(string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureShowUntilLoaded(path, GetTexture(2));
		}
	}
}
