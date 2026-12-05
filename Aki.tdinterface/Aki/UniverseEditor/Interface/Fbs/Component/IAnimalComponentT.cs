using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnimalComponentT
{
	public bool Disabled { get; set; }

	public bool IsStare { get; set; }

	public int AnimalAttackRange { get; set; }

	public int MoveRange { get; set; }

	public bool UseRangeComponentAsMoveRange { get; set; }

	public bool CanKillSelf { get; set; }

	public bool PlayDeathAnimOnDestroy { get; set; }

	public ICollectAnimalConfigT SpecialAnimalConfig { get; set; }

	public List<IAnimalEmotionBubbleEntryT> EmotionBubbleMap { get; set; }

	public List<EExtraMovementAbility> ExtraMovementAbilities { get; set; }

	public byte NullMask { get; set; }

	public IAnimalComponentT()
	{
		Disabled = false;
		IsStare = false;
		AnimalAttackRange = 0;
		MoveRange = 0;
		UseRangeComponentAsMoveRange = false;
		CanKillSelf = false;
		PlayDeathAnimOnDestroy = false;
		SpecialAnimalConfig = null;
		EmotionBubbleMap = null;
		ExtraMovementAbilities = null;
		NullMask = 0;
	}
}
