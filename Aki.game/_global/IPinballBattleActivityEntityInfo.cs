public interface IPinballBattleActivityEntityInfo : IPinballBattleCombatInfo, IPinballBattleConfigInfo
{
	new int ConfigId { get; set; }

	EPinballBattleMonsterDeathType DeathType { get; set; }
}
