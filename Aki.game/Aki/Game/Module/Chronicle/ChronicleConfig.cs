using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.TDConfigMgr.Quest;

namespace Aki.Game.Module.Chronicle;

[Config(0)]
public class ChronicleConfig : ConfigBase
{
	private readonly Dictionary<string, string> DescriptionColorReplacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["highlight"] = "#af8c40",
		["#ffd12f"] = "#af8c40",
		["Light"] = "#cbb52c",
		["#F8E56C"] = "#cbb52c",
		["Wind"] = "#01b466",
		["#55ffb5"] = "#01b466"
	};

	private readonly Dictionary<int, bool> BranchQuestRewardDrops = new Dictionary<int, bool>();

	private static ChronicleConfig? _Instance;

	public static ChronicleConfig Instance => _Instance;

	protected override bool OnClear()
	{
		BranchQuestRewardDrops.Clear();
		return ((ConfigBase)this).OnClear();
	}

	public string ConvertDescriptionColors(string text)
	{
		return Regex.Replace(text, "<color=([^>]+)>", (Match match) => (!DescriptionColorReplacements.TryGetValue(match.Groups[1].Value, out string value)) ? match.Value : ("<color=" + value + ">"), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	public Nullable GetZoneById(int zoneId)
	{
		return ConfigWanderingTrailsZoneById.GetConfig(zoneId, true);
	}

	public IReadOnlyList<WanderingTrailsZone> GetAllZones()
	{
		return ConfigWanderingTrailsZoneAll.GetConfigList(true) ?? Array.Empty<WanderingTrailsZone>();
	}

	public Nullable GetContentById(int contentId)
	{
		return ConfigWanderingTrailsContentById.GetConfig(contentId, true);
	}

	public IReadOnlyList<WanderingTrailsContent> GetAllContent()
	{
		return ConfigWanderingTrailsContentAll.GetConfigList(true) ?? Array.Empty<WanderingTrailsContent>();
	}

	public Nullable GetContentByIdAndTier(int contentId, int tier)
	{
		return ConfigWanderingTrailsContentByIdAndTier.GetConfig(contentId, tier, true);
	}

	public IReadOnlyList<WanderingTrailsContent> GetContentByParentId(int parentId)
	{
		return ConfigWanderingTrailsContentByParentId.GetConfigList(parentId, true) ?? Array.Empty<WanderingTrailsContent>();
	}

	public Nullable GetMainContent(int contentId)
	{
		return GetContentByIdAndTier(contentId, 1);
	}

	public IReadOnlyList<WanderingTrailsContent> GetMainContents()
	{
		return NoLinq.OrderByThenByToList<WanderingTrailsContent, int, int>(NoLinq.Where<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)GetAllContent(), (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent config) => config.Tier == 1)), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Sort), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Id));
	}

	public IReadOnlyList<WanderingTrailsContent> GetChildContents(int parentId, int childTier)
	{
		return NoLinq.OrderByThenByToList<WanderingTrailsContent, int, int>(NoLinq.Where<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)GetContentByParentId(parentId), (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent content) => content.Tier == childTier)), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent content) => content.Sort), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent content) => content.Id));
	}

	public bool? HasBranchQuestRewardDrop(int questId)
	{
		if (BranchQuestRewardDrops.TryGetValue(questId, out var value))
		{
			return value;
		}
		IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(questId);
		IBehaviorTree val = ((questConfig != null) ? questConfig.Tree : null);
		if (val == null)
		{
			return null;
		}
		bool value2 = NoLinq.Any<IBtNode>((IEnumerable<IBtNode>)Quest.FlatBehaviorTree(val).Values, (Func<IBtNode, bool>)HasNodeRewardDrop);
		BranchQuestRewardDrops[questId] = value2;
		return value2;
	}

	private static bool HasNodeRewardDrop(IBtNode node)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((node is IChildQuestBtNode) ? node : null);
		if (val != null)
		{
			int? rewardId = val.RewardId;
			if (rewardId.HasValue && rewardId.GetValueOrDefault() > 0)
			{
				goto IL_0043;
			}
		}
		else
		{
			ILogicBtNode val2 = (ILogicBtNode)(object)((node is ILogicBtNode) ? node : null);
			if (val2 != null)
			{
				IQuestRewardConfig rewardConfig = val2.RewardConfig;
				if (rewardConfig != null && rewardConfig.RewardId > 0)
				{
					goto IL_0043;
				}
			}
		}
		return false;
		IL_0043:
		return true;
	}

	public Nullable GetBranchGroupById(int groupId)
	{
		return ConfigWanderingTrailsBGroupById.GetConfig(groupId, true);
	}

	public IReadOnlyList<WanderingTrailsBGroup> GetBranchGroupsByZoneId(int zoneId)
	{
		return ConfigWanderingTrailsBGroupByZoneId.GetConfigList(zoneId, true) ?? Array.Empty<WanderingTrailsBGroup>();
	}

	public string GetBranchGroupNameTextId(WanderingTrailsBGroup group)
	{
		if (!string.IsNullOrEmpty(group.SeriesName))
		{
			return group.SeriesName;
		}
		if (group.QuestTreeNodeIdsLength <= 0)
		{
			return string.Empty;
		}
		IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(group.QuestTreeNodeIds(0));
		return ((questConfig != null) ? questConfig.TidName : null) ?? string.Empty;
	}

	public Nullable GetBranchById(int branchId)
	{
		return ConfigWanderingTrailsBranchById.GetConfig(branchId, true);
	}

	public Nullable GetBranchGroupTag(WanderingTrailsBGroup group)
	{
		int num;
		if (group.QuestTreeNodeIdsLength <= 0)
		{
			num = 0;
		}
		else
		{
			IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(group.QuestTreeNodeIds(0));
			num = ((questConfig != null) ? questConfig.TagId : ((int?)null)).GetValueOrDefault();
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return null;
		}
		return ConfigQuestTagById.GetConfig(num2, true);
	}

	public Nullable GetTerminalById(int terminalId)
	{
		return ConfigAreaTerminalById.GetConfig(terminalId, true);
	}

	public Nullable GetTerminalGroupById(int groupId)
	{
		return ConfigAreaTerminalGroupById.GetConfig(groupId, true);
	}

	public IReadOnlyList<AreaTerminal> GetAllTerminals()
	{
		return ConfigAreaTerminalAll.GetConfigList(true) ?? Array.Empty<AreaTerminal>();
	}

	public Nullable GetEnemyById(int enemyId)
	{
		return ConfigWanderingTrailsEnemyById.GetConfig(enemyId, true);
	}

	public IReadOnlyList<WanderingTrailsEnemy> GetEnemiesByZoneId(int zoneId)
	{
		return ConfigWanderingTrailsEnemyByZoneId.GetConfigList(zoneId, true) ?? Array.Empty<WanderingTrailsEnemy>();
	}

	public Nullable GetFunFactById(int funFactId)
	{
		return ConfigWanderingTrailsFunFactById.GetConfig(funFactId, true);
	}

	public IReadOnlyList<WanderingTrailsFunFact> GetFunFactsByZoneId(int zoneId)
	{
		return ConfigWanderingTrailsFunFactByZoneId.GetConfigList(zoneId, true) ?? Array.Empty<WanderingTrailsFunFact>();
	}

	public (int ItemId, int MarkId) GetFunFactCollectMark(WanderingTrailsFunFact config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return (ItemId: TryParseExtraParam(config, 0), MarkId: TryParseExtraParam(config, 1));
	}

	public (int DynamicMarkId, int EntityId) GetFunFactLevelEggMark(WanderingTrailsFunFact config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return (DynamicMarkId: TryParseExtraParam(config, 0), EntityId: TryParseExtraParam(config, 1));
	}

	public (int DynamicMarkId, int EntityId) GetFunFactRoleAccessMark(WanderingTrailsFunFact config, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= config.AccessWaysLength)
		{
			return (DynamicMarkId: 0, EntityId: 0);
		}
		Nullable val = config.AccessWays(index);
		if (!val.HasValue)
		{
			return (DynamicMarkId: 0, EntityId: 0);
		}
		IntArray value = val.Value;
		int item = ((value.ArrayIntLength > 0) ? value.ArrayInt(0) : 0);
		int item2 = ((value.ArrayIntLength > 1) ? value.ArrayInt(1) : 0);
		return (DynamicMarkId: item, EntityId: item2);
	}

	private int TryParseExtraParam(WanderingTrailsFunFact config, int index)
	{
		if (index < 0 || index >= config.ExtraParamLength)
		{
			return 0;
		}
		if (!int.TryParse(config.ExtraParam(index), out var result))
		{
			return 0;
		}
		return result;
	}

	public static ChronicleConfig GetOrCreateInstance()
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
		_Instance = new ChronicleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChronicleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
