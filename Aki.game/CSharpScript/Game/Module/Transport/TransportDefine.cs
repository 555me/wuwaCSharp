using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Transport;

public static class TransportDefine
{
	public static List<int> getRoadZoneData(int mapId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Nullable config = ConfigRoadZoneConfigByMapId.GetConfig(mapId, true);
		if (config.HasValue)
		{
			RoadZoneConfig value = config.Value;
			foreach (string item in value.PbDataIdIter())
			{
				list.Add(int.Parse(item));
			}
		}
		if (list.Count == 0)
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)62, "读取RoadZone文件为空", new ReadOnlySpan<(string, object)>(("MapId", (object)mapId)));
		}
		return list;
	}

	public static ERoadwaySprintProperty getRoadwayAutopilotSprintConfig(UKuroRoadway roadway)
	{
		if (roadway != null && roadway.bEnable)
		{
			switch (roadway.PavedRoadConfig)
			{
			case 0:
				return ERoadwaySprintProperty.None;
			case 1:
				return ERoadwaySprintProperty.UnlimitedNitro;
			case 2:
				return ERoadwaySprintProperty.AutoSprint;
			}
		}
		return ERoadwaySprintProperty.None;
	}
}
