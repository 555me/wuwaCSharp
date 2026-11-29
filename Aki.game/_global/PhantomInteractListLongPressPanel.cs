using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomInteractListLongPressPanel : UiPanelBase
{
	private enum EComponent
	{
		SpriteFill
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void SetFillProgress(float progress)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(progress);
		}
	}
}
