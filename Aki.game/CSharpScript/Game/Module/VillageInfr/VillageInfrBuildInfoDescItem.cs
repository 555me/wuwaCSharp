using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildInfoDescItem : GridProxyAbstract<string>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		GetText(0).ShowTextNew(data);
	}
}
