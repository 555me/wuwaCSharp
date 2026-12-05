using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDarkTideResurrectionConfigT
{
	public List<int> RangeEntities { get; set; }

	public byte NullMask { get; set; }

	public IDarkTideResurrectionConfigT()
	{
		RangeEntities = null;
		NullMask = 0;
	}
}
