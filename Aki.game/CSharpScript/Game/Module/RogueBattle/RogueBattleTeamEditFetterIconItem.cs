using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTeamEditFetterIconItem : GridProxyAbstract<IRogueBattleRoleBondUpdateInfo>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(IRogueBattleRoleBondUpdateInfo data, bool isSelected, int gridIndex)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo newRoleBondInfo = data.NewRoleBondInfo;
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(newRoleBondInfo.ConfigId);
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(newRoleBondInfo.Level);
		if (rogueResBond.HasValue && bondLvConfigByLv.HasValue)
		{
			UUITexture texture = GetTexture(1);
			bool flag = newRoleBondInfo.Level == 0;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			UUISprite? sprite = GetSprite(0);
			string text;
			if (newRoleBondInfo.Level <= 0)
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
			SetLinkEffectOn(bOn: false);
		}
	}

	public void SetLinkEffectOn(bool bOn)
	{
		GetItem(2).SetUIActive(bOn);
		GetItem(3).SetUIActive(bOn);
	}

	public override object GetKey(IRogueBattleRoleBondUpdateInfo data, int displayIndex)
	{
		return data.NewRoleBondInfo.ConfigId;
	}
}
