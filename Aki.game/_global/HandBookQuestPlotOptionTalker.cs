using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookQuestPlotOptionTalker : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void RefreshByText(string title)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(title, true);
		}
	}
}
