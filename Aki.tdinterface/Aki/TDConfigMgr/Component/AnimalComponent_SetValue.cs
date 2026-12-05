using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class AnimalComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public bool IsStare;

	public int? AnimalAttackRange;

	public int? MoveRange;

	public bool? UseRangeComponentAsMoveRange;

	public bool? CanKillSelf;

	public bool? PlayDeathAnimOnDestroy;

	public ICollectAnimalConfig? SpecialAnimalConfig;

	public List<IAnimalEmotionBubbleEntry>? EmotionBubbleMap;

	public List<EExtraMovementAbility>? ExtraMovementAbilities;
}
