using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomInteractListItemSlotIndexPanel : UiPanelBase
{
	private enum EComponent
	{
		TxtNum
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void SetIndex(int index)
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetText(index.ToString(), true);
		}
	}
}
