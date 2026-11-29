using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleEnvironmentBuffItemWithTexture : GridProxyAbstract<IRogueBattleEnvironmentInfo>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IRogueBattleEnvironmentInfo data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data.Icon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextId, data.Param);
	}
}
