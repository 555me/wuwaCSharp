using System;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolInfoAttrDisplay
{
	public static SolarSchoolInfoAttrData Build(ESolarSchoolSecondAttr attr)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable attrConfig = instance.GetAttrConfig(attr);
		if (!attrConfig.HasValue)
		{
			int value = (instance.IsInGamePlay ? instance.PlayerData.GetAttr(attr) : 0);
			return new SolarSchoolInfoAttrData(attr, null, null, null, value, 0f);
		}
		SolarSchoolAttr value2 = attrConfig.Value;
		int value3 = (instance.IsInGamePlay ? instance.PlayerData.GetAttr(attr) : value2.InitValue);
		int num = SolarSchoolUtils.CalcAttrRankTier(value2, value3);
		return new SolarSchoolInfoAttrData(attr, NullIfEmpty(value2.Name), NullIfEmpty(value2.YellowIconSmall), (num < value2.RankIconLength) ? NullIfEmpty(value2.RankIcon(num)) : null, value3, SolarSchoolUtils.CalcAttrRankRatio(value2, value3));
	}

	private static string? NullIfEmpty(string? value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return value;
		}
		return null;
	}
}
