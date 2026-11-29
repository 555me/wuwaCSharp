using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class DescItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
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
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(desc, true);
		}
	}
}
