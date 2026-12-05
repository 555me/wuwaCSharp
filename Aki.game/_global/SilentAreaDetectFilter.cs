using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using FilterDefine;

public class SilentAreaDetectFilter : CommonFilter
{
	private object GetSilentAreaDetectConfig(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ISilentAreaDetectionDynamicData silentAreaDetectionDynamicData = (ISilentAreaDetectionDynamicData)data;
		if (silentAreaDetectionDynamicData.SilentAreaDetectionData != null)
		{
			SilentAreaDetection conf = silentAreaDetectionDynamicData.SilentAreaDetectionData.Conf;
			return conf.Secondary;
		}
		return silentAreaDetectionDynamicData.SilentAreaTitleData.TypeDescription;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.SilentAreaDetect, GetSilentAreaDetectConfig);
	}
}
