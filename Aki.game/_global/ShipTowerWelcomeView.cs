using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShipTowerWelcomeView : UiTickViewBase
{
	private static class EChildType
	{
		public const int TxtProgress = 0;
	}

	public new ShipTowerWelcomeViewParams? OpenParam => base.OpenParam as ShipTowerWelcomeViewParams;

	public ShipTowerWelcomeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			OpenParam?.Promise?.SetResult(true);
		});
	}
}
