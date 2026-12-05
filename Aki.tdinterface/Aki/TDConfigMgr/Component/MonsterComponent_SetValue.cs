using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class MonsterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int FightConfigId;

	public IBossStateViewConfig? BossViewConfig;

	public List<string>? InitGasTag;

	public int? SpecialHateAndSenseConfig;

	public IMonsterPerformConfig? PerformConfig;

	public List<int>? ShareLifeSubMonsterIds;

	public int? LifeMaxCustomizationId;

	public IMonsterNpcInteractionEnableConfig? EnableMonsterNpcInteraction;

	public List<IMonsterCombatInteractionConfig>? EnableMonsterCombatInteraction;

	public IMonsterCommunicationGroupConfig? MonsterCommunicationGroup;

	public List<EExtraMovementAbility>? ExtraMovementAbilities;
}
