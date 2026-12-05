using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class MediumItemGridRogueRoleLevelComponent : MediumItemGridComponent
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleInfo";
	}

	protected override void OnRefresh(object? data = null)
	{
		IRogueBattleMapRoleGridInfo rogueBattleMapRoleGridInfo = (IRogueBattleMapRoleGridInfo)data;
		int configId = rogueBattleMapRoleGridInfo.ConfigId;
		bool flag = RogueBattleModel.Instance.IsRoleGot(configId);
		SetActive(flag);
		if (!flag)
		{
			return;
		}
		int incIdByRoleId = RogueBattleModel.Instance.GetIncIdByRoleId(configId);
		RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(incIdByRoleId);
		if (rogueBattleMapRoleGridInfo.NeedLevel)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText($"Lv.{MapRogueModel.Instance.GetRogueRoleLevel()}", true);
			}
		}
		else
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText(string.Empty, true);
			}
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(roleInfoById.Level.ToString(), true);
		}
	}
}
