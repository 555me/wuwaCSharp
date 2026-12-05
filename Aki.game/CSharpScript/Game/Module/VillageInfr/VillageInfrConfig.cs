using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.VillageInfr;

[Config(0)]
public class VillageInfrConfig : ConfigBase
{
	private readonly HashSet<int> TreeRelativeAreas = new HashSet<int>();

	private readonly Dictionary<int, int> ItemIdToTree = new Dictionary<int, int>();

	private static VillageInfrConfig? _Instance;

	public static VillageInfrConfig Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TreeRelativeAreas.Clear();
		ItemIdToTree.Clear();
		foreach (InfrV2TreeBuild item in GetInfrTreeBuildAll())
		{
			InfrV2TreeBuild current = item;
			TreeRelativeAreas.Add(current.AreaId);
			Dictionary<int, int>.KeyCollection.Enumerator enumerator2 = current.Requirement().Keys.GetEnumerator();
			enumerator2.MoveNext();
			ItemIdToTree[enumerator2.Current] = current.Id;
		}
		return true;
	}

	protected override bool OnClear()
	{
		TreeRelativeAreas.Clear();
		ItemIdToTree.Clear();
		return true;
	}

	public Nullable GetInfrActivityTaskConfig(int configId)
	{
		return ConfigInfrV2RewardById.GetConfig(configId, true);
	}

	public IReadOnlyList<InfrV2TreeBuild> GetInfrTreeBuildAll()
	{
		return ConfigInfrV2TreeBuildAll.GetConfigList(true) ?? new List<InfrV2TreeBuild>();
	}

	public Nullable GetInfrTreeBuild(int configId)
	{
		return ConfigInfrV2TreeBuildById.GetConfig(configId, true);
	}

	public Nullable GetInfrLevel(int level)
	{
		return ConfigInfrV2LevelByLevel.GetConfig(level, true);
	}

	public IReadOnlyList<InfrV2Level> GetInfrLevelAll()
	{
		return ConfigInfrV2LevelAll.GetConfigList(true) ?? new List<InfrV2Level>();
	}

	public int GetInfrMaxLevel()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (InfrV2Level item in GetInfrLevelAll())
		{
			InfrV2Level current = item;
			if (current.Level > num)
			{
				num = current.Level;
			}
		}
		return num;
	}

	public IReadOnlyList<InfrV2ScoreReward> GetScoreReward()
	{
		return ConfigInfrV2ScoreRewardAll.GetConfigList(true) ?? new List<InfrV2ScoreReward>();
	}

	public Nullable GetScoreRewardById(int id)
	{
		return ConfigInfrV2ScoreRewardById.GetConfig(id, true);
	}

	public Nullable GetTreeConfigByMarkId(int markId)
	{
		return ConfigInfrV2TreeBuildByMarkId.GetConfig(markId, true);
	}

	public Nullable GetTreeConfigByAreaId(int areaId)
	{
		if (!TreeRelativeAreas.Contains(areaId))
		{
			return null;
		}
		return ConfigInfrV2TreeBuildByAreaId.GetConfig(areaId, true);
	}

	public IReadOnlyList<InfrV2PopupMsg> GetPopupMsgAll()
	{
		return ConfigInfrV2PopupMsgAll.GetConfigList(true) ?? new List<InfrV2PopupMsg>();
	}

	public int? GetTreeIdByItemId(int itemId)
	{
		if (ItemIdToTree.TryGetValue(itemId, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetMainHelpId()
	{
		return ConfigCommonParamById.GetIntConfig("VillageInfrMainHelpId").GetValueOrDefault();
	}

	public static VillageInfrConfig GetOrCreateInstance()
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
		_Instance = new VillageInfrConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VillageInfrConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
