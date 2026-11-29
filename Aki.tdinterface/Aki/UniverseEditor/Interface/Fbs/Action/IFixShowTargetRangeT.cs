using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFixShowTargetRangeT
{
	public List<int> RangeEntities { get; set; }

	public bool DelayShow { get; set; }

	public IFixShowTargetRangeT()
	{
		RangeEntities = null;
		DelayShow = false;
	}
}
