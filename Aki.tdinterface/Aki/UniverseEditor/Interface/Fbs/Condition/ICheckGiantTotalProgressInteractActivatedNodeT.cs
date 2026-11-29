using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGiantTotalProgressInteractActivatedNodeT
{
	public ECondition Type { get; set; }

	public List<int> NodeIds { get; set; }

	public ICheckGiantTotalProgressInteractActivatedNodeT()
	{
		Type = ECondition.CompareVar;
		NodeIds = null;
	}
}
