using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipPauseStarItem : GridProxyAbstract<bool>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIItem)) };
	}

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		GetItem(1).SetUIActive(data);
	}
}
