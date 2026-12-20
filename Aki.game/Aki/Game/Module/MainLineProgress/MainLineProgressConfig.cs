using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.MainLineProgress;

[Config(0)]
public class MainLineProgressConfig : ConfigBase
{
	private static MainLineProgressConfig? _Instance;

	public static MainLineProgressConfig Instance => _Instance;

	public Nullable GetRegionById(int regionId)
	{
		return ConfigMainLineRegionById.GetConfig(regionId, true);
	}

	public IReadOnlyList<MainLineRegion> GetAllRegions()
	{
		return NoLinq.OrderByThenByToList<MainLineRegion, int, int>((IEnumerable<MainLineRegion>)(ConfigMainLineRegionAll.GetConfigList(true) ?? Array.Empty<MainLineRegion>()), (Func<MainLineRegion, int>)((MainLineRegion regionConfig) => regionConfig.Order), (Func<MainLineRegion, int>)((MainLineRegion regionConfig) => regionConfig.Id));
	}

	public int[] GetBadgeChapterIds(int regionId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable regionById = GetRegionById(regionId);
		object obj;
		if (!regionById.HasValue)
		{
			obj = null;
		}
		else
		{
			MainLineRegion valueOrDefault = regionById.GetValueOrDefault();
			obj = valueOrDefault.GetBadgeChapterIdsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}

	public Nullable GetChapterById(int chapterId)
	{
		return ConfigMainLineQuestById.GetConfig(chapterId, true);
	}

	public IReadOnlyList<MainLineQuest> GetChaptersByRegionId(int regionId)
	{
		return NoLinq.OrderByThenByToList<MainLineQuest, int, int>((IEnumerable<MainLineQuest>)(ConfigMainLineQuestByRegionId.GetConfigList(regionId, true) ?? Array.Empty<MainLineQuest>()), (Func<MainLineQuest, int>)((MainLineQuest chapterConfig) => chapterConfig.ReorderId), (Func<MainLineQuest, int>)((MainLineQuest chapterConfig) => chapterConfig.Id));
	}

	public int[] GetChapterNodeIds(int chapterId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = GetChapterById(chapterId);
		object obj;
		if (!chapterById.HasValue)
		{
			obj = null;
		}
		else
		{
			MainLineQuest valueOrDefault = chapterById.GetValueOrDefault();
			obj = valueOrDefault.GetNodeIdsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}

	public int GetChapterNodeCount(int chapterId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = GetChapterById(chapterId);
		if (!chapterById.HasValue)
		{
			return 0;
		}
		MainLineQuest valueOrDefault = chapterById.GetValueOrDefault();
		return valueOrDefault.NodeIdsLength;
	}

	public Nullable GetNodeConfig(int nodeId)
	{
		return ConfigPhotographHandBookById.GetConfig(nodeId, true);
	}

	public string GetNodeTexturePath(int nodeId, EPlayerGender gender)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable nodeConfig = GetNodeConfig(nodeId);
		if (!nodeConfig.HasValue)
		{
			return string.Empty;
		}
		PhotographHandBook value;
		if (gender != EPlayerGender.Male)
		{
			value = nodeConfig.Value;
			return value.FemaleTexture;
		}
		value = nodeConfig.Value;
		return value.MaleTexture;
	}

	public static MainLineProgressConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MainLineProgressConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MainLineProgressConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
