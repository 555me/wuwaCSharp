using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioDisableByAreaIdT
{
	public EMotorRadioDisableRangeType Type { get; set; }

	public List<int> AreaIdList { get; set; }

	public IMotorRadioDisableByAreaIdT()
	{
		Type = EMotorRadioDisableRangeType.ByAreaId;
		AreaIdList = null;
	}
}
