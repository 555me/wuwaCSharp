using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using FilterDefine;

public class DungeonDetectFilter : CommonFilter
{
	private object GetDungeonDetectConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DungeonDetection conf = ((DungeonDetectionRecord)data).Conf;
		return conf.Secondary;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.DungeonDetect, GetDungeonDetectConfig);
	}
}
