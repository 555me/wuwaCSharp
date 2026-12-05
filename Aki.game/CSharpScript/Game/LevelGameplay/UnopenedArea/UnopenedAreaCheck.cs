using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.BinTest;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.UnopenedArea;

public class UnopenedAreaCheck
{
	private const int FAILURE_COUNT = 7;

	public bool IsSplineInit;

	private int FailureCount;

	private readonly Dictionary<string, BinItem> BinMap = new Dictionary<string, BinItem>();

	private readonly Dictionary<string, HashSet<int>> AreaPathMap = new Dictionary<string, HashSet<int>>();

	private readonly Dictionary<int, HashSet<string>> DungeonMap = new Dictionary<int, HashSet<string>>();

	public void AreaInit(IReadOnlyDictionary<int, bool> areaStates)
	{
		foreach (var (areaId, check) in areaStates)
		{
			UpdateAreaBinItem(areaId, check);
		}
		if (areaStates.Count == 0)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "初始化区域数量为零", default(ReadOnlySpan<(string, object)>));
		}
		FailureCount = 0;
		IsSplineInit = true;
	}

	public void AreaStatesChange(SceneAreaStateNotify notify)
	{
		UpdateAreaBinItem(notify.AreaState.AreaId, notify.AreaState.State);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AreaState.AreaId", notify.AreaState.AreaId);
		buffer[1] = ("AreaState.State", notify.AreaState.State);
		instance.Info((ELogModule)57, (ELogAuthor)43, "AreaStatesChange更新区域边界状态", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void UpdateAreaBinItem(int areaId, bool check)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAreaByAreaId.GetConfig(areaId, true);
		if (!config.HasValue)
		{
			return;
		}
		Area value = config.Value;
		if (string.IsNullOrEmpty(value.EdgeWallName))
		{
			return;
		}
		value = config.Value;
		string filePath = value.EdgeWallName + "_C";
		value = config.Value;
		int mapConfigId = value.MapConfigId;
		value = config.Value;
		int dungeonId = value.DungeonId;
		if (!check)
		{
			if (AreaPathMap.TryGetValue(filePath, out HashSet<int> value2) && value2.Contains(areaId))
			{
				value2.Remove(areaId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("AreaId", areaId);
				buffer[1] = ("Path", filePath);
				instance.Info((ELogModule)57, (ELogAuthor)43, "AreaPathMap区域删除", (ReadOnlySpan<(string, object)>)buffer);
			}
			if ((value2 == null || value2.Count == 0) && BinMap.ContainsKey(filePath))
			{
				BinMap.Remove(filePath);
				Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "BinMap移除边界", new ReadOnlySpan<(string, object)>(("Path", (object)filePath)));
			}
			if (DungeonMap.TryGetValue(dungeonId, out HashSet<string> value3) && value3.Remove(filePath) && value3.Count == 0)
			{
				DungeonMap.Remove(dungeonId);
			}
			return;
		}
		if (!AreaPathMap.ContainsKey(filePath))
		{
			AreaPathMap[filePath] = new HashSet<int>();
		}
		if (!AreaPathMap[filePath].Contains(areaId))
		{
			AreaPathMap[filePath].Add(areaId);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("AreaId", areaId);
			buffer2[1] = ("Path", filePath);
			instance2.Info((ELogModule)57, (ELogAuthor)43, "AreaPathMap区域添加", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (!BinMap.ContainsKey(filePath))
		{
			BinItem newBinItem = new BinItem();
			newBinItem.MapId = mapConfigId;
			newBinItem.DungeonId = dungeonId;
			newBinItem.InitCallback = () =>
			{
				if (newBinItem == null || newBinItem.BinSet == null || newBinItem.TestPoints == null)
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "BinMap添加边界出错", new ReadOnlySpan<(string, object)>(("Path", (object)filePath)));
				}
				else
				{
					BinMap[filePath] = newBinItem;
					Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "BinMap添加边界", new ReadOnlySpan<(string, object)>(("Path", (object)filePath)));
				}
			};
			newBinItem.Init(filePath);
		}
		if (!DungeonMap.TryGetValue(dungeonId, out HashSet<string> value4))
		{
			value4 = new HashSet<string>();
			DungeonMap[dungeonId] = value4;
		}
		value4.Add(filePath);
	}

	public bool BinTest(IVector2D inputP, int mapId, int dungeonId)
	{
		if (!IsSplineInit || BinMap.Count == 0)
		{
			if (FailureCount <= 7)
			{
				FailureCount++;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("IsSplineInit", IsSplineInit);
				buffer[1] = ("BinMap.size", BinMap.Count);
				instance.Info((ELogModule)57, (ELogAuthor)43, "检测是否进入未开放区域，检测失败", (ReadOnlySpan<(string, object)>)buffer);
				if (FailureCount == 7)
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "检测是否进入未开放区域一直失败，不报Log了", default(ReadOnlySpan<(string, object)>));
				}
			}
			return true;
		}
		if (FailureCount != 0)
		{
			FailureCount = 0;
			Log.Instance.Info((ELogModule)57, (ELogAuthor)43, "检测是否进入未开放区域，恢复正常检测", default(ReadOnlySpan<(string, object)>));
		}
		bool flag = false;
		if (DungeonMap.TryGetValue(dungeonId, out HashSet<string> value) && value.Count > 0)
		{
			foreach (string item in value)
			{
				if (BinMap.TryGetValue(item, out BinItem value2))
				{
					flag = true;
					if (value2.BinTest(inputP))
					{
						return true;
					}
				}
			}
		}
		if (flag)
		{
			return false;
		}
		foreach (KeyValuePair<string, BinItem> item2 in BinMap)
		{
			if (mapId == item2.Value.MapId)
			{
				flag = true;
				if (item2.Value.BinTest(inputP))
				{
					return true;
				}
			}
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	public void Clear()
	{
		IsSplineInit = false;
		BinMap.Clear();
	}
}
