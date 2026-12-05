using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleStarItem : GridProxyAbstract<ERogueRoleStarState>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(true);
	}

	public override void Refresh(ERogueRoleStarState state, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(1)).SetUIActive(state == ERogueRoleStarState.Active);
		((UUIItem)GetSprite(2)).SetUIActive(state == ERogueRoleStarState.LightOn);
		GetItem(3).SetUIActive(state == ERogueRoleStarState.Active);
		GetItem(4).SetUIActive(state == ERogueRoleStarState.LightOn);
	}
}
