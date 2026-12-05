using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleEnvironmentBuffItemWithSprite : GridProxyAbstract<IRogueBattleEnvironmentInfo>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IRogueBattleEnvironmentInfo data, bool isSelected, int gridIndex)
	{
		SetSpriteByPath(data.Icon, GetSprite(0), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextId, data.Param);
	}
}
