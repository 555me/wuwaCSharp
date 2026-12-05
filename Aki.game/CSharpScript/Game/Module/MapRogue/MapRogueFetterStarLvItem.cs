using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueFetterStarLvItem : GridProxyAbstract<IFetterStarLvData>
{
	protected IFetterStarLvData Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(IFetterStarLvData data, bool isSelected, int gridIndex)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText text = GetText(0);
		text.SetText(data.StageStarLv.ToString(), true);
		bool flag = data.CurrentLv == data.StageLv;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		((UUIItem)GetSprite(1)).SetUIActive(data.StageLv < data.MaxLv);
	}
}
