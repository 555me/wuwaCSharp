using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class FetterItem : GridProxyAbstract<FetterData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(FetterData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(FetterData data)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(data.Id);
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(data.Lv);
		if (rogueResBond.HasValue && bondLvConfigByLv.HasValue)
		{
			UUITexture texture = GetTexture(1);
			bool flag = data.Lv == 0;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			UUISprite? sprite = GetSprite(0);
			RogueResBondLv value2 = bondLvConfigByLv.Value;
			FColor color = FColor.FromHex(value2.LvColor);
			((UUIItem)sprite).SetColor(color);
			((UUIItem)sprite).SetUIActive(data.Lv > 0);
			GetText(2).SetText(data.Star.ToString(), true);
		}
	}
}
