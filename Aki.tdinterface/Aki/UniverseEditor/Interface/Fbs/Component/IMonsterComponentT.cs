using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterComponentT
{
	public bool Disabled { get; set; }

	public int FightConfigId { get; set; }

	public IBossStateViewConfigT BossViewConfig { get; set; }

	public List<string> InitGasTag { get; set; }

	public int SpecialHateAndSenseConfig { get; set; }

	public IMonsterPerformConfigT PerformConfig { get; set; }

	public List<int> ShareLifeSubMonsterIds { get; set; }

	public int LifeMaxCustomizationId { get; set; }

	public IMonsterNpcInteractionEnableConfigT EnableMonsterNpcInteraction { get; set; }

	public List<TMonsterCombatInteractionConfigUnion> EnableMonsterCombatInteraction { get; set; }

	public IMonsterCommunicationGroupConfigT MonsterCommunicationGroup { get; set; }

	public List<EExtraMovementAbility> ExtraMovementAbilities { get; set; }

	public byte NullMask { get; set; }

	public IMonsterComponentT()
	{
		Disabled = false;
		FightConfigId = 0;
		BossViewConfig = null;
		InitGasTag = null;
		SpecialHateAndSenseConfig = 0;
		PerformConfig = null;
		ShareLifeSubMonsterIds = null;
		LifeMaxCustomizationId = 0;
		EnableMonsterNpcInteraction = null;
		EnableMonsterCombatInteraction = null;
		MonsterCommunicationGroup = null;
		ExtraMovementAbilities = null;
		NullMask = 0;
	}
}
