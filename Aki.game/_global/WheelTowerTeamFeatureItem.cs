using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerTeamFeatureItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable teamFeatureConfig = WheelTowerConfig.Instance.GetTeamFeatureConfig(data);
		if (teamFeatureConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			NewTowerTeamFeature value = teamFeatureConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = teamFeatureConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
		}
	}
}
