using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaMultipleResultItem : UiPanelBase
{
	private enum EComponent
	{
		GachaResultGridLayout
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIGridLayout)) };
	}

	public UUIGridLayout? GetGachaResultItemLayout()
	{
		return GetGridLayout(0);
	}
}
