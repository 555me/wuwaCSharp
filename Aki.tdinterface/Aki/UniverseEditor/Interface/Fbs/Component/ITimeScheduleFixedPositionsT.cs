using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleFixedPositionsT
{
	public ETimeScheduleRefreshPositionType Type { get; set; }

	public List<IPosAT> Positions { get; set; }

	public ITimeScheduleFixedPositionsT()
	{
		Type = ETimeScheduleRefreshPositionType.FixedPositions;
		Positions = null;
	}
}
