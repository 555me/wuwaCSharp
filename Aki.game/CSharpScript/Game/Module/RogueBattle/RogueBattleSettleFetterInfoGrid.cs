using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleFetterInfoGrid : GridProxyAbstract<RoleBondInfo>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(RoleBondInfo data, bool isSelected, int gridIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(data.ConfigId);
		if (rogueResBond.HasValue)
		{
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(1));
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RogueRes_FightFormation_RoleLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Level.ToString()));
		}
	}
}
