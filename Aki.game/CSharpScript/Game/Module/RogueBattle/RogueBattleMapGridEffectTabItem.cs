using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapGridEffectTabItem : GridProxyAbstract<IRogueBattleMapGridEffectInfo>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(IRogueBattleMapGridEffectInfo data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TagKey);
		string text = (data.IsRatio ? $"+{data.Count}%" : $"+{data.Count}");
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		SetTextureByPath(data.Icon, GetTexture(0));
	}
}
