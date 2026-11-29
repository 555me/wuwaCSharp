using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomNpcRuleT
{
	public ERefreshRule Type { get; set; }

	public List<IFixedDateTimeT> DateTimeList { get; set; }

	public IProbabilityRefreshGroupT ProbabilityRefreshGroup { get; set; }

	public IRandomNpcRuleT()
	{
		Type = ERefreshRule.CD;
		DateTimeList = null;
		ProbabilityRefreshGroup = null;
	}
}
