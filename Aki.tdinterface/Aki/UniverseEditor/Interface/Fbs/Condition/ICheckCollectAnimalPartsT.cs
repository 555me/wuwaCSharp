using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCollectAnimalPartsT
{
	public ECondition Type { get; set; }

	public int TargetAnimal { get; set; }

	public ECheckEntityPerformanceAttributeType CheckType { get; set; }

	public List<ECollectAnimalPartSlot> Slots { get; set; }

	public byte NullMask { get; set; }

	public ICheckCollectAnimalPartsT()
	{
		Type = ECondition.CompareVar;
		TargetAnimal = 0;
		CheckType = ECheckEntityPerformanceAttributeType.MatchAll;
		Slots = null;
		NullMask = 0;
	}
}
