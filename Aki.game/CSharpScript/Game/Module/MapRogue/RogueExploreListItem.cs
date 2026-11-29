using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class RogueExploreListItem : GridProxyAbstract<IExploreData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	public override void Refresh(IExploreData data, bool isSelected, int gridIndex)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(1);
		bool flag = gridIndex % 2 != 0;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TitleId);
		GetText(3).SetText(data.ValueTxt, true);
	}
}
