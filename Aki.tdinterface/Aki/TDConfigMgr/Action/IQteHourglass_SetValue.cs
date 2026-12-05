using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IQteHourglass_SetValue
{
	public ESimpleGameplayType Type;

	public List<int>? QteIds;

	public List<IQteHourglassConfig>? QteConfigs;
}
