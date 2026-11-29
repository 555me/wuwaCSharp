using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;

namespace Aki.Game.Module.Chronicle;

public sealed class ChronicleZoneData
{
	public WanderingTrailsZone ZoneConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int ZoneId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			WanderingTrailsZone zoneConfig = ZoneConfig;
			return zoneConfig.Id;
		}
	}

	public IReadOnlyList<ChronicleUnlockConditionData> UnlockConditions { get; }

	public IReadOnlyList<WanderingTrailsBGroup> BranchGroups { get; }

	public IReadOnlyList<ChronicleQuestTabData> BranchContents { get; }

	public IReadOnlyList<AreaTerminal> RegionalGameplays { get; }

	public IReadOnlyList<WanderingTrailsEnemy> Enemies { get; }

	public IReadOnlyList<WanderingTrailsFunFact> FunFacts { get; }

	public IReadOnlyList<ChronicleContentData> Contents { get; }

	public ChronicleZoneData(WanderingTrailsZone zoneConfig, IReadOnlyList<WanderingTrailsBGroup> branchGroups, IReadOnlyList<AreaTerminal> regionalGameplays, IReadOnlyList<WanderingTrailsEnemy> enemies, IReadOnlyList<WanderingTrailsFunFact> funFacts, IReadOnlyList<WanderingTrailsContent> sortedContentConfigs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ChronicleZoneData chronicleZoneData = this;
		ZoneConfig = zoneConfig;
		Nullable val = ((zoneConfig.UnlockConditionGroup == 0) ? ((Nullable)null) : ConditionConfig.Instance.GetConditionGroupConfig(zoneConfig.UnlockConditionGroup));
		List<ChronicleUnlockConditionData> list = new List<ChronicleUnlockConditionData>();
		if (val.HasValue)
		{
			ConditionGroup valueOrDefault = val.GetValueOrDefault();
			Span<int> groupIdBytes = valueOrDefault.GetGroupIdBytes();
			for (int i = 0; i < groupIdBytes.Length; i++)
			{
				int conditionId = groupIdBytes[i];
				Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
				if (conditionConfig.HasValue)
				{
					Condition valueOrDefault2 = conditionConfig.GetValueOrDefault();
					list.Add(new ChronicleUnlockConditionData(valueOrDefault2, () => ChronicleModel.Instance.IsZoneConditionFinished(chronicleZoneData.ZoneId, conditionId)));
				}
			}
		}
		UnlockConditions = list;
		BranchGroups = branchGroups;
		BranchContents = NoLinq.OrderByThenBySelectToList<WanderingTrailsContent, int, int, ChronicleQuestTabData>(NoLinq.Where<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)ChronicleConfig.Instance.GetContentByParentId(1), (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent config) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return NoLinq.Any<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)branchGroups, (Func<WanderingTrailsBGroup, bool>)((WanderingTrailsBGroup group) => group.QuestType == config.Id));
		})), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Sort), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Id), (Func<WanderingTrailsContent, ChronicleQuestTabData>)((WanderingTrailsContent config) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			return new ChronicleQuestTabData(chronicleZoneData.ZoneId, config, NoLinq.OrderByThenByToList<WanderingTrailsBGroup, int, int>(NoLinq.Where<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)branchGroups, (Func<WanderingTrailsBGroup, bool>)((WanderingTrailsBGroup group) => group.QuestType == config.Id)), (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.SortId), (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.Id)));
		}));
		RegionalGameplays = regionalGameplays;
		Enemies = enemies;
		FunFacts = funFacts;
		Contents = NoLinq.WhereSelectToList<WanderingTrailsContent, ChronicleContentData>((IEnumerable<WanderingTrailsContent>)sortedContentConfigs, (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent config) => chronicleZoneData.IsContentVisible((EChronicleContentType)config.Id)), (Func<WanderingTrailsContent, ChronicleContentData>)((WanderingTrailsContent config) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return new ChronicleContentData(chronicleZoneData.ZoneId, config, chronicleZoneData.GetContentTotalCount((EChronicleContentType)config.Id));
		}));
	}

	public bool IsContentVisible(EChronicleContentType contentType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		switch (contentType)
		{
		case EChronicleContentType.Branch:
			return BranchGroups.Count > 0;
		case EChronicleContentType.RegionalGameplay:
		{
			WanderingTrailsZone zoneConfig = ZoneConfig;
			return zoneConfig.TerminalGroupId > 0;
		}
		case EChronicleContentType.Exploration:
			return true;
		case EChronicleContentType.Enemy:
			return Enemies.Count > 0;
		case EChronicleContentType.FunFact:
			return FunFacts.Count > 0;
		default:
			return false;
		}
	}

	private int? GetContentTotalCount(EChronicleContentType contentType)
	{
		return contentType switch
		{
			EChronicleContentType.Branch => (int?)BranchGroups.Count, 
			EChronicleContentType.RegionalGameplay => RegionalGameplays.Count, 
			EChronicleContentType.Enemy => Enemies.Count, 
			EChronicleContentType.FunFact => NoLinq.Count<WanderingTrailsFunFact>((IEnumerable<WanderingTrailsFunFact>)FunFacts, (Func<WanderingTrailsFunFact, bool>)((WanderingTrailsFunFact funFact) => funFact.MajorType != 50201)), 
			_ => null, 
		};
	}
}
