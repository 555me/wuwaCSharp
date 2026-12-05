using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipChoseStarItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void SetLightItemActive(bool value)
	{
		GetItem(1).SetUIActive(value);
	}
}
