using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IReignsEndingT
{
	public bool IsSuccess { get; set; }

	public IReignsEndingConditionT Conditions { get; set; }

	public int CardId { get; set; }

	public List<int> CardIds { get; set; }

	public IReignsEndingT()
	{
		IsSuccess = false;
		Conditions = null;
		CardId = 0;
		CardIds = null;
	}
}
