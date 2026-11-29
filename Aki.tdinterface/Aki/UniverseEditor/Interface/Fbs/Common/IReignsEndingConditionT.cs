using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IReignsEndingConditionT
{
	public EReignsEndingConditionType ConditionType { get; set; }

	public List<ICompareReignsPropertyT> Conditions { get; set; }

	public IReignsEndingConditionT()
	{
		ConditionType = EReignsEndingConditionType.All;
		Conditions = null;
	}
}
