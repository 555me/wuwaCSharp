using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay.BinTest;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotAreaCheck
{
	private readonly Dictionary<int, Dictionary<int, BinItem>> BinMap = new Dictionary<int, Dictionary<int, BinItem>>();

	public void Init()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("AutoPilotAreas");
		if (intArrayConfig == null || intArrayConfig.Count == 0)
		{
			Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "AutoPilotAreas为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int areaId in intArrayConfig)
		{
			Nullable config = ConfigAreaByAreaId.GetConfig(areaId, true);
			if (!config.HasValue)
			{
				continue;
			}
			Area value = config.Value;
			if (StringUtils.IsEmpty(value.EdgeWallName))
			{
				continue;
			}
			value = config.Value;
			string filePath = value.EdgeWallName + "_C";
			value = config.Value;
			int mapId = value.MapConfigId;
			BinItem newBinItem = new BinItem();
			newBinItem.MapId = mapId;
			newBinItem.InitCallback = () =>
			{
				if (newBinItem == null || newBinItem.BinSet == null || newBinItem.TestPoints == null)
				{
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "BinMap添加边界出错", new ReadOnlySpan<(string, object)>(("Path", (object)filePath)));
				}
				else
				{
					BinMap.TryGetValue(mapId, out Dictionary<int, BinItem> value2);
					if (value2 == null)
					{
						value2 = new Dictionary<int, BinItem>();
						BinMap[mapId] = value2;
					}
					value2[areaId] = newBinItem;
					Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "BinMap添加边界", new ReadOnlySpan<(string, object)>(("Path", (object)filePath)));
				}
			};
			newBinItem.Init(filePath);
		}
	}

	public int BinTest(Vector inputP, int mapId)
	{
		Dictionary<int, BinItem> dictionary = (BinMap.TryGetValue(mapId, out Dictionary<int, BinItem> value) ? value : null);
		if (dictionary == null)
		{
			return 0;
		}
		foreach (var (result, binItem2) in dictionary)
		{
			if (binItem2.BinTest((IVector2D)(object)inputP))
			{
				return result;
			}
		}
		return 0;
	}

	public void Clear()
	{
		BinMap.Clear();
	}
}
