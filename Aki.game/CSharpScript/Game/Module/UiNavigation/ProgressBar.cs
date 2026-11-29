using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class ProgressBar : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnStart()
	{
		SetPercent(0f);
	}

	public void SetPercent(float value)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(value);
		}
	}
}
