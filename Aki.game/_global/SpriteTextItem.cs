using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SpriteTextItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public void SetTitle(string title)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(title, true);
		}
	}

	public void SetDesc(string desc)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(desc, true);
		}
	}
}
