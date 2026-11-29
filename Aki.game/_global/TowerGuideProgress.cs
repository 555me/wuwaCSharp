using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class TowerGuideProgress : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(int currentProgress, int totalProgress)
	{
		GetText(0).SetText(currentProgress.ToString(), true);
		GetText(1).SetText("/" + totalProgress, true);
	}
}
