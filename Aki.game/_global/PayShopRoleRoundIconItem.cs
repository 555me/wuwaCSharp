using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopRoleRoundIconItem : UiPanelBase
{
	private enum EComponents
	{
		TextureIcon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public void SetIconByPath(string path)
	{
		SetTextureByPath(path, GetTexture(0));
	}
}
