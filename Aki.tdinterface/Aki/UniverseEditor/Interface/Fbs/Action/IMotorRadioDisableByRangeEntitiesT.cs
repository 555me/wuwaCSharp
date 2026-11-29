using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioDisableByRangeEntitiesT
{
	public EMotorRadioDisableRangeType Type { get; set; }

	public List<int> RangeEntities { get; set; }

	public IMotorRadioDisableByRangeEntitiesT()
	{
		Type = EMotorRadioDisableRangeType.ByAreaId;
		RangeEntities = null;
	}
}
