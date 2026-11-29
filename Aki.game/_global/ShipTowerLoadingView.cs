using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShipTowerLoadingView : LoadingViewBase
{
	private static class EChildType
	{
		public const int TxtProgress = 0;
	}

	public ShipTowerLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(0, value, "%");
	}
}
