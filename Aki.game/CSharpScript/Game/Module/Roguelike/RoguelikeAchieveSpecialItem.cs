using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveSpecialItem : GridProxyAbstract<IRoguelikeAchieveTokenItemData>
{
	private class EComponents
	{
		public const int TexBg = 0;

		public const int TexIcon = 1;
	}

	public override void Refresh(IRoguelikeAchieveTokenItemData data, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoguelikeConfig.Instance?.GetRoguelikeSpecialConfig(data.GainEntry.ConfigId);
		if (!val.HasValue)
		{
			((UUIItem)GetTexture(0)).SetUIActive(false);
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		RougeMiraclecreation value = val.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		value = val.Value;
		Nullable roguelikeMiraclecreationColorConfig = instance.GetRoguelikeMiraclecreationColorConfig(value.ColorType);
		if (roguelikeMiraclecreationColorConfig.HasValue)
		{
			RougeMiraclecreationColor value2 = roguelikeMiraclecreationColorConfig.Value;
			if (!string.IsNullOrEmpty(value2.SmallBg))
			{
				value2 = roguelikeMiraclecreationColorConfig.Value;
				SetTextureByPath(value2.SmallBg, GetTexture(0));
			}
		}
		((UUIItem)GetTexture(0)).SetUIActive(true);
		((UUIItem)GetTexture(1)).SetUIActive(true);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetTexture(0)).SetUIActive(true);
		((UUIItem)GetTexture(1)).SetUIActive(false);
	}
}
