public interface IPotatoActivityEntityInfo : IPotatoCombatInfo, IPotatoConfigInfo
{
	new int ConfigId { get; set; }

	EPotatoMonsterDeathType DeathType { get; set; }

	int BuffRadius { get; set; }

	int[]? BuffIds { get; set; }

	int[]? SpawnIds { get; set; }

	int PolluteRadius { get; set; }

	int IncId { get; set; }

	int SpawnConfigId { get; set; }

	int SpawnConfigGroupIndex { get; set; }
}
