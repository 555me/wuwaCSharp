using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ITimeScheduleFixedPositions_SetValue
{
	public ETimeScheduleRefreshPositionType Type;

	public List<PosA> Positions;
}
