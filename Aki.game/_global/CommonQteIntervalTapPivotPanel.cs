using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class CommonQteIntervalTapPivotPanel : UiPanelBase
{
	private enum EChildType
	{
		SprSuccessArea01,
		SprSuccessArea02
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public void SetFillAmount(float fillAmount)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(fillAmount);
		}
	}
}
