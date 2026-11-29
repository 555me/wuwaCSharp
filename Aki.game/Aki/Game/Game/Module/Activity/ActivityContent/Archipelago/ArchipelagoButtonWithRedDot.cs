using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoButtonWithRedDot : UiPanelBase
{
	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(ButtonClick)) };
	}

	private void ButtonClick()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction();
		}
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}
}
