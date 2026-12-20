using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public sealed class GeographFogHelper
{
	private UDataTable? DtAreaToMaskCode;

	private HashSet<int>? AllFogIds;

	public void ApplyFullFog(MapTileMgr? mapTileMgr)
	{
		if (mapTileMgr == null)
		{
			return;
		}
		HashSet<int> allFogIds = GetAllFogIds();
		if (allFogIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "[GeographFogHelper] 迷雾全开失败：迷雾Id集合为空，保持原迷雾状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(allFogIds);
		Dictionary<int, bool> allUnlockedFogs = MapModel.Instance.GetAllUnlockedFogs();
		if (allUnlockedFogs != null)
		{
			foreach (var (item, _) in allUnlockedFogs)
			{
				hashSet.Add(item);
			}
		}
		mapTileMgr.OpenFogSet = hashSet;
		mapTileMgr.UpdateOpenArea();
	}

	private HashSet<int> GetAllFogIds()
	{
		if (AllFogIds != null)
		{
			return AllFogIds;
		}
		if (DtAreaToMaskCode == null)
		{
			DtAreaToMaskCode = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode", "Ui.MapUi");
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(DtAreaToMaskCode, list);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string item in list)
		{
			if (int.TryParse(item, out var result))
			{
				hashSet.Add(result);
			}
		}
		if (hashSet.Count > 0)
		{
			AllFogIds = hashSet;
		}
		return hashSet;
	}
}
