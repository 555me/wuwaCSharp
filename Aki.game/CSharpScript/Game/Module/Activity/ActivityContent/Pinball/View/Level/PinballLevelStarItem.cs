using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelStarItem : GridProxyAbstract<IPinballLevelStarData>
{
	private enum EStarComponent
	{
		SprStar
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IPinballLevelStarData data, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(data.Passed);
	}
}
