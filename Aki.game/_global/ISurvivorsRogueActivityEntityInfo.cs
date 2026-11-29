public interface ISurvivorsRogueActivityEntityInfo : ISurvivorsRogueCombatInfo, ISurvivorsRogueConfigInfo
{
	new int ConfigId { get; set; }

	ESurvivorsRogueMonsterDeathType DeathType { get; set; }

	int BuffRadius { get; set; }

	int[]? BuffIds { get; set; }

	int[]? SpawnIds { get; set; }

	int PolluteRadius { get; set; }
}
