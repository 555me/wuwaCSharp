using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IRandomNpcRule_SetValue
{
	public ERefreshRule Type;

	public List<IFixedDateTime> DateTimeList;

	public IProbabilityRefreshGroup ProbabilityRefreshGroup;
}
