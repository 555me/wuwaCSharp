using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using FilterDefine;

public class MonsterDetectFilter : CommonFilter
{
	private object GetMonsterDetectConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MonsterDetection conf = ((MonsterDetectionRecord)data).Conf;
		return conf.DangerType;
	}

	private object GetMonsterTypeConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MonsterDetection conf = ((MonsterDetectionRecord)data).Conf;
		return conf.TypeDescription2;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.MonsterDetect, GetMonsterDetectConfig);
		FilterMap.Add(FilterDefine.EFilterType.MonsterType, GetMonsterTypeConfig);
	}
}
