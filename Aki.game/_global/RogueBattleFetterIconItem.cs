using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RogueBattleFetterIconItem : GridProxyAbstract<RogueBattleRoleBondUpdateInfo>
{
	private RogueBattleRoleBondUpdateInfo Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public override void Refresh(RogueBattleRoleBondUpdateInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshSelectState(isSelected: false);
	}

	public void RefreshSelectState(bool isSelected)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo val = (isSelected ? Data.NewRoleBondInfo : Data.OldRoleBondInfo);
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(val.ConfigId);
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(val.Level);
		if (rogueResBond.HasValue && bondLvConfigByLv.HasValue)
		{
			UUITexture texture = GetTexture(1);
			bool flag = val.Level == 0;
			Nullable val2 = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val2);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			UUISprite? sprite = GetSprite(0);
			string text;
			if (val.Level <= 0)
			{
				text = "FFFFFF7F";
			}
			else
			{
				RogueResBondLv value2 = bondLvConfigByLv.Value;
				text = value2.LvColor;
			}
			FColor color = FColor.FromHex(text);
			((UUIItem)sprite).SetColor(color);
		}
	}
}
