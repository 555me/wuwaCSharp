using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSaveAttrItem : GridProxyAbstract<SolarSchoolSaveAttrData>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TexLevel = 1;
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

	public override void Refresh(SolarSchoolSaveAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(data.ActivityId, (int)data.Attr);
		if (val.HasValue)
		{
			SolarSchoolAttr value = val.Value;
			SetTextureByPath(value.YellowIconSmall, GetTexture(0));
			int num = SolarSchoolUtils.CalcAttrRankTier(value, data.Value);
			TrySetTextureByPath((num < value.RankIconLength) ? value.RankIcon(num) : null, GetTexture(1));
		}
	}
}
