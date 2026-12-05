using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBossHandBookDescItem : GridProxyAbstract<IWheelTowerBossHandBookBuffDescData>
{
	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IWheelTowerBossHandBookBuffDescData data, bool isSelected, int gridIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossBuffConfigById = WheelTowerConfig.Instance.GetBossBuffConfigById(data.BuffId);
		if (bossBuffConfigById.HasValue)
		{
			NewTowerBossBuff value = bossBuffConfigById.Value;
			SetTextureByPath(value.SkillBgQuality, GetTexture(0));
			value = bossBuffConfigById.Value;
			SetTextureByPath(value.SkillIconBgQuality, GetTexture(1));
			value = bossBuffConfigById.Value;
			SetTextureByPath(value.SkillIcon, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = bossBuffConfigById.Value;
			instance.SetLocalTextNew(text, value.SkillTitle);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = bossBuffConfigById.Value;
			instance2.SetLocalTextNew(text2, value.SkillDesc);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(data.IsActivate);
			}
		}
	}
}
