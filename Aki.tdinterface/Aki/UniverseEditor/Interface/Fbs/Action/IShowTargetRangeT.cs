using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTargetRangeT
{
	public List<int> RangeEntities { get; set; }

	public bool DelayShow { get; set; }

	public IShowTargetRangeT()
	{
		RangeEntities = null;
		DelayShow = false;
	}
}
