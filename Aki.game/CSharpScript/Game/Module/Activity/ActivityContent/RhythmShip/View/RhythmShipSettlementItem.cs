using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipSettlementItem : GridProxyAbstract<(int, int)>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh((int, int) data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(RhythmShipDefine.rhythmShipSettlementText[data.Item1], true);
		GetText(1).SetText(data.Item2.ToString(), true);
	}
}
