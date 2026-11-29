using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRoleIconPanel : UiPanelBase
{
	private enum ERoleIconComponent
	{
		IconTexture
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public void Refresh(ISolarSpeedRoleIconPanelData data)
	{
		SetTextureByPath(data.IconPath, GetTexture(0));
	}
}
