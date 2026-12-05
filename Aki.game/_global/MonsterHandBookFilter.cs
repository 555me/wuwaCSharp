using System;
using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class MonsterHandBookFilter : CommonFilter
{
	private object GetMonsterDetectConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		Nullable val = HandBookConfig.Instance?.GetMonsterHandBookConfigById(id);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			MonsterHandBook valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		return num;
	}

	private object GetMonsterTypeConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		Nullable val = HandBookConfig.Instance?.GetMonsterHandBookConfigById(id);
		int num;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			MonsterHandBook valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.Classification;
		}
		return num;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.MonsterDetect, GetMonsterDetectConfig);
		FilterMap.Add(FilterDefine.EFilterType.MonsterType, GetMonsterTypeConfig);
	}
}
