using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsRogueWeaponEvolveItem : GridProxyAbstract<IWeaponEvolveData>
{
	public IWeaponEvolveData Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(IWeaponEvolveData data, bool isSelected, int gridIndex)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool isUnlock = data.IsUnlock;
		GetItem(2).SetUIActive(isUnlock);
		GetItem(4).SetUIActive(data.ShowLine);
		GetItem(5).SetUIActive(data.ShowLine);
		Nullable survivorsWeaponEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponEvolve(data.EvolveId);
		if (!survivorsWeaponEvolve.HasValue)
		{
			return;
		}
		SurvivorsRogueConfig instance = SurvivorsRogueConfig.Instance;
		SurvivorsWeaponEvolve value = survivorsWeaponEvolve.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
		if (qualityConfig.HasValue)
		{
			UUISprite sprite = GetSprite(1);
			UUISprite sprite2 = GetSprite(3);
			SurvivorsQuality value2;
			if (isUnlock)
			{
				value2 = qualityConfig.Value;
				((UUIItem)sprite2).SetColor(FColor.FromHex(value2.EvolveColor));
				((UUIItem)sprite).SetUIActive(false);
				((UUIItem)sprite2).SetUIActive(true);
			}
			else
			{
				value2 = qualityConfig.Value;
				((UUIItem)sprite).SetColor(FColor.FromHex(value2.EvolveColor));
				((UUIItem)sprite).SetUIActive(true);
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
	}
}
